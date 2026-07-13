//////////////////////////////////////////////////////////////////////
// NewUIJewelBank.h: MuLipex custom feature — the Jewels Bank window.
//
// Account-wide jewel storage. The window shows one row per jewel type
// with the banked amount and a "take one" arrow. Depositing is done from
// the inventory: Ctrl+Right-Click a jewel to send it (whole stack) to the
// bank — see CNewUIInventoryActionController::TryDepositJewelToBank. All
// actions go through the server chat command "/jbank"; the server answers
// with a blue message "[JBANK] c1 .. c10" which WSclient.cpp routes to
// OnServerSync() instead of printing it to the system log.
//
// The frame reuses the standard window pieces (newui_msgbox_back +
// newui_item_back04/02/03) so it matches the native inventory look;
// the row bars and the golden take-arrows come from the MuPad
// interface pack (Data\Local\JewelBank\jb_*.OZT, sources versioned
// in client-src/mulipex-data).
//////////////////////////////////////////////////////////////////////

#pragma once

#include "UI/NewUI/NewUIBase.h"
#include "UI/NewUI/NewUIManager.h"
#include "UI/NewUI/NewUI3DRenderMng.h"
#include "UI/NewUI/Widgets/NewUIButton.h"
#include "UI/NewUI/Dialogs/NewUICommonMessageBox.h"
#include "UI/NewUI/Inventory/NewUIMyInventory.h"

namespace SEASON3B
{
    class CNewUIJewelBank : public CNewUIObj, public INewUI3DRenderObj
    {
    public:
        enum IMAGE_LIST
        {
            // Standard frame (shared indices, same files as the other windows).
            IMAGE_JB_BACK = CNewUIMessageBoxMng::IMAGE_MSGBOX_BACK,			//. newui_msgbox_back.jpg
            IMAGE_JB_FRAME_TOP = CNewUIMyInventory::IMAGE_INVENTORY_BACK_TOP2,	//. newui_item_back04.tga (190,64) — com X no canto
            IMAGE_JB_FRAME_LEFT = CNewUIMyInventory::IMAGE_INVENTORY_BACK_LEFT,	//. newui_item_back02-l.tga (21,320)
            IMAGE_JB_FRAME_RIGHT = CNewUIMyInventory::IMAGE_INVENTORY_BACK_RIGHT,	//. newui_item_back02-r.tga (21,320)
            IMAGE_JB_FRAME_BOTTOM = CNewUIMyInventory::IMAGE_INVENTORY_BACK_BOTTOM,	//. newui_item_back03.tga (190,45)

            // MuPad skin pieces.
            IMAGE_JB_ROW = BITMAP_JEWEL_BANK_BEGIN,	// jb_row.OZT   (88x30, dark bar)
            IMAGE_JB_ARROW,							// jb_arrow.OZT (20x69, 3 states 20x23)
        };

        enum
        {
            JEWEL_TYPE_COUNT = 10,

            JB_WIDTH = 190,
            JB_HEIGHT = 339,
            JB_ROW_START_Y = 52,
            JB_ROW_STEP = 24,
            JB_ROW_HEIGHT = 24,
            JB_ROW_MARGIN_X = 13,
            JB_ROW_WIDTH = JB_WIDTH - JB_ROW_MARGIN_X * 2,
            // Kept at its native size (newui_item_back03.tga is 190x45) — stretching it
            // shorter squashes the border artwork instead of trimming empty space.
            JB_FOOTER_HEIGHT = 45,

            // "Take amount" dialog (opens when a row with stock is clicked).
            JB_DLG_WIDTH = 150,
            JB_DLG_HEIGHT = 118,
            JB_DLG_OFFSET_Y = 110,
            JB_AMOUNT_MAX_DIGITS = 3,
        };

    private:
        CNewUIManager* m_pNewUIMng;
        CNewUI3DRenderMng* m_pNewUI3DRenderMng;
        POINT m_Pos;
        CNewUIButton m_BtnTake[JEWEL_TYPE_COUNT];
        int m_Counts[JEWEL_TYPE_COUNT];

        // "Take amount" dialog state.
        int m_iDialogJewel;					//. -1 = closed; otherwise row index
        wchar_t m_szAmount[JB_AMOUNT_MAX_DIGITS + 1];
        bool m_bTakeHover, m_bCloseHover;

    public:
        CNewUIJewelBank();
        virtual ~CNewUIJewelBank();

        bool Create(CNewUI3DRenderMng* pNewUI3DRenderMng, CNewUIManager* pNewUIMng, int x, int y);
        void Release();

        void SetPos(int x, int y);

        bool UpdateMouseEvent();
        bool UpdateKeyEvent();
        bool Update();
        bool Render();

        void Render3D();				//. jewel icons (separate 3D pass)
        bool IsVisible() const;

        float GetLayerDepth();	//. 4.2f

        void OpenningProcess();
        void ClosingProcess();

        // Called from ReceiveNotice() with the text after the "[JBANK]" tag.
        void OnServerSync(const wchar_t* pszCounts);

    private:
        bool BtnProcess();
        void RenderFrame();
        void RenderRows();
        void RenderTakeDialog();
        bool ProcessTakeDialog();
        void ProcessTakeDialogKeys();
        void OpenTakeDialog(int iJewel);
        void CloseTakeDialog();
        void SendTake();
        void GetTakeDialogPos(int& x, int& y) const;
        void RequestSync();
        void LoadImages();
        void UnloadImages();
    };
}
