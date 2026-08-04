using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanelController : PanelController
{
    [Header("一级按钮与菜单")] [SerializeField] private Button buyButton;
    [SerializeField] private Button SellButton;
    [SerializeField] private TMP_Text currencyAmountText;

    [Header("二级列表")] [SerializeField] private ItemPanelController itemPanel;

    [Header("交互区域")] [SerializeField] private CanvasGroup leftPart;
    [SerializeField] private CanvasGroup itemPanelCanvasGroup;

    [Header("Confirm Popup")] [Header("Popup")] [SerializeField]
    private RectTransform confirmPopup;

    [SerializeField] private TMP_Text popupText;
    [SerializeField] private TMP_Text popupTitle;
    [SerializeField] private Button popupConfirmButton;
    [SerializeField] private Button popupCancelButton;
    private PanelType _currentShopType;
    private ItemDefinitionSO _pendingItem;

    public override Type PanelActionType => typeof(ShopAction);

    private ShopAction CurrentShopAction => (ShopAction)CurrentAction;

    void Awake()
    {
        RebindButtons(buyButton, OpenBuyPanel);
        RebindButtons(SellButton, OpenSellPanel);
        RebindButtons(popupConfirmButton, ExecuteTransaction);
        confirmPopup.gameObject.SetActive(false);
    }

    public override void SetupPanel(ActionBase actionBase)
    {
        base.SetupPanel(actionBase);
        SetDefaultSelection();
        UpdateCurrencyDisplay();
    }

    private void OpenBuyPanel()
    {
        OpenItemPanel(PanelType.Buy);
    }

    private void OpenSellPanel()
    {
        OpenItemPanel(PanelType.Sell);
    }

    private void OpenItemPanel(PanelType paneltype)
    {
        _currentShopType = paneltype;
        leftPart.interactable = false;
        itemPanel.gameObject.SetActive(true);
        itemPanel.SetupPanel(paneltype, CurrentAction, OpenConfirmPopup);
    }

    private void OpenConfirmPopup(ItemDefinitionSO itemDefinition)
    {
        _pendingItem = itemDefinition;
        confirmPopup.gameObject.SetActive(true);
        itemPanelCanvasGroup.interactable = false;

        // TODO:弹出窗口逻辑
        if (_currentShopType == PanelType.Buy)
            SetupBuyPopup(itemDefinition);
        else
            SetupSellPopup(itemDefinition);
    }

    private void SetupBuyPopup(ItemDefinitionSO itemDefinition)
    {
        bool canAfford = InventoryManager.Instance.Currency >= itemDefinition.BuyPrice;

        popupTitle.text = "确认购买以下物品吗?";
        popupText.text = $"{itemDefinition.ItemName}\n 价格:{itemDefinition.BuyPrice}";

        popupConfirmButton.interactable = canAfford;
        (canAfford ? popupConfirmButton : popupCancelButton).Select();
    }

    private void SetupSellPopup(ItemDefinitionSO itemDefinition)
    {
        popupTitle.text = "确认出售以下物品吗?";
        popupText.text = $"{itemDefinition.ItemName}\n 获得:{itemDefinition.SellPrice}";
        popupConfirmButton.interactable = true;
        popupConfirmButton.Select();

        //todo:增加金钱逻辑
    }

    public override bool HandleCancelInput()
    {
        if (confirmPopup.gameObject.activeSelf)
        {
            confirmPopup.gameObject.SetActive(false);
            itemPanelCanvasGroup.interactable = true;
            if (itemPanel.gameObject.activeInHierarchy)
                itemPanel.SetDefaultSelection();
            return true;
        }

        if (!itemPanel.gameObject.activeSelf)
        {
            return false;
        }

        itemPanel.gameObject.SetActive(false);
        leftPart.interactable = true;
        _pendingItem = null;
        FirstButton = _currentShopType == PanelType.Buy ? buyButton : SellButton;
        // Debug.Log(FirstButton.name);
        // LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);//强制刷新UI
        SetDefaultSelection();
        return true;
    }

    private void UpdateCurrencyDisplay()
    {
        if (currencyAmountText == null)
            return;

        var inventory = InventoryManager.Instance;
        int currentMoney = inventory.Currency;
        currencyAmountText.text = $"持有金额:{currentMoney.ToString()}";
    }

    private void ExecuteTransaction()
    {
        //Action触发真实交易
        CurrentShopAction.TryExecuteTransaction(_currentShopType, _pendingItem);
        confirmPopup.gameObject.SetActive(false);
        itemPanelCanvasGroup.interactable = true;

        UpdateCurrencyDisplay();
        //itemPanel刷新持有数
        if (_currentShopType is PanelType.Buy)
        {
            itemPanel.RefreshItemQuantity(_pendingItem);
            itemPanel.SetDefaultSelection();
            return;
        }

        var remaining =
            EquipmentService.GetAvailableItemCount(InventoryManager.Instance, PartyManager.Instance, _pendingItem);

        if (remaining > 0)
        {
            itemPanel.RefreshItemQuantity(_pendingItem);
            itemPanel.SetDefaultSelection();
            return;
        }

        itemPanel.RemoveItemButton(_pendingItem);
    }
}