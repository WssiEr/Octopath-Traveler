/*
 * 文件名：ItemIconSetSO.cs
 * 业务说明：保存游戏配置资产和静态定义数据。
 */

using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item Icon Set")]
public class ItemIconSetSO : ScriptableObject
{
    public ItemIconEntry[] itemIconEntries;

    /// <summary>
    /// 根据图标键获取物品图标。
    /// </summary>
    /// <param name="itemIconKey">图标键</param>
    /// <returns>图标资源</returns>
    public Sprite GetIcon(ItemIconKey itemIconKey)
    {
        foreach (var entry in itemIconEntries)
        {
            if (entry.itemIconKey == itemIconKey)
                return entry.icon;
        }
        return null;
    }
}

[Serializable]
public class ItemIconEntry
{
    public ItemIconKey itemIconKey;
    public Sprite icon;
}
