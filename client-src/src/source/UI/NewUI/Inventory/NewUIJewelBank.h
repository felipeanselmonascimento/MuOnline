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
            // Skin "relicário antigo" (arte própria, Data\Local\JewelBank).
            IMAGE_JB_ROW = BITMAP_JEWEL_BANK_BEGIN,	// jb_row.OZT   (164x24, dark bar)
            IMAGE_JB_ARROW,							// jb_arrow.OZT (20x69, 3 states 20x23)
            IMAGE_JB_POPUP,							// jb_popup.OZT (150x118, fundo do diálogo de saque)
            IMAGE_JB_BTN,							// jb_btn.OZT   (62x22, botão dourado Take/Close)
        };

        enum
        {
            JEWEL_TYPE_COUNT = 10,

            // Sem painel de fundo: a janela são 11 barras empilhadas — a do
            // título ("Jewels Bank") + as 10 de joia.
            JB_ROW_STEP = 24,
            JB_ROW_HEIGHT = 24,
            JB_ROW_MARGIN_X = 0,
            JB_ROW_START_Y = JB_ROW_STEP,
            JB_WIDTH = 164,
            JB_HEIGHT = JB_ROW_STEP * (JEWEL_TYPE_COUNT + 1),
            JB_ROW_WIDTH = JB_WIDTH - JB_ROW_MARGIN_X * 2,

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
