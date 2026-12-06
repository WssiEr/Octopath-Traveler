using System.Collections;

/// <summary>
/// 战斗状态基类 - 使用模板方法模式定义状态的统一接口
/// </summary>
/// <remarks>
/// 设计思想：
/// 1. 采用依赖注入 (DI) 将 BattleController 传递给状态类，实现松耦合
/// 2. 通过抽象方法 Execute() 强制子类实现核心逻辑
/// 3. 通过虚方法 Enter()/Exit() 提供可选的默认行为（生命周期钩子）
/// 4. 返回 IEnumerator 支持协程，便于处理异步操作和延时
/// 
/// 典型使用场景：
/// - PlayerTurnState: 玩家回合状态
/// - EnemyTurnState: 敌人回合状态
/// - BattleSetupState: 战斗初始化状态
/// - VictoryState: 胜利结算状态
/// </remarks>
public abstract class BattleState
{
    /// <summary>
    /// 战斗控制器引用 - 用于访问战场数据、当前实体、状态管理等
    /// </summary>
    protected readonly BattleController _battleController;

    /// <summary>
    /// 构造函数 - 通过依赖注入获取 BattleController
    /// </summary>
    /// <param name="battleController">战斗控制器实例，管理整个战斗流程</param>
    public BattleState(BattleController battleController)
    {
        _battleController = battleController;
    }

    /// <summary>
    /// 进入状态时的回调 - 只执行一次
    /// </summary>
    /// <returns>协程对象，支持异步执行和等待操作</returns>
    /// <remarks>
    /// 用途示例：
    /// - 播放入场动画
    /// - 显示 UI 提示（如"玩家的回合"）
    /// - 初始化状态所需的数据结构
    /// - 触发游戏事件
    /// 如果不需要特殊处理，返回 yield break() 即可（默认空实现）
    /// </remarks>
    public virtual IEnumerator Enter()
    {
        yield break; // 默认空实现，直接结束协程
    }

    /// <summary>
    /// 执行状态的核心逻辑 - 在状态激活期间每帧都会调用
    /// </summary>
    /// <returns>协程对象，可以包含复杂的循环逻辑和等待条件</returns>
    /// <remarks>
    /// 关键职责：
    /// 1. 持续监听状态相关的条件（如等待玩家输入）
    /// 2. 根据条件变化决定是否切换状态（可通过修改 BattleController._currentState 实现）
    /// 3. 可以使用 yield return null 等待下一帧或特定条件满足
    /// 
    /// 注意：这是抽象方法，子类必须实现！
    /// </remarks>
    public abstract IEnumerator Execute();

    /// <summary>
    /// 退出状态时的回调 - 只执行一次
    /// </summary>
    /// <returns>协程对象，支持清理资源等操作</returns>
    /// <remarks>
    /// 用途示例：
    /// - 隐藏状态专用的 UI 面板
    /// - 停止播放相关音效
    /// - 释放临时占用的资源
    /// - 清理临时数据结构
    /// 如果不需要特殊处理，返回 yield break() 即可（默认空实现）
    /// </remarks>
    public virtual IEnumerator Exit()
    {
        yield break; // 默认空实现
    }
}