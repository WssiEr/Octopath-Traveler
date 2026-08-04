/*
 * 文件名：GlobalGrowthConfigSO.cs
 * 业务说明：保存游戏配置资产和静态定义数据。
 */

using UnityEngine;

[CreateAssetMenu(menuName = "Game/Global Growth Config", fileName = "GlobalGrowthConfigSO")]
public class GlobalGrowthConfigSO : ScriptableObject
{
    [Header("成长曲线(X:等级1-99,Y:Multiplier)")]
    public AnimationCurve RankS = AnimationCurve.Linear(1, 1, 99, 4f);
    public AnimationCurve RankA = AnimationCurve.Linear(1, 1, 99, 3.5f);
    public AnimationCurve RankB = AnimationCurve.Linear(1, 1, 99, 3f);
    public AnimationCurve RankC = AnimationCurve.Linear(1, 1, 99, 2.5f);
    public AnimationCurve RankD = AnimationCurve.Linear(1, 1, 99, 2f);

    /// <summary>
    /// 根据成长等级获取成长曲线。
    /// </summary>
    /// <param name="rank">成长等级</param>
    /// <returns>成长曲线</returns>
    public AnimationCurve GetCurveByRank(GrowthRank rank)
    {
        return rank switch
        {
            GrowthRank.S => RankS,
            GrowthRank.A => RankA,
            GrowthRank.B => RankB,
            GrowthRank.C => RankC,
            GrowthRank.D => RankD,
            _ => RankB
        };
    }
}

