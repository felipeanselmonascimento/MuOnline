//////////////////////////////////////////////////////////////////////
// NewUIGuildInfoWindow.h: interface for the CNewUIGuildInfoWindow class.
//////////////////////////////////////////////////////////////////////

#pragma once

#include "UI/NewUI/NewUIBase.h"
#include "UI/NewUI/NewUIManager.h"
#include "UI/NewUI/HUD/NewUIMainFrameWindow.h"
#include "UI/NewUI/HUD/NewUIChatLogWindow.h"
#include "UI/NewUI/Inventory/NewUIMyInventory.h"

namespace SEASON3B
{
    class CNewUIMiniMap : public CNewUIObj
    {
    public:
        enum IMAGE_LIST
        {
            IMAGE_MINIMAP_INTERFACE = BITMAP_MINI_MAP_BEGIN,
        };

        enum MASTER_DATA
        {
            SKILL_ICON_DATA_WDITH = 4,
            SKILL_ICON_DATA_HEIGHT = 8,
            SKILL_ICON_WIDTH = 20,
            SKILL_ICON_HEIGHT = 28,
            SKILL_ICON_STARTX1 = 75,
            SKILL_ICON_STARTY1 = 75,
        };

        enum EVENT_STATE
        {
            EVENT_NONE = 0,
            EVENT_SCROLL_BTN_DOWN,
        };

        // MuLipex: custom NPC icons (Data\Local\MiniMap\npcicon_XX.OZT), referenced by
        // 1-based index from NpcSpots_World<N>.txt. Occupy the free tail of the
        // BITMAP_MINI_MAP range (IMAGE_MINIMAP_INTERFACE + 7 .. + 10).
        enum { NPC_SPOT_ICON_BASE = 7, MAX_NPC_SPOT_ICONS = 4 };

    private:
       std::wstring		m_TooltipText;
        HFONT					m_hToolTipFont;
        DWORD					m_TooltipTextColor;

        CNewUIManager* m_pNewUIMng;
        POINT					m_Pos;
        POINT					m_Width;
        POINT					m_MiniWidth;
        POINT					m_Lenth[6];
        int						m_MiniPos;
        CNewUIButton			m_BtnExit;
        MINI_MAP				m_Mini_Map_Data[MAX_MINI_MAP_DATA];
        float					m_Btn_Loc[MAX_MINI_MAP_DATA][4];
        int						m_SpotIcon[MAX_MINI_MAP_DATA];      // 1-based icon per Kind==4 slot
        bool					m_bNpcIconLoaded[MAX_NPC_SPOT_ICONS];

    public:
        bool					m_bSuccess;
        CNewUIMiniMap();
        virtual ~CNewUIMiniMap();

        bool Create(CNewUIManager* pNewUIMng, int x, int y);
        void Release();

        void SetPos(int x, int y);
        void SetBtnPos(int Num, float x, float y, float nx, float ny);

        bool UpdateMouseEvent();
        bool UpdateKeyEvent();
        bool Update();
        bool Render();

        float GetLayerDepth();	//. 8.1f

        void OpenningProcess();
        void ClosingProcess();
        void OpenMasterLevel(const wchar_t* filename);
        CNewUIButton m_BtnToolTip;
        void LoadImages(const wchar_t* Filename);
        void UnloadImages();

    private:
        void Render_Text();
        void Render_Icon();
        void Render_Scroll();
        bool Check_Mouse(int mx, int my);
        bool Check_Btn(int mx, int my);
        void LoadMonsterSpots(const wchar_t* WorldName);
        void LoadNpcSpots(const wchar_t* WorldName);
        bool MouseToTile(int mx, int my, int& outTileX, int& outTileY);
        void GetViewAnchor(float W, float H, float& Tx, float& Ty);
        void RenderAutoWalkRoute(float W, float H, float Tx, float Ty, float Rot);
    };
}
