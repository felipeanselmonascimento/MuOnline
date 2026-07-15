// NewUIGuildInfoWindow.cpp: implementation of the CNewUIGuildInfoWindow class.
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "I18N/All.h"

#include "UI/NewUI/HUD/NewUIMiniMap.h"
#include "UI/NewUI/NewUISystem.h"
#include "UI/NewUI/Dialogs/NewUICommonMessageBox.h"
#include "UI/NewUI/Dialogs/NewUICustomMessageBox.h"
#include "Audio/DSPlaySound.h"

#include "Guild/NewUIGuildInfoWindow.h"
#include "UI/NewUI/Widgets/NewUIButton.h"
#include "UI/NewUI/Inventory/NewUIMyInventory.h"
#include "GameLogic/Items/CSItemOption.h"
#include "GameLogic/AutoWalk.h"
#include "World/MapInfra/MapManager.h"
#include "Core/Math/ZzzMathLib.h"

extern BYTE m_OccupationState;

// Square mini-map panel, anchored to the top-right corner (REFERENCE 640x480 space).
namespace
{
    constexpr int MMP_W = 340;
    constexpr int MMP_H = 340;
    constexpr int MMP_MARGIN = 10;
    constexpr int MMP_X = 640 - MMP_W - MMP_MARGIN;
    constexpr int MMP_Y = MMP_MARGIN;

    // Mini-map rotation, in degrees. The render, the view anchor and the click->tile
    // inverse MUST all use this same value (art, dots, hero and route rotate together,
    // and the auto-walk click stays aligned). 90 = rotated a quarter-turn to the right
    // (a pedido, jul/2026). Was 0 (north-up); 45 before that (dropped for looking crooked
    // on symmetric maps).
    constexpr float MMP_ROTATION = 90.f;
}

using namespace SEASON3B;

SEASON3B::CNewUIMiniMap::CNewUIMiniMap()
{
    m_pNewUIMng = NULL;
}

SEASON3B::CNewUIMiniMap::~CNewUIMiniMap()
{
    Release();
}

bool SEASON3B::CNewUIMiniMap::Create(CNewUIManager* pNewUIMng, int x, int y)
{
    if (NULL == pNewUIMng)
        return false;

    m_pNewUIMng = pNewUIMng;
    m_pNewUIMng->AddUIObj(SEASON3B::INTERFACE_MINI_MAP, this);

    LoadBitmap(L"Interface\\mini_map_ui_corner.tga", IMAGE_MINIMAP_INTERFACE + 1, GL_LINEAR);
    LoadBitmap(L"Interface\\mini_map_ui_line.jpg", IMAGE_MINIMAP_INTERFACE + 2, GL_LINEAR);
    LoadBitmap(L"Interface\\mini_map_ui_cha.tga", IMAGE_MINIMAP_INTERFACE + 3, GL_LINEAR);
    LoadBitmap(L"Interface\\mini_map_ui_portal.tga", IMAGE_MINIMAP_INTERFACE + 4, GL_LINEAR);
    LoadBitmap(L"Interface\\mini_map_ui_npc.tga", IMAGE_MINIMAP_INTERFACE + 5, GL_LINEAR);
    LoadBitmap(L"Interface\\mini_map_ui_cancel.tga", IMAGE_MINIMAP_INTERFACE + 6, GL_LINEAR);

    // MuLipex: optional custom NPC icons; only load the files that exist, so a
    // missing icon never triggers the LoadBitmap error popup.
    for (int n = 0; n < MAX_NPC_SPOT_ICONS; ++n)
    {
        m_bNpcIconLoaded[n] = false;
        wchar_t IconPath[128];
        mu_swprintf(IconPath, L"Data\\Local\\MiniMap\\npcicon_%02d.ozt", n + 1);
        FILE* pIcon = _wfopen(IconPath, L"rb");
        if (pIcon == NULL)
            continue;
        fclose(pIcon);
        mu_swprintf(IconPath, L"Local\\MiniMap\\npcicon_%02d.tga", n + 1);
        LoadBitmap(IconPath, IMAGE_MINIMAP_INTERFACE + NPC_SPOT_ICON_BASE + n, GL_LINEAR);
        m_bNpcIconLoaded[n] = true;
    }

    m_BtnExit.ChangeButtonImgState(true, IMAGE_MINIMAP_INTERFACE + 6, false);
    m_BtnExit.ChangeButtonInfo(m_Pos.x + 610, 3, 85, 85);
    m_BtnExit.ChangeToolTipText(&I18N::Game::Close388, true);	// 1002 "�ݱ�"

    SetPos(x, y);

    // Hero-centered zoom steps, capped at +-60% around the original client
    // scale (800). Wheel zoom walks levels 0..4; index 5 is an unused spare.
    m_Lenth[0].x = 320;
    m_Lenth[1].x = 560;
    m_Lenth[2].x = 800;
    m_Lenth[3].x = 1040;
    m_Lenth[4].x = 1280;
    m_Lenth[5].x = 1280;
    m_Lenth[0].y = 320;
    m_Lenth[1].y = 560;
    m_Lenth[2].y = 800;
    m_Lenth[3].y = 1040;
    m_Lenth[4].y = 1280;
    m_Lenth[5].y = 1280;
    m_MiniPos = 2;
    m_bSuccess = false;
    return true;
}

void SEASON3B::CNewUIMiniMap::ClosingProcess()
{
    SocketClient->ToGameServer()->SendCloseNpcRequest();
}

float SEASON3B::CNewUIMiniMap::GetLayerDepth()
{
    return 8.1f;
}

void SEASON3B::CNewUIMiniMap::OpenningProcess()
{
}

void SEASON3B::CNewUIMiniMap::Release()
{
    UnloadImages();

    for (int i = 1; i < NPC_SPOT_ICON_BASE + MAX_NPC_SPOT_ICONS; i++)
    {
        DeleteBitmap(IMAGE_MINIMAP_INTERFACE + i);
    }

    if (m_pNewUIMng)
    {
        m_pNewUIMng->RemoveUIObj(this);
        m_pNewUIMng = NULL;
    }
}

void SEASON3B::CNewUIMiniMap::SetPos(int x, int y)
{
    m_BtnExit.ChangeButtonInfo(MMP_X + MMP_W - 27, MMP_Y + 3, 30, 25);
}

void SEASON3B::CNewUIMiniMap::SetBtnPos(int Num, float x, float y, float nx, float ny)
{
    m_Btn_Loc[Num][0] = x;
    m_Btn_Loc[Num][1] = y;
    m_Btn_Loc[Num][2] = nx;
    m_Btn_Loc[Num][3] = ny;
}

bool SEASON3B::CNewUIMiniMap::UpdateKeyEvent()
{
    if (g_pNewUISystem->IsVisible(SEASON3B::INTERFACE_MINI_MAP))
    {
        if (IsPress(VK_ESCAPE) == true || IsPress(VK_TAB) == true)
        {
            g_pNewUISystem->Hide(SEASON3B::INTERFACE_MINI_MAP);
            PlayBuffer(SOUND_CLICK01);
            return false;
        }
    }
    return true;
}

bool SEASON3B::CNewUIMiniMap::Render()
{
    float Rot = MMP_ROTATION;

    if (m_bSuccess == false)
        return m_bSuccess;

    EnableAlphaTest();
    RenderColor(MMP_X, MMP_Y, MMP_W, MMP_H, 0.85f, 1);
    DisableAlphaBlend();
    EnableAlphaTest();
    glColor4f(1.f, 1.f, 1.f, 1.f);

    // Clip the rotated map (and its dots/route) to the square panel.
    float kx = (float)WindowWidth / REFERENCE_WIDTH;
    float ky = (float)WindowHeight / REFERENCE_HEIGHT;
    glEnable(GL_SCISSOR_TEST);
    glScissor((GLint)(MMP_X * kx), (GLint)(WindowHeight - ((MMP_Y + MMP_H) * ky)), (GLsizei)(MMP_W * kx), (GLsizei)(MMP_H * ky));

    float Ty = 0.f;
    float Tx = 0.f;
    GetViewAnchor((float)m_Lenth[m_MiniPos].x, (float)m_Lenth[m_MiniPos].y, Tx, Ty);
    float Ty1;
    float Tx1;
    float uvxy = (41.7f / 64.f);
    float uvxy_Line = 8.f / 8.f;
    float Ui_wid = 35.f;
    float Ui_Hig = 6.f;
    float Rot_Loc = 45.f;
    int i = 0;

    RenderBitRotate(IMAGE_MINIMAP_INTERFACE, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot);

    int NpcWidth = 15;
    int NpcWidthP = 30;
    for (i = 0; i < MAX_MINI_MAP_DATA; i++)
    {
        if (m_Mini_Map_Data[i].Kind > 0)
        {
            Ty1 = (float)(((float)m_Mini_Map_Data[i].Location[0] / 256.f) * m_Lenth[m_MiniPos].y);
            Tx1 = (float)(((float)m_Mini_Map_Data[i].Location[1] / 256.f) * m_Lenth[m_MiniPos].x);
            Rot_Loc = (float)m_Mini_Map_Data[i].Rotation;

            if (m_Mini_Map_Data[i].Kind == 1) //npc
            {
                if (!(gMapManager.WorldActive == WD_34CRYWOLF_1ST && m_OccupationState > 0) || (m_Mini_Map_Data[i].Location[0] == 228 && m_Mini_Map_Data[i].Location[1] == 48 && gMapManager.WorldActive == WD_34CRYWOLF_1ST))
                    RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 5, Tx1, Ty1, NpcWidth, NpcWidth, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot, Rot_Loc, 17.5f / 32.f, 17.5f / 32.f, i);
            }
            else
                if (m_Mini_Map_Data[i].Kind == 2)
                    RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 4, Tx1, Ty1, NpcWidthP, NpcWidthP, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot, Rot_Loc, 17.5f / 32.f, 17.5f / 32.f, 100 + i);
                else if (m_Mini_Map_Data[i].Kind == 3) // monster spawn spot (red dot)
                {
                    glColor4f(1.f, 0.25f, 0.25f, 1.f);
                    RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 5, Tx1, Ty1, NpcWidth, NpcWidth, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot, Rot_Loc, 17.5f / 32.f, 17.5f / 32.f, i);
                    glColor4f(1.f, 1.f, 1.f, 1.f);
                }
                else if (m_Mini_Map_Data[i].Kind == 4) // MuLipex: NPC spot with a custom icon
                {
                    int icon = m_SpotIcon[i] - 1;
                    if (icon >= 0 && icon < MAX_NPC_SPOT_ICONS && m_bNpcIconLoaded[icon])
                        RenderPointRotate(IMAGE_MINIMAP_INTERFACE + NPC_SPOT_ICON_BASE + icon, Tx1, Ty1, 22, 22, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot, 0.f, 1.f, 1.f, i);
                }
        }
        else
            break;
    }

    RenderAutoWalkRoute((float)m_Lenth[m_MiniPos].x, (float)m_Lenth[m_MiniPos].y, Tx, Ty, Rot);

    // Hero marker at his actual map position (moves across the map in overview mode).
    float HeroTy = ((float)Hero->PositionX / 256.f) * m_Lenth[m_MiniPos].y;
    float HeroTx = ((float)Hero->PositionY / 256.f) * m_Lenth[m_MiniPos].x;
    RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 3, HeroTx, HeroTy, 12, 12, m_Lenth[m_MiniPos].x - Tx, m_Lenth[m_MiniPos].y - Ty, m_Lenth[m_MiniPos].x, m_Lenth[m_MiniPos].y, Rot, 0.f, 17.5f / 32.f, 17.5f / 32.f, -1);

    glDisable(GL_SCISSOR_TEST);

    // Simple frame around the square panel.
    EnableAlphaTest();
    glColor4f(0.79f, 0.63f, 0.29f, 1.f);
    RenderColor(MMP_X - 2, MMP_Y - 2, MMP_W + 4, 2, 1.f, 1);
    RenderColor(MMP_X - 2, MMP_Y + MMP_H, MMP_W + 4, 2, 1.f, 1);
    RenderColor(MMP_X - 2, MMP_Y, 2, MMP_H, 1.f, 1);
    RenderColor(MMP_X + MMP_W, MMP_Y, 2, MMP_H, 1.f, 1);

    // RenderColor draws untextured quads; restore the textured state so the
    // exit button (mini_map_ui_cancel.tga) renders with its image again.
    DisableAlphaBlend();
    EnableAlphaTest();
    glColor4f(1.f, 1.f, 1.f, 1.f);

    m_BtnExit.Render(true);

    DisableAlphaBlend();

    Check_Btn(MouseX, MouseY);
    return true;
}

bool SEASON3B::CNewUIMiniMap::Update()
{
    return true;
}

void SEASON3B::CNewUIMiniMap::LoadImages(const wchar_t* Filename)
{
    wchar_t Fname[300];
    int i = 0;
    mu_swprintf(Fname, L"Data\\%ls\\mini_map.ozt", Filename);
    FILE* pFile = _wfopen(Fname, L"rb");

    if (pFile == NULL)
    {
        m_bSuccess = false;
        return;
    }
    else
    {
        m_bSuccess = true;
        fclose(pFile);
        mu_swprintf(Fname, L"%ls\\mini_map.tga", Filename);
        LoadBitmap(Fname, IMAGE_MINIMAP_INTERFACE, GL_LINEAR);
    }

    mu_swprintf(Fname, L"Data\\Local\\%ls\\Minimap\\Minimap_%ls_%ls.bmd", g_strSelectedML.c_str(), Filename, g_strSelectedML.c_str());

    for (i = 0; i < MAX_MINI_MAP_DATA; i++)
    {
        m_Mini_Map_Data[i].Kind = 0;
        m_SpotIcon[i] = 0;
    }

    FILE* fp = _wfopen(Fname, L"rb");

    if (fp != NULL)
    {
        int Size = sizeof(MINI_MAP_FILE);
        BYTE* Buffer = new BYTE[Size * MAX_MINI_MAP_DATA + 45];
        fread(Buffer, (Size * MAX_MINI_MAP_DATA) + 45, 1, fp);

        DWORD dwCheckSum;
        fread(&dwCheckSum, sizeof(DWORD), 1, fp);
        fclose(fp);

        if (dwCheckSum != GenerateCheckSum2(Buffer, (Size * MAX_MINI_MAP_DATA) + 45, 0x2BC1))
        {
            wchar_t Text[256];
            mu_swprintf(Text, L"%ls - File corrupted.", Fname);
            g_ErrorReport.Write(Text);
            MessageBox(g_hWnd, Text, NULL, MB_OK);
            SendMessage(g_hWnd, WM_DESTROY, 0, 0);
        }
        else
        {
            BYTE* pSeek = Buffer;

            for (i = 0; i < MAX_MINI_MAP_DATA; i++)
            {
                BuxConvert(pSeek, Size);
                //memcpy(&(m_Mini_Map_Data[i]), pSeek, Size);

                MINI_MAP_FILE current{ };
                auto target = &(m_Mini_Map_Data[i]);
                memcpy(&current, pSeek, Size);
                memcpy(target, pSeek, Size);

                CMultiLanguage::ConvertFromUtf8(target->Name, current.Name);
                /*int wchars_num = MultiByteToWideChar(CP_UTF8, 0, current.Name, -1, NULL, 0);
                MultiByteToWideChar(CP_UTF8, 0, current.Name, -1, target->Name, wchars_num);
                target->Name[wchars_num] = L'\0';*/
                pSeek += Size;
            }
        }

        delete[] Buffer;
    }

    LoadMonsterSpots(Filename);
    LoadNpcSpots(Filename);
}

void SEASON3B::CNewUIMiniMap::LoadMonsterSpots(const wchar_t* WorldName)
{
    wchar_t Fname[300];
    mu_swprintf(Fname, L"Data\\Local\\MonsterSpots_%ls.txt", WorldName);
    FILE* fp = _wfopen(Fname, L"rt");
    if (fp == NULL)
    {
        return;
    }

    int slot = 0;
    while (slot < MAX_MINI_MAP_DATA && m_Mini_Map_Data[slot].Kind > 0)
    {
        slot++;
    }

    char line[256];
    while (slot < MAX_MINI_MAP_DATA && fgets(line, sizeof(line), fp) != NULL)
    {
        int x = 0, y = 0;
        char name[128] = "";
        if (sscanf(line, "%d %d %127[^\r\n]", &x, &y, name) >= 2)
        {
            m_Mini_Map_Data[slot].Kind = 3;
            m_Mini_Map_Data[slot].Location[0] = x;
            m_Mini_Map_Data[slot].Location[1] = y;
            m_Mini_Map_Data[slot].Rotation = 0;
            CMultiLanguage::ConvertFromUtf8(m_Mini_Map_Data[slot].Name, name);
            slot++;
        }
    }

    fclose(fp);
}

// MuLipex: NPC markers with a custom icon. One line per NPC in
// Data\Local\NpcSpots_World<N>.txt: "X Y ICONE Nome" (tile coords 0-255, ICONE =
// 1-based index into npcicon_XX.OZT). Same editable-text idea as MonsterSpots.
void SEASON3B::CNewUIMiniMap::LoadNpcSpots(const wchar_t* WorldName)
{
    wchar_t Fname[300];
    mu_swprintf(Fname, L"Data\\Local\\NpcSpots_%ls.txt", WorldName);
    FILE* fp = _wfopen(Fname, L"rt");
    if (fp == NULL)
    {
        return;
    }

    int slot = 0;
    while (slot < MAX_MINI_MAP_DATA && m_Mini_Map_Data[slot].Kind > 0)
    {
        slot++;
    }

    char line[256];
    while (slot < MAX_MINI_MAP_DATA && fgets(line, sizeof(line), fp) != NULL)
    {
        int x = 0, y = 0, icon = 0;
        char name[128] = "";
        if (sscanf(line, "%d %d %d %127[^\r\n]", &x, &y, &icon, name) >= 3)
        {
            m_Mini_Map_Data[slot].Kind = 4;
            m_Mini_Map_Data[slot].Location[0] = x;
            m_Mini_Map_Data[slot].Location[1] = y;
            m_Mini_Map_Data[slot].Rotation = 0;
            m_SpotIcon[slot] = icon;
            CMultiLanguage::ConvertFromUtf8(m_Mini_Map_Data[slot].Name, name);
            slot++;
        }
    }

    fclose(fp);
}

void SEASON3B::CNewUIMiniMap::RenderAutoWalkRoute(float W, float H, float Tx, float Ty, float Rot)
{
    if (!AutoWalk::g_bActive)
    {
        return;
    }

    // Dashed line following the actual computed route (skips walls/buildings),
    // starting from the hero's current progress along it.
    float TyT = ((float)AutoWalk::g_iTargetX / 256.f) * H;
    float TxT = ((float)AutoWalk::g_iTargetY / 256.f) * W;

    glColor4f(1.f, 0.85f, 0.3f, 0.9f);
    for (size_t s = AutoWalk::g_iProgress; s < AutoWalk::g_Route.size(); s += 5)
    {
        float ix = ((float)AutoWalk::g_Route[s].second / 256.f) * W;
        float iy = ((float)AutoWalk::g_Route[s].first / 256.f) * H;
        RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 5, ix, iy, 5, 5, W - Tx, H - Ty, W, H, Rot, 0.f, 17.5f / 32.f, 17.5f / 32.f, -1);
    }

    glColor4f(1.f, 0.2f, 0.2f, 1.f);
    RenderPointRotate(IMAGE_MINIMAP_INTERFACE + 5, TxT, TyT, 12, 12, W - Tx, H - Ty, W, H, Rot, 0.f, 17.5f / 32.f, 17.5f / 32.f, -1);
    glColor4f(1.f, 1.f, 1.f, 1.f);
}

void SEASON3B::CNewUIMiniMap::GetViewAnchor(float W, float H, float& Tx, float& Ty)
{
    // All zoom levels are hero-centered (the old whole-map overview mode was
    // dropped along with the wide 240..1800 zoom range).
    Ty = ((float)Hero->PositionX / 256.f) * H;
    Tx = ((float)Hero->PositionY / 256.f) * W;

    // The legacy transform projects the anchor onto the screen center; shift it
    // so the anchor lands on the center of our top-right panel instead.
    float kx = (float)WindowWidth / REFERENCE_WIDTH;
    float ky = (float)WindowHeight / REFERENCE_HEIGHT;

    vec3_t Angle, e1, e2, r1, r2;
    float Matrix[3][4];
    Vector(0.f, 0.f, MMP_ROTATION, Angle);
    AngleMatrix(Angle, Matrix);
    Vector(1.f, 0.f, 0.f, e1);
    Vector(0.f, 1.f, 0.f, e2);
    VectorRotate(e1, Matrix, r1);
    VectorRotate(e2, Matrix, r2);

    float targetX = (MMP_X + (MMP_W * 0.5f)) * kx;
    float targetY = (float)WindowHeight - ((MMP_Y + (MMP_H * 0.5f)) * ky);
    float Dx = targetX - (WindowWidth / 2.f);   // no +25: RenderPointRotate no longer nudges X
    float Dy = targetY - (WindowHeight / 2.f);

    float px = r1[0] * Dx + r1[1] * Dy;
    float py = r2[0] * Dx + r2[1] * Dy;

    Tx -= px / kx;
    Ty += py / ky;
}

bool SEASON3B::CNewUIMiniMap::MouseToTile(int mx, int my, int& outTileX, int& outTileY)
{
    // Numerically inverts the transform used by RenderPointRotate, so a click on
    // the rotated mini-map resolves to the tile under the cursor.
    float W = (float)m_Lenth[m_MiniPos].x;
    float H = (float)m_Lenth[m_MiniPos].y;
    if (W <= 0.f || H <= 0.f)
    {
        return false;
    }

    float kx = (float)WindowWidth / REFERENCE_WIDTH;
    float ky = (float)WindowHeight / REFERENCE_HEIGHT;

    // Same rotation base as the render path.
    vec3_t Angle, e1, e2, r1, r2;
    float Matrix[3][4];
    Vector(0.f, 0.f, MMP_ROTATION, Angle);
    AngleMatrix(Angle, Matrix);
    Vector(1.f, 0.f, 0.f, e1);
    Vector(0.f, 1.f, 0.f, e2);
    VectorRotate(e1, Matrix, r1);
    VectorRotate(e2, Matrix, r2);

    // Mouse (REFERENCE space, top-left origin) -> GL window space (bottom-left origin).
    float sx = mx * kx;
    float sy = (float)WindowHeight - (my * ky);
    float vx = sx - (WindowWidth / 2.f);   // no -25: matches RenderPointRotate (X nudge removed)
    float vy = sy - (WindowHeight / 2.f);

    // p = R^T * v (rotation is orthonormal).
    float px = r1[0] * vx + r1[1] * vy;
    float py = r2[0] * vx + r2[1] * vy;

    float Ty = 0.f;
    float Tx = 0.f;
    GetViewAnchor(W, H, Tx, Ty);

    float Tx1 = Tx + (px / kx);
    float Ty1 = Ty - (py / ky);

    int tileY = (int)((Tx1 * 256.f / W) + 0.5f);
    int tileX = (int)((Ty1 * 256.f / H) + 0.5f);
    if (tileX < 0 || tileX > 255 || tileY < 0 || tileY > 255)
    {
        return false;
    }

    outTileX = tileX;
    outTileY = tileY;
    return true;
}

void SEASON3B::CNewUIMiniMap::UnloadImages()
{
    DeleteBitmap(IMAGE_MINIMAP_INTERFACE);
}

bool SEASON3B::CNewUIMiniMap::UpdateMouseEvent()
{
    bool ret = true;

    if (m_BtnExit.UpdateMouseEvent() == true)
    {
        g_pNewUISystem->Hide(SEASON3B::INTERFACE_MINI_MAP);
        return true;
    }

    // Mouse wheel zooms through the m_Lenth levels (hero-centered, +-30%).
    if (MouseWheel != 0)
    {
        const int wheel = MouseWheel;
        MouseWheel = 0; // consume, so the camera doesn't zoom while the map is open

        m_MiniPos += (wheel > 0) ? 1 : -1;
        if (m_MiniPos < 0)
        {
            m_MiniPos = 0;
        }
        else if (m_MiniPos > 4)
        {
            m_MiniPos = 4;
        }
    }

    if (IsPress(VK_RBUTTON) && CheckMouseIn(MMP_X, MMP_Y, MMP_W, MMP_H))
    {
        int tileX = 0, tileY = 0;
        if (MouseToTile(MouseX, MouseY, tileX, tileY))
        {
            if (AutoWalk::Start(tileX, tileY))
            {
                PlayBuffer(SOUND_CLICK01);
            }
            else
            {
                PlayBuffer(SOUND_CLICK01); // no walkable route (wall/water) - just feedback, no walk
            }
        }
        return false;
    }

    if (IsPress(VK_LBUTTON))
    {
        ret = Check_Mouse(MouseX, MouseY);
        if (ret == false)
        {
            PlayBuffer(SOUND_CLICK01);
        }
    }

    if (CheckMouseIn(MMP_X - 2, MMP_Y - 2, MMP_W + 4, MMP_H + 4))
    {
        return false;
    }

    return ret;
}

bool SEASON3B::CNewUIMiniMap::Check_Mouse(int mx, int my)
{
    return true;
}

bool SEASON3B::CNewUIMiniMap::Check_Btn(int mx, int my)
{
    // Tooltips only for dots inside the visible panel.
    if (mx < MMP_X || mx > MMP_X + MMP_W || my < MMP_Y || my > MMP_Y + MMP_H)
    {
        return false;
    }

    int i = 0;
    for (i = 0; i < MAX_MINI_MAP_DATA; i++)
    {
        if (m_Mini_Map_Data[i].Kind > 0)
        {
            if (mx > m_Btn_Loc[i][0] && mx < (m_Btn_Loc[i][0] + m_Btn_Loc[i][2]) && my > m_Btn_Loc[i][1] && my < (m_Btn_Loc[i][1] + m_Btn_Loc[i][3]))
            {
                SIZE Fontsize;
                m_TooltipText = (std::wstring)m_Mini_Map_Data[i].Name;
                g_pRenderText->SetFont(g_hFont);
                GetTextExtentPoint32(g_pRenderText->GetFontDC(), m_TooltipText.c_str(), m_TooltipText.size(), &Fontsize);

                Fontsize.cx = Fontsize.cx / ((float)WindowWidth / REFERENCE_WIDTH);
                Fontsize.cy = Fontsize.cy / ((float)WindowHeight / REFERENCE_HEIGHT);

                int x = m_Btn_Loc[i][0] + ((m_Btn_Loc[i][2] / 2) - (Fontsize.cx / 2));
                int y = m_Btn_Loc[i][1] + m_Btn_Loc[i][3] + 2;

                y = m_Btn_Loc[i][1] - (Fontsize.cy + 2);

                DWORD backuptextcolor = g_pRenderText->GetTextColor();
                DWORD backuptextbackcolor = g_pRenderText->GetBgColor();

                g_pRenderText->SetTextColor(RGBA(255, 255, 255, 255));
                g_pRenderText->SetBgColor(RGBA(0, 0, 0, 180));
                g_pRenderText->RenderText(x, y, m_TooltipText.c_str(), Fontsize.cx + 6, 0, RT3_SORT_CENTER);

                g_pRenderText->SetTextColor(backuptextcolor);
                g_pRenderText->SetBgColor(backuptextbackcolor);

                return true;
            }
        }
        else
            break;
    }
    return false;
}