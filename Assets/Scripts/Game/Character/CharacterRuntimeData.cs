/*
 * 文件名：CharacterRuntimeData.cs
 * 业务说明：说明 CharacterRuntimeData 脚本的业务职责，便于快速查看代码用途。
 */

using static CharacterDefinitionSO;

[Serializable]
public class CharacterRuntimeData
{
    public CharacterDefinitionSO Definition;

    public int Level;
    public int CurrentHP;
    public int CurrentMP;
    public int CurrentBP;
    public int CurrentEXP;

    public bool hasAppliedInitialEquipment;
    public string DisplayName => Definition.Name;
    public StatBlock EquipmentStats;

    [Serializable]
    public class EquippedItemEntry
    {
        public EquipSlot slot; //装备槽
        public EquipmentItemSO item;
    }

    public List<EquippedItemEntry> EquippedItems = new();

    /// <summary>
    /// 创建角色运行时数据。
    /// </summary>
    /// <param name="definition">角色定义</param>
    public CharacterRuntimeData(CharacterDefinitionSO definition)
    {
        Definition = definition;
        EquipmentStats = StatBlock.Zero;
        Level = definition.baseLevel;
        var stats = GetTotalStats();
        CurrentHP = stats.MaxHP;
        CurrentMP = stats.MaxMP;
        CurrentBP = 0;
        ApplyInitialEquipment();
    }

    /// <summary>
    /// 获取角色基础属性。
    /// </summary>
    /// <returns>属性数据</returns>
    public StatBlock GetBaseStats()
    {
        if (Definition is AllyDefinitionSO allyDefinition)
            return allyDefinition.GetStatForLevel(Level);
        if (Definition is EnemyDefinitionSO enemyDefinition)
            return enemyDefinition.BaseStats;

        return Definition != null ? Definition.BaseStats : StatBlock.Zero;
    }

    /// <summary>
    /// 计算角色基础属性和装备属性总和。
    /// </summary>
    /// <returns>角色总属性</returns>
    public StatBlock GetTotalStats() => GetBaseStats() + EquipmentStats;

    #region 数据变化接口

    /// <summary>
    /// 恢复角色全部生命值和魔法值。
    /// </summary>
    public void HealFull()
    {
        CurrentHP = GetTotalStats().MaxHP;
        CurrentMP = GetTotalStats().MaxMP;
    }

    /// <summary>
    /// 修改角色当前生命值。
    /// </summary>
    /// <param name="amount">变化数值</param>
    public void ModifyHP(int amount)
    {
        CurrentHP += amount;
        CurrentHP = Mathf.Clamp(CurrentHP, 0, GetTotalStats().MaxHP);
    }

    /// <summary>
    /// 修改角色当前魔法值。
    /// </summary>
    /// <param name="amount">变化数值</param>
    public void ModifyMP(int amount)
    {
        CurrentMP += amount;
        CurrentMP = Mathf.Clamp(CurrentMP, 0, GetTotalStats().MaxMP);
    }

    /// <summary>
    /// 重置战斗开始时的 BP。
    /// </summary>
    public void ResetBattleBP()
    {
        CurrentBP = 0;
    }

    #endregion


    #region 装备系统

    public void ApplyInitialEquipment()
    {
        if (hasAppliedInitialEquipment)
            return;
        AllyDefinitionSO allyDef = Definition as AllyDefinitionSO;
        if (allyDef == null || allyDef.InitialEquipment.Count == 0 || allyDef.InitialEquipment == null)
        {
            hasAppliedInitialEquipment = true;
            return;
        }

        if (InventoryManager.Instance == null)
            return;

        for (int i = 0; i < allyDef.InitialEquipment.Count; i++)
        {
            var entry = allyDef.InitialEquipment[i];
            var item = entry.item;
            if (item == null) continue;

            SetEquippedItem(entry.slot, item);
            InventoryManager.Instance.AddItem(item, 1);
        }

        hasAppliedInitialEquipment = true;
    }

    //TODO:SetEquippedItem ->装备、脱下、查询、查询数量、刷新数据
    public void SetEquippedItem(EquipSlot slot, EquipmentItemSO item)
    {
        var entry = EquippedItems.Find(e => e.slot == slot);
        if (entry != null)
        {
            if (item == null)
                EquippedItems.Remove(entry);
            else
                entry.item = item;
        }
        else
        {
            EquippedItems.Add(new EquippedItemEntry() { slot = slot, item = item });
        }

        RebuildEquipmentStats();
    }

    public EquipmentItemSO GetEquippedItem(EquipSlot slot)
    {
        var entry = EquippedItems.Find(entry => entry != null && entry.slot == slot);
        return entry?.item;
    }

    public int GetEquippedItemCount(ItemDefinitionSO targetItem)
    {
        if (targetItem == null) return 0;
        int count = 0;
        foreach (var entry in EquippedItems)
        {
            if (entry != null && entry.item == targetItem)
                count++;
        }

        return count;
    }

    public void RebuildEquipmentStats()
    {
        var merged = StatBlock.Zero;
        for (int i = EquippedItems.Count - 1; i >= 0; i--)
        {
            var entry = EquippedItems[i];
            if (entry.item == null || entry == null)
            {
                EquippedItems.RemoveAt(i);
                continue;
            }

            merged += entry.item.statBonus;
        }

        EquipmentStats = merged;

        var total = GetTotalStats();
        CurrentHP = Math.Min(CurrentHP, total.MaxHP);
        CurrentMP = Math.Min(CurrentMP, total.MaxMP);
    }

    #endregion

    #region 战力评估

    public static int EvaluatePowerFromStats(StatBlock stats)
    {
        float score = stats.MaxHP * 0.2f + stats.MaxMP * 0.1f + stats.PAtk * 0.1f + stats.PDef * 0.1f +
                      stats.MAtk * 0.1f + stats.MDef * 0.1f + stats.Speed * 0.1f;
        return Mathf.RoundToInt(score);
    }

    #endregion
}