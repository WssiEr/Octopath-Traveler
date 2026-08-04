/*
 * 文件名：ConsumableItemSO.cs
 * 业务说明：保存游戏配置资产和静态定义数据。
 */

[CreateAssetMenu(menuName = "Inventory/Consumable Item")]
public class ConsumableItemSO : ItemDefinitionSO
{
    [Header("Consumable Effect")]
    [Min(0)] public int restoreAmount;
}
