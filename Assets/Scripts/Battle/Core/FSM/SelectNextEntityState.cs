using System.Collections;
using Battle.Core.FSM;
using UnityEngine;

public class SelectNextEntityState : BattleState
{
    public SelectNextEntityState(BattleController battleController) : base(battleController)
    {
    }

    public override IEnumerator Execute()
    {
        BattleEntity nextEntity = _battleController.AllEntities.Find(entity => entity.IsPlayer && entity.IsAlive);
        _battleController.CurrentEntity = nextEntity;
        //6.根据阵营选择下一实体
        // 玩家进入输入状态,敌人进入等待状态
        if (nextEntity.IsPlayer)
        {
            _battleController.SetState(new PlayInputState(_battleController));
        }

        yield break;
    }
}