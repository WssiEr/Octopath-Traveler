/*
 * 文件名：ItemDefinitionSO.cs
 * 业务说明：保存游戏配置资产和静态定义数据。
 */

using UnityEngine;

public class ItemDefinitionSO : ScriptableObject
{
    public string ItemName;
    [TextArea]
    public string ItemDescription;
    public ItemType itemType;
    public ItemIconKey itemIconKey;

    public int BuyPrice;
    public int SellPrice => (int)(BuyPrice * 0.75f);

    public int MaxStack = 99;

    [Header("稀有度")]
    public int RarityWeight = 100;//

}
