#include "stdafx.h"

#include "GameLogic/AutoWalk.h"

#include <queue>

#include "Engine/AI/ZzzAI.h"
#include "Engine/Object/ZzzCharacter.h"
#include "Engine/Object/ZzzInterface.h"
#include "Render/Terrain/ZzzLodTerrain.h"

extern int TargetX;
extern int TargetY;
extern bool MouseLButton;
extern int LoadingWorld;
extern double WorldTime;

namespace AutoWalk
{
    bool g_bActive = false;
    int g_iTargetX = 0;
    int g_iTargetY = 0;
    std::vector<RoutePoint> g_Route;
    size_t g_iProgress = 0;

    // Throttles path requests so a blocked step doesn't spam the server.
    static double s_dNextStepTime = 0.0;
    static int s_iFailedAttempts = 0;

    // How far ahead (in tiles, Chebyshev) each walk segment may reach.
    constexpr int SegmentReach = 9;

    static bool IsWalkable(int x, int y)
    {
        if (x < 0 || x > 255 || y < 0 || y > 255)
        {
            return false;
        }

        return (TerrainWall[TERRAIN_INDEX_REPEAT(x, y)] & TW_NOMOVE) == 0;
    }

    // Breadth-first search over the 256x256 collision map (8 directions).
    // Cheap enough (~65k cells) to run on every right-click.
    static bool ComputeRoute(int sx, int sy, int tx, int ty, std::vector<RoutePoint>& outRoute)
    {
        outRoute.clear();

        if (!IsWalkable(tx, ty) || !IsWalkable(sx, sy))
        {
            return false;
        }

        static std::vector<int> parent;
        parent.assign(256 * 256, -1);

        const int start = (sy << 8) | sx;
        const int goal = (ty << 8) | tx;
        parent[start] = start;

        std::queue<int> open;
        open.push(start);

        const int dx[8] = { 1, -1, 0, 0, 1, 1, -1, -1 };
        const int dy[8] = { 0, 0, 1, -1, 1, -1, 1, -1 };

        bool found = (start == goal);
        while (!open.empty() && !found)
        {
            const int cur = open.front();
            open.pop();
            const int cx = cur & 0xFF;
            const int cy = cur >> 8;

            for (int d = 0; d < 8; d++)
            {
                const int nx = cx + dx[d];
                const int ny = cy + dy[d];
                if (!IsWalkable(nx, ny))
                {
                    continue;
                }

                // No corner cutting on diagonals.
                if (d >= 4 && (!IsWalkable(cx + dx[d], cy) || !IsWalkable(cx, cy + dy[d])))
                {
                    continue;
                }

                const int next = (ny << 8) | nx;
                if (parent[next] != -1)
                {
                    continue;
                }

                parent[next] = cur;
                if (next == goal)
                {
                    found = true;
                    break;
                }

                open.push(next);
            }
        }

        if (!found)
        {
            return false;
        }

        for (int node = goal; node != start; node = parent[node])
        {
            outRoute.push_back(RoutePoint((unsigned char)(node & 0xFF), (unsigned char)(node >> 8)));
        }
        outRoute.push_back(RoutePoint((unsigned char)sx, (unsigned char)sy));
        std::reverse(outRoute.begin(), outRoute.end());
        return true;
    }

    static int ChebyshevToHero(const RoutePoint& p)
    {
        const int dx = abs((int)p.first - Hero->PositionX);
        const int dy = abs((int)p.second - Hero->PositionY);
        return (dx > dy) ? dx : dy;
    }

    bool Start(int iTileX, int iTileY)
    {
        if (iTileX < 0 || iTileX > 255 || iTileY < 0 || iTileY > 255 || Hero == nullptr)
        {
            return false;
        }

        if (!ComputeRoute(Hero->PositionX, Hero->PositionY, iTileX, iTileY, g_Route))
        {
            return false;
        }

        g_iTargetX = iTileX;
        g_iTargetY = iTileY;
        g_iProgress = 0;
        g_bActive = true;
        s_dNextStepTime = 0.0;
        s_iFailedAttempts = 0;
        return true;
    }

    void Cancel()
    {
        g_bActive = false;
        g_Route.clear();
        g_iProgress = 0;
    }

    void Update()
    {
        if (!g_bActive)
        {
            return;
        }

        // Any left click means the player takes back manual control.
        if (MouseLButton)
        {
            Cancel();
            return;
        }

        if (Hero == nullptr || LoadingWorld > 0 || g_Route.empty())
        {
            Cancel();
            return;
        }

        const int dx = Hero->PositionX - g_iTargetX;
        const int dy = Hero->PositionY - g_iTargetY;
        if (dx >= -1 && dx <= 1 && dy >= -1 && dy <= 1)
        {
            Cancel();
            return;
        }

        // Keep the progress marker tracking the hero along the route.
        while (g_iProgress + 1 < g_Route.size()
            && ChebyshevToHero(g_Route[g_iProgress + 1]) <= ChebyshevToHero(g_Route[g_iProgress]))
        {
            g_iProgress++;
        }

        // Chain the next segment shortly BEFORE the current one finishes: if the
        // hero actually stops between segments, SetPlayerStop resets c->Run and
        // a mount (e.g. Fenrir) drops from run back to walk at every boundary.
        if (Hero->Movement)
        {
            if (g_iProgress + 1 >= g_Route.size())
            {
                return; // already walking the final stretch
            }

            if (ChebyshevToHero(g_Route[g_iProgress]) > 2)
            {
                return; // current segment still has a way to go
            }
        }

        if (WorldTime < s_dNextStepTime)
        {
            return;
        }

        s_dNextStepTime = WorldTime + 350.0;

        // Next waypoint: the furthest route point still within one segment's reach.
        size_t next = g_iProgress;
        const size_t scanEnd = (g_Route.size() < g_iProgress + 60) ? g_Route.size() : g_iProgress + 60;
        for (size_t i = g_iProgress; i < scanEnd; i++)
        {
            if (ChebyshevToHero(g_Route[i]) <= SegmentReach)
            {
                next = i;
            }
        }

        if (next <= g_iProgress && ChebyshevToHero(g_Route[g_iProgress]) > SegmentReach)
        {
            // Hero drifted too far away from the route (knockback, manual detour...).
            if (!ComputeRoute(Hero->PositionX, Hero->PositionY, g_iTargetX, g_iTargetY, g_Route))
            {
                Cancel();
                return;
            }

            g_iProgress = 0;
            next = 0;
        }

        Hero->MovementType = MOVEMENT_MOVE;
        TargetX = g_Route[next].first;
        TargetY = g_Route[next].second;

        if (PathFinding2(Hero->PositionX, Hero->PositionY, TargetX, TargetY, &Hero->Path))
        {
            SendMove(Hero, &Hero->Object);
            g_iProgress = next;
            s_iFailedAttempts = 0;
        }
        else if (++s_iFailedAttempts >= 4)
        {
            Cancel();
        }
    }
}
