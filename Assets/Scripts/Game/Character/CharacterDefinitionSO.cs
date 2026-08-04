/*
 * 文件名：CharacterDefinitionSO.cs
 * 功能描述：
 *   - 定义角色通用静态数据的 ScriptableObject 基类
 *   - 保存所有角色共有的身份信息，如ID、名称、头像等
 *
 * 备注：
 *   - 该类为抽象基类，不直接创建资产
 *   - 具体角色类型可继承该类并扩展各自专属数据
 */

using UnityEngine;

public abstract class CharacterDefinitionSO : ScriptableObject
{
    [Header("Identity")] public string ID;

    public string Name;

    public Sprite Portrait;

    [Header("Stats")] public int baseLevel = 1;
    public StatBlock BaseStats;

    [Header("Animator ")] public AnimatorOverrideController fieldAnimator;
    public AnimatorOverrideController battleAnimator;
}

[Serializable]
public struct StatBlock
{
    public int MaxHP; // MaxHP 字段
    public int MaxMP; // MaxMP 字段
    public int PAtk; // PAtk 字段
    public int PDef; // PDef 字段
    public int MAtk; // MAtk 字段
    public int MDef; // MDef 字段
    public int Speed; // Speed 字段
    public int Accuracy; // Accuracy 字段
    public int Evasion; // Evasion 字段


    public static StatBlock Zero = new();

    /// <summary>
    /// 合并两个属性块的数值。
    /// </summary>
    /// <param name="a">左侧属性块</param>
    /// <param name="b">右侧属性块</param>
    /// <returns>合并后的属性块</returns>
    public static StatBlock operator +(StatBlock a, StatBlock b)
    {
        return new()
        {
            MaxHP = a.MaxHP + b.MaxHP,
            MaxMP = a.MaxMP + b.MaxMP,
            PAtk = a.PAtk + b.PAtk,
            PDef = a.PDef + b.PDef,
            MAtk = a.MAtk + b.MAtk,
            MDef = a.MDef + b.MDef,
            Speed = a.Speed + b.Speed,
            Accuracy = a.Accuracy + b.Accuracy,
            Evasion = a.Evasion + b.Evasion
        };
    }

    public static StatBlock operator *(StatBlock a, float multiplier)
    {
        return new StatBlock
        {
            MaxHP = Mathf.RoundToInt(a.MaxHP * multiplier),
            MaxMP = Mathf.RoundToInt(a.MaxMP * multiplier),
            PAtk = Mathf.RoundToInt(a.PAtk * multiplier),
            PDef = Mathf.RoundToInt(a.PDef * multiplier),
            MAtk = Mathf.RoundToInt(a.MAtk * multiplier),
            MDef = Mathf.RoundToInt(a.MDef * multiplier),
            Speed = Mathf.RoundToInt(a.Speed * multiplier),
            Accuracy = Mathf.RoundToInt(a.Accuracy * multiplier),
            Evasion = Mathf.RoundToInt(a.Evasion * multiplier)
        };
    }
}