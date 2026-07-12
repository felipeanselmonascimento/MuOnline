#pragma once

#include <vector>
#include <utility>

// Auto-walk started from the mini-map: right-click on the map computes a full
// walkable route (BFS over the terrain collision map) and the hero follows it
// in short segments (even with the map closed) until it arrives, the player
// presses the left mouse button, or the world changes.
namespace AutoWalk
{
    typedef std::pair<unsigned char, unsigned char> RoutePoint; // (tileX, tileY)

    extern bool g_bActive;
    extern int g_iTargetX;
    extern int g_iTargetY;
    extern std::vector<RoutePoint> g_Route;
    extern size_t g_iProgress; // index of the route point the hero is currently around

    // Returns false when no walkable route to the target exists.
    bool Start(int iTileX, int iTileY);
    void Cancel();

    // Called once per frame from MoveHero().
    void Update();
}
