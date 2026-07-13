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
    m_bDepositHover = false;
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
        m_BtnTake[i].ChangeButtonInfo(m_Pos.x + JB_ROW_MARGIN_X + JB_ROW_WIDTH - 22, iRowY, 20, 23);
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
    RenderDepositButton();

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

        ::RenderItem3D(float(m_Pos.x + JB_ROW_MARGIN_X + 2), float(iRowY + 1), 20.f, 22.f, JewelItemTypes[i], 0, 0, 0, false, JewelIconScale[i]);
    }
}

bool CNewUIJewelBank::IsVisible() const
{
    return CNewUIObj::IsVisible();
}

void CNewUIJewelBank::RenderFrame()
{
    RenderImage(IMAGE_JB_BACK, float(m_Pos.x), float(m_Pos.y), float(JB_WIDTH), float(JB_HEIGHT));
    RenderImage(IMAGE_JB_FRAME_TOP, float(m_Pos.x), float(m_Pos.y), float(JB_WIDTH), 64.f);
    RenderImage(IMAGE_JB_FRAME_LEFT, float(m_Pos.x), float(m_Pos.y) + 64.f, 21.f, float(JB_HEIGHT) - 64.f - 45.f);
    RenderImage(IMAGE_JB_FRAME_RIGHT, float(m_Pos.x) + float(JB_WIDTH) - 21.f, float(m_Pos.y) + 64.f, 21.f, float(JB_HEIGHT) - 64.f - 45.f);
    RenderImage(IMAGE_JB_FRAME_BOTTOM, float(m_Pos.x), float(m_Pos.y) + float(JB_HEIGHT) - 45.f, float(JB_WIDTH), 45.f);

    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetBgColor(0, 0, 0, 0);
    g_pRenderText->SetTextColor(255, 204, 66, 255);
    g_pRenderText->RenderText(m_Pos.x, m_Pos.y + 25, L"Jewels Bank", JB_WIDTH, 0, RT3_SORT_CENTER);
}

void CNewUIJewelBank::RenderRows()
{
    for (int i = 0; i < JEWEL_TYPE_COUNT; i++)
    {
        int iRowX = m_Pos.x + JB_ROW_MARGIN_X;
        int iRowY = m_Pos.y + JB_ROW_START_Y + i * JB_ROW_STEP;

        bool bHover = SEASON3B::CheckMouseIn(iRowX, iRowY, JB_ROW_WIDTH, JB_ROW_HEIGHT);
        DWORD dwRowColor = bHover ? RGBA(255, 255, 255, 255) : RGBA(200, 200, 200, 255);
        // jb_row.tga is 88x30 inside a power-of-2 padded texture — stretch only
        // the real image region, otherwise the art shrinks inside the quad.
        RenderImageStretch(IMAGE_JB_ROW, float(iRowX), float(iRowY), float(JB_ROW_WIDTH), float(JB_ROW_HEIGHT), 0.f, 0.f, 88.f, 30.f, dwRowColor);

        wchar_t szName[128] = { 0, };
        GetItemName(JewelItemTypes[i], 0, szName);

        g_pRenderText->SetFont(g_hFont);
        g_pRenderText->SetBgColor(0, 0, 0, 0);
        g_pRenderText->SetTextColor(255, 204, 66, 255);
        g_pRenderText->RenderText(iRowX + 28, iRowY + 7, szName);

        wchar_t szCount[16] = { 0, };
        mu_swprintf(szCount, L"%d", m_Counts[i]);
        g_pRenderText->SetTextColor(255, 230, 120, 255);
        g_pRenderText->RenderText(iRowX, iRowY + 7, szCount, JB_ROW_WIDTH - 26, 0, RT3_SORT_RIGHT);

        if (m_Counts[i] > 0)
        {
            m_BtnTake[i].Render();
        }
    }
}

void CNewUIJewelBank::RenderDepositButton()
{
    int iBtnX = m_Pos.x + JB_ROW_MARGIN_X;
    int iBtnY = m_Pos.y + JB_DEPOSIT_Y;

    m_bDepositHover = SEASON3B::CheckMouseIn(iBtnX, iBtnY, JB_ROW_WIDTH, JB_ROW_HEIGHT);
    DWORD dwColor = m_bDepositHover ? RGBA(255, 255, 255, 255) : RGBA(200, 200, 200, 255);
    RenderImageStretch(IMAGE_JB_ROW, float(iBtnX), float(iBtnY), float(JB_ROW_WIDTH), float(JB_ROW_HEIGHT), 0.f, 0.f, 88.f, 30.f, dwColor);

    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetBgColor(0, 0, 0, 0);
    g_pRenderText->SetTextColor(255, 204, 66, 255);
    g_pRenderText->RenderText(iBtnX, iBtnY + 7, L"Deposit Jewels", JB_ROW_WIDTH, 0, RT3_SORT_CENTER);
}

bool CNewUIJewelBank::BtnProcess()
{
    if (m_iDialogJewel >= 0)
    {
        return ProcessTakeDialog();
    }

    // Top-right corner close "X" baked into the standard frame.
    if (g_pNewUISystem->HandleFrameCornerClose(m_Pos, SEASON3B::INTERFACE_JEWEL_BANK))
        return true;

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
            if (m_Counts[i] > 0 && SEASON3B::CheckMouseIn(m_Pos.x + JB_ROW_MARGIN_X, iRowY, JB_ROW_WIDTH - 24, JB_ROW_HEIGHT))
            {
                OpenTakeDialog(i);
                return true;
            }
        }
    }

    if (m_bDepositHover && SEASON3B::IsRelease(VK_LBUTTON))
    {
        SocketClient->ToGameServer()->SendPublicChatMessage(Hero->ID, L"/jbank deposit");
        PlayBuffer(SOUND_CLICK01);
        return true;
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
    wcscpy(m_szAmount, L"1");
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

    int iAmount = _wtoi(m_szAmount);
    if (iAmount < 1)
        iAmount = 1;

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

    RenderImage(IMAGE_JB_BACK, float(iDlgX), float(iDlgY), float(JB_DLG_WIDTH), float(JB_DLG_HEIGHT));

    // Thin golden border (RenderColor disables texturing — restore afterwards).
    glColor4f(0.78f, 0.63f, 0.26f, 1.f);
    RenderColor(float(iDlgX), float(iDlgY), float(JB_DLG_WIDTH), 1.f);
    RenderColor(float(iDlgX), float(iDlgY + JB_DLG_HEIGHT - 1), float(JB_DLG_WIDTH), 1.f);
    RenderColor(float(iDlgX), float(iDlgY), 1.f, float(JB_DLG_HEIGHT));
    RenderColor(float(iDlgX + JB_DLG_WIDTH - 1), float(iDlgY), 1.f, float(JB_DLG_HEIGHT));
    glColor4f(1.f, 1.f, 1.f, 1.f);
    DisableAlphaBlend();
    EnableAlphaTest();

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
    RenderImageStretch(IMAGE_JB_ROW, float(iBoxX), float(iBoxY), 90.f, 20.f, 0.f, 0.f, 88.f, 30.f, RGBA(255, 255, 255, 255));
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

    RenderImageStretch(IMAGE_JB_ROW, float(iTakeX), float(iBtnY), 62.f, 22.f, 0.f, 0.f, 88.f, 30.f, m_bTakeHover ? RGBA(255, 255, 255, 255) : RGBA(200, 200, 200, 255));
    RenderImageStretch(IMAGE_JB_ROW, float(iCloseX), float(iBtnY), 62.f, 22.f, 0.f, 0.f, 88.f, 30.f, m_bCloseHover ? RGBA(255, 255, 255, 255) : RGBA(200, 200, 200, 255));

    g_pRenderText->SetFont(g_hFontBold);
    g_pRenderText->SetTextColor(255, 204, 66, 255);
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
    LoadBitmap(L"Interface\\newui_msgbox_back.jpg", IMAGE_JB_BACK, GL_LINEAR);
    LoadBitmap(L"Interface\\newui_item_back04.tga", IMAGE_JB_FRAME_TOP, GL_LINEAR);
    LoadBitmap(L"Interface\\newui_item_back02-L.tga", IMAGE_JB_FRAME_LEFT, GL_LINEAR);
    LoadBitmap(L"Interface\\newui_item_back02-R.tga", IMAGE_JB_FRAME_RIGHT, GL_LINEAR);
    LoadBitmap(L"Interface\\newui_item_back03.tga", IMAGE_JB_FRAME_BOTTOM, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_row.tga", IMAGE_JB_ROW, GL_LINEAR);
    LoadBitmap(L"Local\\JewelBank\\jb_arrow.tga", IMAGE_JB_ARROW, GL_LINEAR);
}

void CNewUIJewelBank::UnloadImages()
{
    DeleteBitmap(IMAGE_JB_BACK);
    DeleteBitmap(IMAGE_JB_FRAME_TOP);
    DeleteBitmap(IMAGE_JB_FRAME_LEFT);
    DeleteBitmap(IMAGE_JB_FRAME_RIGHT);
    DeleteBitmap(IMAGE_JB_FRAME_BOTTOM);
    DeleteBitmap(IMAGE_JB_ROW);
    DeleteBitmap(IMAGE_JB_ARROW);
}
