using System.Collections;
using Battle.Core.Models;
using SFrameWork.Event;
using UnityEngine;

/// <summary>
/// 战斗控制器 - 战斗系统的中央大脑，负责协调和管理整个战斗流程
/// </summary>
/// <remarks>
/// 核心职责：
/// 1. FSM 状态机管理器：维护当前状态并控制状态流转
/// 2. 事件监听：订阅 GameModeChangeEvent，响应游戏模式切换
/// 3. 数据协调：管理所有战斗实体 (BattleEntity) 的集合和当前选中单位
/// 4. 协程调度：通过 BattleLoopRoutine 驱动状态机的执行循环
/// 
/// 架构设计思想：
/// - 采用 MVC 模式的 Controller 层，不直接处理业务逻辑，只做协调工作
/// - 通过 IEventReceiver 接口实现松耦合的事件驱动架构
/// - 状态机的每个状态 (State) 都是独立的类，符合开闭原则
/// - BattleLoopRoutine 是状态机的核心引擎，持续调用各状态的 Execute() 方法
/// </remarks>
/// <summary>
/// 战斗控制器 - 战斗系统的中央大脑，负责协调和管理整个战斗流程
/// </summary>
/// <remarks>
/// 核心职责：
/// 1. FSM 状态机管理器：维护当前状态并控制状态流转
/// 2. 事件监听：订阅 GameModeChangeEvent，响应游戏模式切换
/// 3. 数据协调：管理所有战斗实体 (BattleEntity) 的集合和当前选中单位
/// 4. 协程调度：通过 BattleLoopRoutine 驱动状态机的执行循环
/// 
/// 架构设计思想：
/// - 采用 MVC 模式的 Controller 层，不直接处理业务逻辑，只做协调工作
/// - 通过 IEventReceiver 接口实现松耦合的事件驱动架构
/// - 状态机的每个状态 (State) 都是独立的类，符合开闭原则
/// - BattleLoopRoutine 是状态机的核心引擎，持续调用各状态的 Execute() 方法
/// </remarks>
/// <summary>
/// 战斗控制器 - 战斗系统的中央大脑，负责协调和管理整个战斗流程
/// </summary>
/// <remarks>
/// 核心职责：
/// 1. FSM 状态机管理器：维护当前状态并控制状态流转
/// 2. 事件监听：订阅 GameModeChangeEvent，响应游戏模式切换
/// 3. 数据协调：管理所有战斗实体 (BattleEntity) 的集合和当前选中单位
/// 4. 协程调度：通过 BattleLoopRoutine 驱动状态机的执行循环
/// 
/// 架构设计思想：
/// - 采用 MVC 模式的 Controller 层，不直接处理业务逻辑，只做协调工作
/// - 通过 IEventReceiver 接口实现松耦合的事件驱动架构
/// - 状态机的每个状态 (State) 都是独立的类，符合开闭原则
/// - BattleLoopRoutine 是状态机的核心引擎，持续调用各状态的 Execute() 方法
/// </remarks>
public class BattleController : MonoBehaviour, IEventReceiver<GameModeChangeEvent>
{
    [Header("场地管理")] [SerializeField] private BattleFieldManager battleFieldManager;

    public BattleFieldManager BattleFieldManager => battleFieldManager;

    /// <summary>
    /// 所有战斗实体的集合（玩家 + 敌人）- 便于全局遍历和管理
    /// </summary>
    private readonly List<BattleEntity> _allEntities = new();

    /// <summary>
    /// 只读访问实体列表 - 其他类可以查询但不能修改
    /// </summary>
    public List<BattleEntity> AllEntities => _allEntities;

    /// <summary>
    /// 当前被选中的战斗实体 - 在回合制战斗中通常一次只能操作一个单位
    /// </summary>
    public BattleEntity CurrentEntity { get; set; }

    public BattleCommandRequest CurrentCommand { get; set; }

    /// <summary>
    /// 当前激活的战斗状态 - FSM 的核心变量，代表当前正在执行的状态
    /// </summary>
    private BattleState _currentState;

    /// <summary>
    /// 战斗运行标志 - 标记是否正在进行战斗
    /// </summary>
    private bool _battleRunning;

    /// <summary>
    /// 只读访问战斗运行状态 - 用于 UI 判断（如显示/隐藏血条）
    /// </summary>
    public bool IsBattleRunning => _battleRunning;

    /// <summary>
    /// 状态机主循环协程引用 - 停止协程时需要知道要停哪个
    /// </summary>
    private Coroutine _battleLoopRoutine;


    /// <summary>
    /// 设置新状态的方法 - 简单封装状态切换逻辑
    /// </summary>
    /// <param name="nextState">下一个要激活的状态对象</param>
    /// <summary>
    /// 设置新状态的方法 - 简单封装状态切换逻辑
    /// </summary>
    /// <param name="nextState">下一个要激活的状态对象</param>
    public void SetState(BattleState nextState) => _currentState = nextState;

    /// <summary>
    /// 启用组件时订阅事件 - 响应 GameModeChangeEvent
    /// </summary>
    private void OnEnable()
    {
        EventBus.Subscribe(this);
    }

    /// <summary>
    /// 禁用组件时取消订阅 - 防止内存泄漏
    /// </summary>
    private void OnDisable()
    {
        EventBus.Unsubscribe(this);
    }


    /// <summary>
    /// 事件回调 - 当游戏模式从 Town/Other 切换到 Battle 时触发
    /// </summary>
    /// <param name="evt">事件对象，包含新模式信息</param>
    public void OnEvent(GameModeChangeEvent evt)
    {
        // 检测到进入战斗模式，启动战斗流程
        if (evt.newMode == GameMode.Battle)
        {
            StartBattleIfReady();
            return;
        }

        // 检测到离开战斗模式，停止当前战斗
        if (IsBattleRunning)
        {
            StopBattle();
        }
    }

    /// <summary>
    /// 停止战斗 - 清理所有战斗相关资源
    /// </summary>
    public void StopBattle()
    {
        _battleRunning = false; // 设置停止标志
        _currentState = null; // 释放当前状态引用

        if (_battleLoopRoutine != null)
        {
            StopCoroutine(_battleLoopRoutine); // 停止状态机主循环协程
            _battleLoopRoutine = null;
        }
    }

    #region 目标高亮桥接

    public void SetSelectedTarget(BattleEntity target)
    {
        foreach (var entity in _allEntities)
        {
            entity.Unit.SetTargetSelection(entity == target);
        }
    }

    public void SetSelectedTargets(List<BattleEntity> targets)
    {
        foreach (var entity in _allEntities)
        {
            entity.Unit.SetTargetSelection(targets.Contains(entity));
        }
    }

    public void ClearTargetSelection()
    {
        foreach (var entity in _allEntities)
        {
            entity.Unit.SetTargetSelection(false);
        }
    }

    #endregion

    /// <summary>
    /// 检查并开始战斗的核心逻辑 - 包含三个前置条件检查
    /// </summary>
    /// <remarks>
    /// 前置条件：
    /// 1. 战斗未运行 (_battleRunning = false)
    /// 2. 当前游戏模式已变为 Battle
    /// 3. BattleService 中存在待消费的战斗数据 (Payload)
    /// 
    /// 如果任一条件不满足，返回并打印相应的日志方便调试
    /// </remarks>
    private void StartBattleIfReady()
    {
        if (_battleRunning) return;
        if (GameModeManager.Instance.CurrentGameMode != GameMode.Battle)
        {
            Debug.Log("Game mode is not battle");
            return;
        }

        if (!BattleService.Instance.HasPendingPayload)
        {
            Debug.Log("No pending payload");
            return;
        }

        var payload = BattleService.Instance.ConsumeStartPayload();

        SetState(new BattleSetupState(this, payload));
        _battleRunning = true;
        _battleLoopRoutine = StartCoroutine(BattleLoopRoutine());
    }

    /// <summary>
    /// 状态机主循环协程 - FSM 的发动机，持续驱动状态执行
    /// </summary>
    /// <remarks>
    /// 执行流程：
    /// 1. 循环直到战斗结束或没有当前状态
    /// 2. 先执行 Enter()（状态进入时的初始化）
    /// 3. 检查状态是否中途切换（如果切换了则立即退出旧状态）
    /// 4. 执行 Execute()（状态的核心逻辑，每帧调用）
    /// 5. 最后执行 Exit()（状态退出前的清理）
    /// 
    /// 注意：Execute() 是抽象方法，子状态类会在这里实现复杂逻辑（如等待玩家选择）
    /// </remarks>
    private IEnumerator BattleLoopRoutine()
    {
        while (_battleRunning && _currentState != null)
        {
            var stateSnapshot = _currentState;
            yield return StartCoroutine(stateSnapshot.Enter());

            if (stateSnapshot != _currentState)
            {
                yield return StartCoroutine(stateSnapshot.Exit());
                continue;
            }

            yield return StartCoroutine(stateSnapshot.Execute());

            yield return StartCoroutine(stateSnapshot.Exit());
        }
    }
}