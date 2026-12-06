using System.Collections;
using Battle.Runtime.Service;
using SFrameWork.Event;
using UnityEngine;

/// <summary>
/// 战斗初始化状态 - 战斗开始时的第一个状态
/// </summary>
/// <remarks>
/// 职责说明：
/// 1. 消费 BattleStartPayload 中的战斗数据（玩家阵容、敌人配置等）
/// 2. 在 Execute() 中执行初始化逻辑（如生成角色、布置场地、播放开场动画）
/// 3. 完成后可以切换到下一个实际战斗状态（如 PlayerTurnState）
/// 
/// 典型后续状态流转：
/// BattleSetupState -> PlayerTurnState (进入玩家回合)
/// 或根据场景需要直接跳转到 EnemyTurnState 或 VictoryState
/// </remarks>
public class BattleSetupState : BattleState
{
    /// <summary>
    /// 战斗启动数据包 - 包含战斗所需的所有初始信息
    /// </summary>
    private readonly BattleStartPayload _startPayload;

    /// <summary>
    /// 构造函数 - 注入 BattleController 和 Payload 数据
    /// </summary>
    /// <param name="battleController">战斗控制器引用，用于访问和管理战场</param>
    /// <param name="startPayload">战斗启动数据包，包含战斗配置信息</param>
    public BattleSetupState(BattleController battleController, BattleStartPayload startPayload) : base(battleController)
    {
        _startPayload = startPayload;
    }

    /// <summary>
    /// 执行战斗初始化逻辑 - 每帧调用一次直到返回
    /// </summary>
    /// <returns>协程对象，可用于异步初始化操作</returns>
    public override IEnumerator Execute()
    {
        _battleController.BattleFieldManager.SpawnAll(_startPayload);

        //实例化对象
        var allyEntities = CreatEntities(_startPayload.Allies,
            _battleController.BattleFieldManager.SpawnedAllyUnits, true);

        _battleController.AllEntities.AddRange(allyEntities);

        _battleController.AllEntities.AddRange(CreatEntities(_startPayload.Enemies,
            _battleController.BattleFieldManager.SpawnedEnemyUnits, false));
        
        //敌军默认不动，友军从屏幕外进入
        float runtime = 2f;
        if (runtime > 0f)
        {
            yield return new WaitForSeconds(runtime);

            foreach (var entity in allyEntities)
            {
                Vector3 homePos = _battleController.BattleFieldManager.GetHomePos(entity.Unit);
                _battleController.StartCoroutine(entity.Unit.MoveToPosition(homePos, runtime));
            }

            yield return new WaitForSeconds(runtime);
        }

        //正式进入战斗，通知 UI 事件
        EventBus.Publish(new BattleStartEvent());
        
        // 切换到下一个状态：选择下一个行动实体
        _battleController.SetState(new SelectNextEntityState(_battleController));
        yield break;
    }

    private List<BattleEntity> CreatEntities(List<CharacterRuntimeData> runtimeList, IReadOnlyList<BattleUnit> units,
        bool isPlayer)
    {
        var entities = new List<BattleEntity>(runtimeList.Count);
        string side = isPlayer ? "P" : "E";
        for (var i = 0; i < runtimeList.Count; i++)
        {
            var runtimeData = runtimeList[i];
            BattleUnit unit = units[i];
            var entity = new BattleEntity(runtimeData, unit, $"{side}_{i:D2}_{runtimeData.Definition.ID}", isPlayer);

            unit.Bind(entity);
            entities.Add(entity);
        }

        return entities;
    }
}