using UnityEngine;

public class BattleFieldLayout : MonoBehaviour
{
    [Header("Scene Refences")] public Transform playerTrans;

    public Transform initTrans;

    [Header("Ally Slot Segment")] [SerializeField]
    private Transform allyTopTrans;

    [SerializeField] private Transform allyBottomTrans;

    [Header("Enemy Slot Segment")] [SerializeField]
    private Transform enemyTopTrans;

    [SerializeField] private Transform enemyBottomTrans;

    [Header("Boss Slot Segment")] [SerializeField]
    private Transform bossTrans;

    [SerializeField] private Transform minionTopTrans;

    [SerializeField] private Transform minionBottomTrans;

    public Vector3 GetAllySlotPos(int index, int count)
    {
        return LerpByMidpointRule(allyTopTrans.position, allyBottomTrans.position, index, count);
    }

    public Vector3 GetEnemySlotPos(int index, int count, EnemyLayoutFormation formation)
    {
        switch (formation)
        {
            case EnemyLayoutFormation.line:
                return LerpByMidpointRule(enemyTopTrans.position, enemyBottomTrans.position, index, count);
            case EnemyLayoutFormation.BossTriangle:
                return GetEnemyBossTrianglePos(index, count);
            default:
                return Vector3.zero;
        }
    }

    private Vector3 GetEnemyBossTrianglePos(int index, int count)
    {
        if (index == 0)
        {
            return bossTrans.position;
        }

        return LerpByMidpointRule(minionTopTrans.position, minionBottomTrans.position, index, count);
    }

    #region 线性排列算法

    public Vector3 LerpByMidpointRule(Vector3 start, Vector3 end, int index, int count)
    {
        float t = (index + 0.5f) / count;
        return Vector3.Lerp(start, end, t);
    }

    #endregion
}