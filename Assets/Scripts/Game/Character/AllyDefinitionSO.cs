/*
 * 文件名：AllyDefinitionSO.cs
 * 功能描述：
 *   - 定义我方角色的静态数据资产
 *   - 在通用角色定义基础上追加职业信息
 *
 * 备注：
 *   - 通过 CreateAssetMenu 支持在 Unity 编辑器中创建我方角色配置
 *   - 职业信息会用于路径行动、交互条件等逻辑判断
 */

[CreateAssetMenu(menuName = "Character/Ally")]
public class AllyDefinitionSO : CharacterDefinitionSO
{
    [Header("Ally Specific")] public PlayerJob Job;

    [Header("Growth Setting")] public GlobalGrowthConfigSO globalGrowthConfigSO;

    public GrowthProfile growthProfile;

    [Header("Equipment Capability")] public List<WeaponType> EquipableWeaponType = new();

    public List<InitialEquipmentEntry> InitialEquipment = new();

    [Serializable]
    public struct InitialEquipmentEntry
    {
        public EquipSlot slot; //装备槽
        public EquipmentItemSO item;
    }

    public bool CanEquipWeaponType(WeaponType weaponType)
    {
        if (weaponType == WeaponType.None) return false;
        return EquipableWeaponType.Contains(weaponType);
    }

    /// <summary>
    /// 根据等级计算我方角色属性。
    /// </summary>
    /// <param name="level">等级</param>
    /// <returns>属性数据</returns>
    public StatBlock GetStatForLevel(int level)
    {
        float hpMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.HP).Evaluate(level);
        float mpMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.MP).Evaluate(level);
        float patkMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.PAtk).Evaluate(level);
        float pdefMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.PDef).Evaluate(level);
        float matkMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.MAtk).Evaluate(level);
        float mdefMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.MDef).Evaluate(level);
        float speedMult = globalGrowthConfigSO.GetCurveByRank(growthProfile.Speed).Evaluate(level);

        return new StatBlock
        {
            MaxHP = Mathf.RoundToInt(BaseStats.MaxHP * hpMult),
            MaxMP = Mathf.RoundToInt(BaseStats.MaxMP * mpMult),
            PAtk = Mathf.RoundToInt(BaseStats.PAtk * patkMult),
            PDef = Mathf.RoundToInt(BaseStats.PDef * pdefMult),
            MAtk = Mathf.RoundToInt(BaseStats.MAtk * matkMult),
            MDef = Mathf.RoundToInt(BaseStats.MDef * mdefMult),
            Speed = Mathf.RoundToInt(BaseStats.Speed * speedMult),
            Accuracy = BaseStats.Accuracy,
            Evasion = BaseStats.Evasion
        };
    }
}

[Serializable]
public struct GrowthProfile
{
    public GrowthRank HP; // HP 字段
    public GrowthRank MP; // MP 字段
    public GrowthRank PAtk; // PAtk 字段
    public GrowthRank PDef; // PDef 字段
    public GrowthRank MAtk; // MAtk 字段
    public GrowthRank MDef; // MDef 字段
    public GrowthRank Speed; // Speed 字段
}