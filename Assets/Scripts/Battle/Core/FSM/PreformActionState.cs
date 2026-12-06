using System.Collections;
using UnityEngine;

/// <summary>
/// 真正执行指令并完成动作的状态
/// </summary>
public class PreformActionState : BattleState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PreformActionState(BattleController battleController) : base(battleController)
    {
    }

    public override IEnumerator Execute()
    {
        //TODO: 执行指令并完成动作
        _battleController.StopBattle();
        yield break;
    }
}