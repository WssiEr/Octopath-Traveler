/*
 * 文件名：InventoryManager.cs
 * 业务说明：管理 InventoryManager 对应模块的核心业务流程。
 */

using UnityEngine;


public class InventoryManager : Singleton<InventoryManager>
{
    [Header("Icon Set")]
    public ItemIconSetSO IconSet;

    [Header("Inventory")]
    public List<InventoryItem> CurrentInventory = new();

    public int Currency;
    private int _initialCurrency;


    #region 对外接口
    /// <summary>
    /// 向当前背包添加指定物品；如果背包中已有同类物品，则叠加数量。
    /// </summary>
    /// <param name="itemDefinition">物品数据</param>
    /// <param name="quantity">物品数量</param>
    public void AddItem(ItemDefinitionSO itemDefinition, int quantity)
    {
        foreach (var item in CurrentInventory)
        {
            if (item.ItemDefinition != itemDefinition)
                continue;
            item.Quantity += quantity;
            return;
        }
        CurrentInventory.Add(new InventoryItem(itemDefinition, quantity));
    }

    /// <summary>
    /// 从当前背包移除指定数量的物品。
    /// </summary>
    /// <param name="itemDefinition">物品数据</param>
    /// <param name="quantity">物品数量</param>
    public void RemoveItem(ItemDefinitionSO itemDefinition, int quantity)
    {
        for (int i = 0; i < CurrentInventory.Count; i++)
        {
            var item = CurrentInventory[i];
            if (item.ItemDefinition != itemDefinition)
                continue;
            item.Quantity -= quantity;
            if (item.Quantity <= 0)
                CurrentInventory.RemoveAt(i);
            return;
        }
    }

    /// <summary>
    /// 查询当前背包中指定物品的持有数量。
    /// </summary>
    /// <param name="itemDefinition">物品数据</param>
    /// <returns>数值结果</returns>
    public int GetItemQuantity(ItemDefinitionSO itemDefinition)
    {
        if (itemDefinition is null)
            return 0;
        foreach (var item in CurrentInventory)
        {
            if (item.ItemDefinition != itemDefinition)
                continue;
            return item.Quantity;
        }
        return 0;
    }

    public bool TrySpendCurrency(int amount)
    {
        if (Currency < amount)
            return false;
        Currency -= amount;
        return true;
    }

    public void AddCurrency(int sellPrice)
    {
        Currency += sellPrice;
    }
    #endregion

}

[System.Serializable]
public class InventoryItem
{
    public ItemDefinitionSO ItemDefinition;
    public int Quantity;

    /// <summary>
    /// 创建背包物品条目。
    /// </summary>
    /// <param name="itemDefinition">物品数据</param>
    /// <param name="quantity">物品数量</param>
    public InventoryItem(ItemDefinitionSO itemDefinition, int quantity)
    {
        ItemDefinition = itemDefinition;
        Quantity = quantity;
    }

    public bool IsEquipment => ItemDefinition != null && ItemDefinition.itemType == ItemType.Equipment;
    public bool IsConsumable => ItemDefinition != null && ItemDefinition.itemType == ItemType.Consumable;
}
