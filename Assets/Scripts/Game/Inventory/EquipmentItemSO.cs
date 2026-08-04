/*
 * 文件名：EquimentItemSO.cs
 * 业务说明：保存游戏配置资产和静态定义数据。
 */

using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Equiment Item")]
public class EquipmentItemSO : ItemDefinitionSO
{
    [Header("Equiment config")]
    public EquipmentCategory category = EquipmentCategory.Weapon;

    public WeaponType weaponType = WeaponType.Sword;

    [Header("Stats Bonus")]
    public StatBlock statBonus = StatBlock.Zero;

    void OnValidate()
    {
        if (category != EquipmentCategory.Weapon)
        {
            weaponType = WeaponType.None;
        }
    }
}
