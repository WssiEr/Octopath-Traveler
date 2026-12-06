/*
 * 文件名：InputSystemController.cs
 * 功能描述：
 *   - 管理玩家输入系统，并提供移动、确认等输入读取接口
 *   - 根据游戏模式切换启用 Player 或 UI 输入映射
 *
 * 备注：
 *   - 该类为单例控制器，统一管理 CharacterInputActions 生命周期
 *   - 通过监听 GameModeChangeEvent 保证不同模式下输入互不干扰
 */

using SFrameWork.Event;

public class InputSystemController : Singleton<InputSystemController>, IEventReceiver<GameModeChangeEvent>
{
    private static CharacterInputActions _inputActions;
    public static CharacterInputActions InputActions => _inputActions;

    private bool _isInitialized = false;
    private ActiveMap _currentMap = ActiveMap.None;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    protected override void Awake()
    {
        base.Awake();
        if (!_isInitialized)
        {
            _inputActions = new CharacterInputActions();
            _isInitialized = true;
        }
    }

    /// <summary>
    /// 启用对象时注册事件或初始化状态。
    /// </summary>
    void OnEnable()
    {
        EventBus.Subscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    void OnDisable()
    {
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 销毁对象时释放运行时资源。
    /// </summary>
    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    /// <summary>
    /// 读取玩家移动输入。
    /// </summary>
    /// <returns>位置或方向数据</returns>
    public Vector2 GetMovementInput()
    {
        if (!_isInitialized || _currentMap != ActiveMap.Player)
            return Vector2.zero;
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }

    /// <summary>
    /// 判断玩家确认键是否按下。
    /// </summary>
    /// <returns>判断结果</returns>
    public bool GetPlayerConfirmPressed()
    {
        if (!_isInitialized || _currentMap != ActiveMap.Player)
            return false;
        return _inputActions.Player.Confirm.WasPressedThisFrame(); // TODO: Add more actions
    }

    /// <summary>
    /// 判断 UI 取消键是否按下。
    /// </summary>
    /// <returns>判断结果</returns>
    public bool GetUICancelPressed()
    {
        if (!_isInitialized || _currentMap != ActiveMap.UI)
            return false;
        return _inputActions.UI.Cancel.WasPressedThisFrame();
    }

    public bool GetMenuPressed()
    {
        if (!_isInitialized)
            return false;
        return _inputActions.UI.Menu.WasPressedThisFrame() || _inputActions.Player.Menu.WasPressedThisFrame();
    }

    public Vector2 GetNavigateInput()
    {
        if (!_isInitialized || _currentMap != ActiveMap.UI)
            return Vector2.zero;
        return _inputActions.UI.Navigate.ReadValue<Vector2>();
    }


    public bool GetUISubmitPressed()
    {
        if (!_isInitialized || _currentMap != ActiveMap.UI)
            return false;
        return _inputActions.UI.Submit.WasPressedThisFrame();
    }

    #region 事件实现

    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(GameModeChangeEvent evt)
    {
        Debug.Log(evt.newMode);
        _currentMap = GetActiveMap(evt.newMode);

        switch (_currentMap)
        {
            case ActiveMap.Player:
                _inputActions.Player.Enable();
                _inputActions.UI.Disable();

                break;
            case ActiveMap.UI:
                _inputActions.Player.Disable();
                _inputActions.UI.Enable();
                break;
            case ActiveMap.None:
            default:
                break;
        }
    }

    #endregion

    /// <summary>
    /// 根据游戏模式获取启用的输入映射。
    /// </summary>
    /// <param name="gamemode">游戏模式</param>
    /// <returns>输入映射类型</returns>
    private ActiveMap GetActiveMap(GameMode gamemode)
    {
        switch (gamemode)
        {
            case GameMode.InteractionMenu:
            case GameMode.Battle:
            case GameMode.Pause:
                return ActiveMap.UI;
            case GameMode.Explore:
            default:
                return ActiveMap.Player;
        }
    }
}