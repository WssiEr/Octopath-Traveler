/*
 * 文件名：StealItemButton.cs
 * 业务说明：控制 UI 按钮显示、选择和点击交互。
 */

using TMPro;
using UnityEngine;

public class StealItemButton : ItemButton
{
    [Header("Steal Button ")]
    [SerializeField] private TMP_Text rateText;

    /// <summary>
    /// 设置按钮显示数据和点击回调。
    /// </summary>
    /// <param name="inventoryItem">背包物品</param>
    /// <param name="onItemClick">点击回调</param>
    public override void SetupButton(InventoryItem inventoryItem, Action<ItemDefinitionSO> onItemClick)
    {
        base.SetupButton(inventoryItem, onItemClick);
        rateText.text = $"{CurrentItemDefinition.RarityWeight}%";
    }
}
