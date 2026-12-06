using Battle.Runtime.Service;
using Game.SceneTransition;
using UnityEngine.AddressableAssets;

/// <summary>
/// 战斗服务单例类 - 负责创建和缓存战斗启动数据
/// </summary>
/// <remarks>
/// 职责：
/// 1. 收集玩家和敌人角色数据
/// 2. 打包成 BattleStartPayload 并缓存到 _pendingPayload
/// 3. 等待 BattleController 消费 Payload（消费后立即清空）
/// 
/// 与 BattleController 的关系：
/// - BattleService: Service 层，只负责准备数据
/// - BattleController: Controller 层，接收事件后消费数据并开始战斗
/// </remarks>
public class BattleService : Singleton<BattleService>
{
    private AssetReference _returnSceneAfterBattle;

    // 启动战斗缓存：在场景加载前准备好数据，防止竞态条件
    private BattleStartPayload _pendingPayload;

    /// <summary>
    /// 检查是否存在待处理的战斗数据包
    /// </summary>
    public bool HasPendingPayload => _pendingPayload != null;

    /// <summary>
    /// 消费战斗数据包（一次性）- 调用后会自动清空引用
    /// </summary>
    public BattleStartPayload ConsumeStartPayload()
    {
        var payload = _pendingPayload;
        _pendingPayload = null; // 消费后立即清空，防止重复使用
        return payload;
    }

    /// <summary>
    /// 从挑战动作触发战斗 - UI 入口点
    /// </summary>
    /// <param name="action">挑战配置，包含敌人阵容、战场布局等信息</param>
    public void StartBattleFromAction(ChanllengeAction action)
    {
        List<CharacterRuntimeData> allies = new List<CharacterRuntimeData>(PartyManager.Instance.PartyMembers);
        List<CharacterRuntimeData> enemies = new List<CharacterRuntimeData>();
        foreach (var definition in action.npcTeamMembers)
        {
            if (definition is not null)
            {
                enemies.Add(new CharacterRuntimeData(definition));
            }
        }

        StartBattle(allies, enemies, action.BattleSceneReference, action.enemyLayoutFormation);
    }

    /// <summary>
    /// 准备并保存战斗启动数据包
    /// </summary>
    private void StartBattle(List<CharacterRuntimeData> allies, List<CharacterRuntimeData> enemies,
        AssetReference battleScene, EnemyLayoutFormation enemyLayoutFormation)
    {
        SceneLoadManager sceneLoadManager = SceneLoadManager.Instance;
        _returnSceneAfterBattle = sceneLoadManager.activeScene;

        NormalizeBattleSessionState(PartyManager.Instance.PartyMembers);

        // 👈 核心修复点：必须创建并保存 Payload，否则 BattleController 检测不到！
        _pendingPayload = new(new List<CharacterRuntimeData>(allies), new List<CharacterRuntimeData>(enemies),
            enemyLayoutFormation);

        SceneLoadManager.Instance.RequestLoad(new SceneLoadRequest(battleScene, FadeStyle.WipeMask, GameMode.Battle));
    }

    public void NormalizeBattleSessionState(List<CharacterRuntimeData> characters)
    {
        foreach (var character in characters)
        {
            character.ResetBattleBP();
            if (character.CurrentHP < 0)
                character.CurrentHP = 1;
        }
    }
}