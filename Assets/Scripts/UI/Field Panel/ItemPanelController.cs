using UnityEngine;

public class ItemPanelController : PanelController
{
    [Header("Item Panel")] [SerializeField]
    private ItemButton itemButtonPrefab;

    [SerializeField] private Transform itemButtonParent;

    private readonly List<ItemButton> _itemButtons = new();

    private PanelType _currentPanelType;
    private Action<ItemDefinitionSO> _onItemClick;

    public void SetupPanel(PanelType panelType, ActionBase actionBase = null,
        Action<ItemDefinitionSO> onItemOnClick = null)
    {
        if (actionBase != null)
            base.SetupPanel(actionBase);
        _currentPanelType = panelType;
        _onItemClick = onItemOnClick;

        ClearItemListView();

        var inventoryManager = InventoryManager.Instance;
        switch (panelType)
        {
            case PanelType.Buy:
                BulidBuyList(inventoryManager);
                break;
            case PanelType.Sell:
                BulidSellList(inventoryManager);
                break;
            case PanelType.Item:
                BulidItemList(inventoryManager);
                break;
        }

        if (_itemButtons.Count == 0)
        {
            FirstButton = null;
            return;
        }

        FirstButton = _itemButtons[0].CurrentButton;
        SetDefaultSelection();
    }


    private void ClearItemListView()
    {
        foreach (var itemButton in _itemButtons)
        {
            Destroy(itemButton.gameObject);
        }

        _itemButtons.Clear();
        FirstButton = null;
    }

    private void BulidBuyList(InventoryManager inventory)
    {
        ShopAction shopAction = (ShopAction)CurrentAction;
        foreach (var item in shopAction.itemsBag)
        {
            int ownedQuantity = inventory.GetItemQuantity(item);
            AddItemButton(new InventoryItem(item, ownedQuantity));
        }
    }

    private void BulidSellList(InventoryManager inventoryManager)
    {
        foreach (var item in inventoryManager.CurrentInventory)
        {
            int availableForSell =
                EquipmentService.GetAvailableItemCount(inventoryManager, PartyManager.Instance, item.ItemDefinition);
            if (availableForSell > 0)
            {
                AddItemButton(new InventoryItem(item.ItemDefinition, availableForSell));
                continue;
            }

            if (availableForSell == 0 && item.ItemDefinition != null &&
                item.ItemDefinition.itemType == ItemType.Equipment && item.Quantity == 1)
            {
                AddItemButton(new InventoryItem(item.ItemDefinition, item.Quantity), false, true);
            }

            AddItemButton(new InventoryItem(item.ItemDefinition, item.Quantity));
        }
    }

    private void BulidItemList(InventoryManager inventoryManager)
    {
        foreach (var item in inventoryManager.CurrentInventory)
        {
            AddItemButton(item);
        }
    }

    private void AddItemButton(InventoryItem inventoryItem, bool interactable = true, bool equippedNameFormat = false)
    {
        ItemButton itemButton = Instantiate(itemButtonPrefab, itemButtonParent);
        if (itemButton is ShopItemButton shopItemButton)
            shopItemButton.SetupButton(inventoryItem, _currentPanelType, _onItemClick);
        else
            itemButton.SetupButton(inventoryItem, _onItemClick);
        if (equippedNameFormat)
            itemButton.SetEquipedNameFormat();
        itemButton.CurrentButton.interactable = interactable;
        _itemButtons.Add(itemButton);
    }

    public void RefreshItemQuantity(ItemDefinitionSO itemDefinition)
    {
        var itemButton = _itemButtons.Find(itemButton => itemButton.CurrentItemDefinition == itemDefinition);
        if (itemButton is null) return;
        int newQuantity = InventoryManager.Instance.GetItemQuantity(itemDefinition);
        itemButton.UpdateQuantity(newQuantity);
    }

    public void RemoveItemButton(ItemDefinitionSO pendingItem)
    {
        //找到当前物品
        int targetIndex = _itemButtons.FindIndex(itemButton => itemButton.CurrentItemDefinition == pendingItem);
        ItemButton targetButton = _itemButtons[targetIndex];
        //卖出后需要先删除 删除前需跳转到下一个物品
        _itemButtons.RemoveAt(targetIndex);
        Destroy(targetButton.gameObject);

        FirstButton = _itemButtons.Count > 0 ? _itemButtons[0].CurrentButton : null;
        if (_itemButtons.Count > 0)
        {
            int newIndex = Mathf.Min(targetIndex, _itemButtons.Count - 1);
            FirstButton = _itemButtons[newIndex].CurrentButton;
            SetDefaultSelection();
        }
    }
}