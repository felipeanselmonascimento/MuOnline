// NewUIJewelBank.cpp: MuLipex custom feature — the Jewels Bank window.
//////////////////////////////////////////////////////////////////////

#include "stdafx.h"
#include "UI/NewUI/Inventory/NewUIJewelBank.h"

#include "Audio/DSPlaySound.h"
#include "UI/NewUI/NewUISystem.h"
#include "UI/NewUI/NewUICommon.h"
#include "Engine/Object/ZzzInventory.h"
#include "Engine/Object/ZzzCharacter.h"
#include "Network/Server/WSclient.h"

using namespace SEASON3B;

namespace
{
    // Client item types in the same order the server's JewelBankService uses.
    constexpr int JewelItemTypes[CNewUIJewelBank::JEWEL_TYPE_COUNT] =
    {
        ITEM_JEWEL_OF_BLESS,
        ITEM_JEWEL_OF_SOUL,
        ITEM_JEWEL_OF_LIFE,
        ITEM_JEWEL_OF_CREATION,
        ITEM_JEWEL_OF_GUARDIAN,
        ITEM_GEMSTONE,
        ITEM_JEWEL_OF_HARMONY,
        ITEM_JEWEL_OF_CHAOS,
        ITEM_LOWER_REFINE_STONE,
        ITEM_HIGHER_REFINE_STONE,
    };

    // Per-type shrink of the 3D icon: the Gemstone's stock scale (0.0035)
    // overflows the 24px row bar.
    constexpr float JewelIconScale[CNewUIJewelBank::JEWEL_TYPE_COUNT] =
    {
        1.f, 1.f, 1.f, 1.f, 1.f, 0.5f, 1.f, 1.f, 1.f, 1.f,
    };
}

CNewUIJewelBank::CNewUIJewelBank()
{
    m_pNewUIMng = NULL;
    m_pNewUI3DRenderMng = NULL;
    memset(&m_Pos, 0, sizeof(POINT));
    memset(m_Counts, 0, sizeof(m_Counts));
    m_iDialogJewel = -1;
    memset(m_szAmount, 0, sizeof(m_szAmount));
    m_bTakeHover = false;
    m_bCloseHover = false;
}

CNewUIJewelBank::~CNewUIJewelBank()
{
    Release();
}

bool CNewUIJewelBank::Create(CNewUI3DRenderMng* pNewUI3DRenderMng, CNewUIManager* pNewUIMng, int x, int y)
{
    if (NULL == pNewUI3DRenderMng || NULL == pNewUIMng)
        return false;

    m_pNewUIMng = pNewUIMng;
    m_pNewUIMng->AddUIObj(SEASON3B::INTERFACE_JEWEL_BANK, this);

    m_pNewUI3DRenderMng = pNewUI3DRenderMng;
    m_pNewUI3DRenderMng->Add3DRenderObj(this, INVENTORY_CAMERA_Z_ORDER);

    LoadImages();

    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        m_BtnTake[i].ChangeButtonImgState(true, IMAGE_JB_ARROW, true);
    }

    SetPos(x, y);

    Show(false);

    return true;
}

void CNewUIJewelBank::Release()
{
    UnloadImages();

    if (m_pNewUI3DRenderMng)
    {
        m_pNewUI3DRenderMng->Remove3DRenderObj(this);
        m_pNewUI3DRenderMng = NULL;
    }

    if (m_pNewUIMng)
    {
        m_pNewUIMng->RemoveUIObj(this);
        m_pNewUIMng = NULL;
    }
}

void CNewUIJewelBank::SetPos(int x, int y)
{
    m_Pos.x = x;
    m_Pos.y = y;

    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        int iRowY = m_Pos.y + JB_ROW_START_Y + i * JB_ROW_STEP;
        m_BtnTake[i].ChangeButtonInfo(m_Pos.x + JB_ROW_MARGIN_X + JB_ROW_WIDTH + 4, iRowY + 5, 15, 12);
    }
}

bool CNewUIJewelBank::UpdateMouseEvent()
{
    if (true == BtnProcess())
        return false;

    if (SEASON3B::CheckMouseIn(m_Pos.x, m_Pos.y, JB_WIDTH, JB_HEIGHT))
        return false;

    return true;
}

bool CNewUIJewelBank::UpdateKeyEvent()
{
    if (g_pNewUISystem->IsVisible(SEASON3B::INTERFACE_JEWEL_BANK) == true)
    {
        if (m_iDialogJewel >= 0)
        {
            if (SEASON3B::IsPress(VK_ESCAPE) == true)
            {
                CloseTakeDialog();
                return false;
            }

            ProcessTakeDialogKeys();

            // Swallow every other key while the dialog is open, so typing the
            // amount doesn't trigger hotbar/window shortcuts (digits, J, V...).
            return false;
        }

        if (SEASON3B::IsPress(VK_ESCAPE) == true)
        {
            g_pNewUISystem->Hide(SEASON3B::INTERFACE_JEWEL_BANK);
            return false;
        }
    }

    return true;
}

bool CNewUIJewelBank::Update()
{
    return true;
}

bool CNewUIJewelBank::Render()
{
    EnableAlphaTest();
    glColor4f(1.f, 1.f, 1.f, 1.f);

    RenderFrame();
    RenderRows();

    if (m_iDialogJewel >= 0)
    {
        RenderTakeDialog();
    }

    DisableAlphaBlend();

    return true;
}

void CNewUIJewelBank::Render3D()
{
    int iDlgX = 0, iDlgY = 0;
    if (m_iDialogJewel >= 0)
    {
        GetTakeDialogPos(iDlgX, iDlgY);
        ::RenderItem3D(float(iDlgX + (JB_DLG_WIDTH - 26) / 2), float(iDlgY + 22), 26.f, 30.f, JewelItemTypes[m_iDialogJewel], 0, 0, 0, false, JewelIconScale[m_iDialogJewel] * 1.3f);
    }

    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        int iRowY = m_Pos.y + JB_ROW_START_Y + i * JB_ROW_STEP;

        // The 3D pass draws on top of the 2D dialog — skip icons of rows the
        // dialog covers, otherwise they'd float over it.
        if (m_iDialogJewel >= 0 && iRowY + JB_ROW_HEIGHT > iDlgY && iRowY < iDlgY + JB_DLG_HEIGHT)
        {
            continue;
        }

        ::RenderItem3D(float(m_Pos.x + JB_ROW_MARGIN_X + 6), float(iRowY + 3), 18.f, 18.f, JewelItemTypes[i], 0, 0, 0, false, JewelIconScale[i]);
    }
}

bool CNewUIJewelBank::IsVisible() const
{
    return CNewUIObj::IsVisible();
}

void CNewUIJewelBank::RenderFrame()
{
    const float x = float(m_Pos.x);
    // 9-slice vertical da moldura do Mudream: topo e base nativos, meio esticado.
    RenderImageStretch(IMAGE_JB_TOP, x, float(m_Pos.y),
        float(JB_WIDTH), float(JB_TOP_H), 0.f, 0.f, 329.f, 75.f, RGBA(255, 255, 255, 255));
    RenderImageStretch(IMAGE_JB_MID, x, float(m_Pos.y + JB_TOP_H),
        float(JB_WIDTH), float(JB_MID_H), 0.f, 0.f, 329.f, 279.f, RGBA(255, 255, 255, 255));
    RenderImageStretch(IMAGE_JB_BOTTOM, x, float(m_Pos.y + JB_TOP_H + JB_MID_H),
        float(JB_WIDTH), float(JB_BOTTOM_H), 0.f, 0.f, 329.f, 38.f, RGBA(255, 255, 255, 255));

    // "Jewels Bank" sobre a barra vermelha.
    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetBgColor(0, 0, 0, 0);
    g_pRenderText->SetTextColor(255, 220, 150, 255);
    g_pRenderText->RenderText(m_Pos.x, m_Pos.y + JB_TITLE_Y, L"Jewels Bank", JB_WIDTH, 0, RT3_SORT_CENTER);

    // Botão de fechar (X) no canto direito da barra de título.
    bool bCloseHover = SEASON3B::CheckMouseIn(m_Pos.x + JB_CLOSE_X, m_Pos.y + JB_CLOSE_Y, JB_CLOSE_SIZE, JB_CLOSE_SIZE);
    RenderImageStretch(IMAGE_JB_CLOSE, float(m_Pos.x + JB_CLOSE_X), float(m_Pos.y + JB_CLOSE_Y),
        float(JB_CLOSE_SIZE), float(JB_CLOSE_SIZE), 0.f, 0.f, 10.f, 10.f,
        bCloseHover ? RGBA(255, 255, 255, 255) : RGBA(210, 200, 160, 255));
}

void CNewUIJewelBank::RenderRows()
{
    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        int iRowX = m_Pos.x + JB_ROW_MARGIN_X;
        int iRowY = m_Pos.y + JB_ROW_START_Y + i * JB_ROW_STEP;

        // Fundo de cada linha (ingame_Box.png do Mudream, 640x164). Realça sob o
        // mouse (branco cheio) vs. levemente escurecido.
        bool bHover = SEASON3B::CheckMouseIn(iRowX, iRowY, JB_ROW_WIDTH, JB_ROW_HEIGHT);
        RenderImageStretch(IMAGE_JB_ROWBG, float(iRowX), float(iRowY), float(JB_ROW_WIDTH), float(JB_ROW_HEIGHT), 0.f, 0.f, 640.f, 164.f,
            bHover ? RGBA(255, 255, 255, 255) : RGBA(205, 205, 210, 255));

        wchar_t szName[128] = { 0, };
        GetItemName(JewelItemTypes[i], 0, szName);

        g_pRenderText->SetFont(g_hFont);
        g_pRenderText->SetBgColor(0, 0, 0, 0);
        g_pRenderText->SetTextColor(255, 210, 90, 255);
        g_pRenderText->RenderText(iRowX + 26, iRowY + 6, szName);

        wchar_t szCount[16] = { 0, };
        mu_swprintf(szCount, L"%d", m_Counts[i]);
        g_pRenderText->SetTextColor(255, 235, 140, 255);
        g_pRenderText->RenderText(iRowX, iRowY + 6, szCount, JB_ROW_WIDTH - 10, 0, RT3_SORT_RIGHT);

        if (m_Counts[i] > 0)
        {
            m_BtnTake[i].Render();
        }
    }
}

bool CNewUIJewelBank::BtnProcess()
{
    if (m_iDialogJewel >= 0)
    {
        return ProcessTakeDialog();
    }

    // Botão de fechar (X) da barra de título.
    if (SEASON3B::IsRelease(VK_LBUTTON) &&
        SEASON3B::CheckMouseIn(m_Pos.x + JB_CLOSE_X, m_Pos.y + JB_CLOSE_Y, JB_CLOSE_SIZE, JB_CLOSE_SIZE))
    {
        g_pNewUISystem->Hide(SEASON3B::INTERFACE_JEWEL_BANK);
        PlayBuffer(SOUND_CLICK01);
        return true;
    }

    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        if (m_Counts[i] > 0 && m_BtnTake[i].UpdateMouseEvent() == true)
        {
            wchar_t szCommand[32] = { 0, };
            mu_swprintf(szCommand, L"/jbank take %d", i + 1);
            SocketClient->ToGameServer()->SendPublicChatMessage(Hero->ID, szCommand);
            PlayBuffer(SOUND_CLICK01);
            return true;
        }
    }

    // Clicking a row (outside the arrow) opens the "take amount" dialog.
    if (SEASON3B::IsRelease(VK_LBUTTON))
    {
        for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
        {
            int iRowY = m_Pos.y + JB_ROW_START_Y + i * JB_ROW_STEP;
            if (m_Counts[i] > 0 && SEASON3B::CheckMouseIn(m_Pos.x + JB_ROW_MARGIN_X, iRowY, JB_ROW_WIDTH, JB_ROW_HEIGHT))
            {
                OpenTakeDialog(i);
                return true;
            }
        }
    }

    return false;
}

void CNewUIJewelBank::GetTakeDialogPos(int& x, int& y) const
{
    x = m_Pos.x + (JB_WIDTH - JB_DLG_WIDTH) / 2;
    y = m_Pos.y + JB_DLG_OFFSET_Y;
}

void CNewUIJewelBank::OpenTakeDialog(int iJewel)
{
    m_iDialogJewel = iJewel;
    m_szAmount[0] = 0;
    PlayBuffer(SOUND_CLICK01);
}

void CNewUIJewelBank::CloseTakeDialog()
{
    m_iDialogJewel = -1;
    PlayBuffer(SOUND_CLICK01);
}

void CNewUIJewelBank::SendTake()
{
    if (m_iDialogJewel < 0)
        return;

    // Campo começa vazio — sem número digitado, o Take não faz nada.
    int iAmount = _wtoi(m_szAmount);
    if (iAmount < 1)
        return;

    if (iAmount > m_Counts[m_iDialogJewel])
    {
        g_pSystemLogBox->AddText(L"You don't have that many jewels.", SEASON3B::TYPE_ERROR_MESSAGE);
        return;
    }

    wchar_t szCommand[48] = { 0, };
    mu_swprintf(szCommand, L"/jbank take %d %d", m_iDialogJewel + 1, iAmount);
    SocketClient->ToGameServer()->SendPublicChatMessage(Hero->ID, szCommand);

    CloseTakeDialog();
}

void CNewUIJewelBank::ProcessTakeDialogKeys()
{
    size_t iLen = wcslen(m_szAmount);

    if (SEASON3B::IsPress(VK_BACK) && iLen > 0)
    {
        m_szAmount[iLen - 1] = 0;
        return;
    }

    if (SEASON3B::IsPress(VK_RETURN))
    {
        SendTake();
        return;
    }

    if (iLen >= JB_AMOUNT_MAX_DIGITS)
        return;

    for (int iDigit = 0; iDigit <= 9; iDigit++)
    {
        if (SEASON3B::IsPress('0' + iDigit) || SEASON3B::IsPress(VK_NUMPAD0 + iDigit))
        {
            m_szAmount[iLen] = wchar_t('0' + iDigit);
            m_szAmount[iLen + 1] = 0;
            return;
        }
    }
}

bool CNewUIJewelBank::ProcessTakeDialog()
{
    if (SEASON3B::IsRelease(VK_LBUTTON))
    {
        if (m_bTakeHover)
        {
            SendTake();
            return true;
        }

        if (m_bCloseHover)
        {
            CloseTakeDialog();
            return true;
        }
    }

    // Swallow every click while the dialog is open.
    return SEASON3B::IsPress(VK_LBUTTON) || SEASON3B::IsRelease(VK_LBUTTON);
}

void CNewUIJewelBank::RenderTakeDialog()
{
    int iDlgX, iDlgY;
    GetTakeDialogPos(iDlgX, iDlgY);

    // A arte do popup já traz fundo e borda dourada.
    RenderImageStretch(IMAGE_JB_POPUP, float(iDlgX), float(iDlgY), float(JB_DLG_WIDTH), float(JB_DLG_HEIGHT), 0.f, 0.f, float(JB_DLG_WIDTH), float(JB_DLG_HEIGHT), RGBA(255, 255, 255, 255));

    wchar_t szName[128] = { 0, };
    GetItemName(JewelItemTypes[m_iDialogJewel], 0, szName);

    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetBgColor(0, 0, 0, 0);
    g_pRenderText->SetTextColor(255, 204, 66, 255);
    g_pRenderText->RenderText(iDlgX, iDlgY + 8, szName, JB_DLG_WIDTH, 0, RT3_SORT_CENTER);

    // (The 3D jewel is drawn at iDlgY+22 in the Render3D pass.)

    // Amount box.
    int iBoxX = iDlgX + (JB_DLG_WIDTH - 90) / 2;
    int iBoxY = iDlgY + 58;
    RenderImageStretch(IMAGE_JB_ROW, float(iBoxX), float(iBoxY), 90.f, 20.f, 0.f, 0.f, 164.f, 24.f, RGBA(255, 255, 255, 255));
    if (m_szAmount[0] != 0)
    {
        // RenderText com string vazia desenha lixo (reusa o último glifo).
        g_pRenderText->SetFont(g_hFont);
        g_pRenderText->SetTextColor(255, 230, 120, 255);
        g_pRenderText->RenderText(iBoxX, iBoxY + 5, m_szAmount, 90, 0, RT3_SORT_CENTER);
    }

    // Take / Close buttons.
    int iBtnY = iDlgY + 86;
    int iTakeX = iDlgX + 10;
    int iCloseX = iDlgX + JB_DLG_WIDTH - 10 - 62;

    m_bTakeHover = SEASON3B::CheckMouseIn(iTakeX, iBtnY, 62, 22);
    m_bCloseHover = SEASON3B::CheckMouseIn(iCloseX, iBtnY, 62, 22);

    RenderImageStretch(IMAGE_JB_BTN, float(iTakeX), float(iBtnY), 62.f, 22.f, 0.f, 0.f, 62.f, 22.f, m_bTakeHover ? RGBA(255, 255, 255, 255) : RGBA(210, 210, 210, 255));
    RenderImageStretch(IMAGE_JB_BTN, float(iCloseX), float(iBtnY), 62.f, 22.f, 0.f, 0.f, 62.f, 22.f, m_bCloseHover ? RGBA(255, 255, 255, 255) : RGBA(210, 210, 210, 255));

    // Texto escuro — o botão da skin é dourado claro.
    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetTextColor(45, 30, 8, 255);
    g_pRenderText->RenderText(iTakeX, iBtnY + 6, L"Take", 62, 0, RT3_SORT_CENTER);
    g_pRenderText->RenderText(iCloseX, iBtnY + 6, L"Close", 62, 0, RT3_SORT_CENTER);
}

float CNewUIJewelBank::GetLayerDepth()
{
    return 4.2f;
}

void CNewUIJewelBank::OpenningProcess()
{
    PlayBuffer(SOUND_CLICK01);
    RequestSync();
}

void CNewUIJewelBank::ClosingProcess()
{
    m_iDialogJewel = -1;
    PlayBuffer(SOUND_CLICK01);
}

void CNewUIJewelBank::OnServerSync(const wchar_t* pszCounts)
{
    int aiCounts[JEWEL_TYPE_COUNT] = { 0, };
    int iParsed = swscanf(pszCounts, L"%d %d %d %d %d %d %d %d %d %d",
        &aiCounts[0], &aiCounts[1], &aiCounts[2], &aiCounts[3], &aiCounts[4],
        &aiCounts[5], &aiCounts[6], &aiCounts[7], &aiCounts[8], &aiCounts[9]);

    if (iParsed == JEWEL_TYPE_COUNT)
    {
        memcpy(m_Counts, aiCounts, sizeof(m_Counts));
    }
}

void CNewUIJewelBank::RequestSync()
{
    if (SocketClient != NULL && Hero != NULL)
    {
        SocketClient->ToGameServer()->SendPublicChatMessage(Hero->ID, L"/jbank");
    }
}

void CNewUIJewelBank::LoadImages()
{
    LoadBitmap(L"Local\\JewelBank\\jb_row.tga", IMAGE_JB_ROW, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_arrow.tga", IMAGE_JB_ARROW, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_popup.tga", IMAGE_JB_POPUP, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_btn.tga", IMAGE_JB_BTN, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_top.tga", IMAGE_JB_TOP, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_mid.tga", IMAGE_JB_MID, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_bottom.tga", IMAGE_JB_BOTTOM, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_close.tga", IMAGE_JB_CLOSE, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_rowbg.tga", IMAGE_JB_ROWBG, GL_LINEAR);
}

void CNewUIJewelBank::UnloadImages()
{
    DeleteBitmap(IMAGE_JB_ROW);
    DeleteBitmap(IMAGE_JB_ARROW);
    DeleteBitmap(IMAGE_JB_POPUP);
    DeleteBitmap(IMAGE_JB_BTN);
    DeleteBitmap(IMAGE_JB_TOP);
    DeleteBitmap(IMAGE_JB_MID);
    DeleteBitmap(IMAGE_JB_BOTTOM);
    DeleteBitmap(IMAGE_JB_CLOSE);
    DeleteBitmap(IMAGE_JB_ROWBG);
}
