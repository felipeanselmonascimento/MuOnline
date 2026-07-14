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
            IMAGE_JB_ROW = BITMAP_JEWEL_BANK_BEGIN,	// jb_row.OZT   (164x24, realce de hover)
            IMAGE_JB_ARROW,							// jb_arrow.OZT (20x69, seta de saque, 3 estados)
            IMAGE_JB_POPUP,							// jb_popup.OZT (150x118, fundo do diálogo de saque)
            IMAGE_JB_BTN,							// jb_btn.OZT   (62x22, botão dourado Take/Close)
            // Moldura 9-slice do Mudream (panel_top/mid/bottom, 329 de largura).
            IMAGE_JB_TOP,							// jb_top.OZT    (329x75, topo + barra vermelha)
            IMAGE_JB_MID,							// jb_mid.OZT    (329x279, meio esticável)
            IMAGE_JB_BOTTOM,						// jb_bottom.OZT (329x38, base)
            IMAGE_JB_CLOSE,							// jb_close.OZT  (10x10, X dourado)
            IMAGE_JB_ROWBG,							// jb_rowbg.OZT  (640x164, ingame_Box, fundo de cada linha)
        };

        enum
        {
            JEWEL_TYPE_COUNT = 10,

            // Janela montada em 3 peças (9-slice vertical): topo e base nativos
            // (nítidos), meio esticado. Largura nativa 329 (sem distorção horizontal).
            JB_WIDTH = 216,			// mais estreito (arte 329 comprimida)
            JB_TOP_H = 40,			// topo mais baixo (arte 75 comprimida)
            JB_BOTTOM_H = 38,		// altura da peça de base
            JB_MID_H = 264,			// meio (cabe 10 linhas de 26)
            JB_HEIGHT = JB_TOP_H + JB_MID_H + JB_BOTTOM_H,	// 342

            JB_TITLE_Y = 23,		// "Jewels Bank" sobre a barra vermelha
            JB_ROW_START_Y = 44,	// y da 1ª linha (logo abaixo do topo)
            JB_ROW_STEP = 26,		// espaçamento entre joias
            JB_ROW_HEIGHT = 23,
            JB_ROW_MARGIN_X = 16,	// recuo lateral (dentro da moldura)
            // -20 reserva a faixa à direita pra seta de saque ficar FORA da barra.
            JB_ROW_WIDTH = JB_WIDTH - JB_ROW_MARGIN_X * 2 - 20,	// 178

            // Botão de fechar (X) — bem pequeno, no círculo à direita do título.
            // O círculo é parte da arte do topo, então a posição escala com JB_WIDTH
            // (199 quando JB_WIDTH era 230 → proporcional).
            JB_CLOSE_SIZE = 8,
            JB_CLOSE_X = 187,
            JB_CLOSE_Y = 24,

            // "Take amount" dialog (opens when a row with stock is clicked).
            JB_DLG_WIDTH = 150,
            JB_DLG_HEIGHT = 118,
            JB_DLG_OFFSET_Y = 130,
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
