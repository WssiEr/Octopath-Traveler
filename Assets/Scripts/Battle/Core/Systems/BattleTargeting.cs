using UnityEngine;

public static class BattleTargeting
{
    #region 目标集合创建

    public static List<BattleEntity> CollectTargets(BattleEntity actor, TargetType targetType,
        List<BattleEntity> allEntities)
    {
        List<BattleEntity> result = new();
        if (targetType == TargetType.Self)
        {
            result.Add(actor);
            return result;
        }

        bool targetAllies = targetType == TargetType.SingleAlly || targetType == TargetType.AllAllies;
        bool targetPlayerSide = targetAllies ? actor.IsPlayer : !actor.IsPlayer;

        for (int i = 0; i < allEntities.Count; i++)
        {
            BattleEntity entity = allEntities[i];
            if (entity.IsAlive && entity.IsPlayer == targetPlayerSide)
            {
                result.Add(entity);
            }
        }

        return result;
    }

    #endregion

    public static BattleTargetRequest BuildSingleTargetRequest(BattleEntity actor, BattleEntity selectedTarget)
    {
        if (selectedTarget == actor)
            return BattleTargetRequest.Self(actor.ID);

        return selectedTarget.IsPlayer == actor.IsPlayer
            ? BattleTargetRequest.SingleAlly(selectedTarget.ID)
            : BattleTargetRequest.SingleEnemy(selectedTarget.ID);
    }
}