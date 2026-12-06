/*
 * 文件名：GameModeManager.cs
 * 功能描述：
 *   - 管理当前游戏模式，并负责请求和应用模式切换
 *   - 在模式变化时发布 GameModeChangeEvent，驱动输入、相机、UI等模块同步变化
 *
 * 备注：
 *   - 该类为单例管理器，作为游戏模式状态的统一入口
 *   - 当前包含基础的模式切换限制逻辑
 */

using SFrameWork.Event;

public class GameModeManager : Singleton<GameModeManager>
{
    public GameMode CurrentGameMode;

    [SerializeField] private GameMode defaultMode = GameMode.Explore;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        CurrentGameMode = defaultMode;

        //锁60帧
        Application.targetFrameRate = 60;
    }

    /// <summary>
    /// 启动时发布默认游戏模式并应用模式状态。
    /// </summary>
    void Start()
    {
        EventBus.Publish(new GameModeChangeEvent(CurrentGameMode));
        AppleMode(CurrentGameMode);
    }

    /// <summary>
    /// 请求切换到指定游戏模式。
    /// </summary>
    /// <param name="newMode">新游戏模式</param>
    public void RequestChangeMode(GameMode newMode)
    {
        if (Instance != this)
            return;
        if (!CanSwitchMode(newMode))
            return;
        AppleMode(newMode);
    }

    /// <summary>
    /// 判断当前是否允许切换到指定游戏模式。
    /// </summary>
    /// <param name="newMode">新游戏模式</param>
    /// <returns>判断结果</returns>
    public bool CanSwitchMode(GameMode newMode)
    {
        if (CurrentGameMode == GameMode.Battle)
            return false;
        return true;
    }

    /// <summary>
    /// 应用指定游戏模式并发布模式变化事件。
    /// </summary>
    /// <param name="newMode">新游戏模式</param>
    public void AppleMode(GameMode newMode)
    {
        CurrentGameMode = newMode;
        EventBus.Publish(new GameModeChangeEvent(CurrentGameMode));
    }
}