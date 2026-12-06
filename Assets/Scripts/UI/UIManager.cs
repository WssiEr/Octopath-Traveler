/*
 * 文件名：UIManager.cs
 * 业务说明：管理 UIManager 对应模块的核心业务流程。
 */

using UnityEngine;
using SFrameWork.Event;

public class UIManager : MonoBehaviour, IEventReceiver<PanelRequestEvent>, IEventReceiver<GameModeChangeEvent>
{
    [Header("根节点与特殊面板引用")] [SerializeField, Tooltip("探索模式下显示的总体 UI 根节点")]
    public GameObject fieldUIroot;

    [Header("Battle UI")] public GameObject battleUiRoot;
    [SerializeField] private GameObject mainPanel;

    private readonly Dictionary<Type, PanelController> _panelControllerDict = new();
    private readonly List<PanelController> _allPanelList = new();

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        _panelControllerDict.Clear();
        _allPanelList.Clear();

        GetPanelsFromRoot(transform);
    }

    /// <summary>
    /// 从根节点收集所有面板控制器。
    /// </summary>
    /// <param name="root">根节点</param>
    private void GetPanelsFromRoot(Transform root)
    {
        var panels = root.GetComponentsInChildren<PanelController>(true);
        foreach (var panel in panels)
        {
            _allPanelList.Add(panel);
            if (panel.PanelActionType is null)
                continue; //修改点
            _panelControllerDict.Add(panel.PanelActionType, panel);
        }
    }

    /// <summary>
    /// 每帧处理当前对象的业务逻辑。
    /// </summary>
    void Update()
    {
        var mode = GameModeManager.Instance.CurrentGameMode;
        var input = InputSystemController.Instance;
        if (mode is GameMode.Battle)
            return;
        if (input.GetUICancelPressed())
            HandleGlobalCancelInput(mode);
        if (input.GetMenuPressed())
            HandleGlobalMenuInput(mode);
    }


    private void HandleGlobalCancelInput(GameMode currentMode)
    {
        if (TryHandleCancelByActivePanel())
            return;

        if (IsAnyPanelActive())
        {
            GameModeManager.Instance.RequestChangeMode(GameMode.Explore);
            CloseAllPanel();
            return;
        }

        if (currentMode == GameMode.InteractionMenu)
        {
            GameModeManager.Instance.RequestChangeMode(GameMode.Explore);
        }
    }

    private void HandleGlobalMenuInput(GameMode currentMode)
    {
        if (mainPanel.activeInHierarchy)
        {
            CloseAllPanel();
            mainPanel.SetActive(false);
            GameModeManager.Instance.RequestChangeMode(GameMode.Explore);
            return;
        }

        if (currentMode == GameMode.InteractionMenu)
            return;
        if (IsAnyPanelActive())
            return;

        GameModeManager.Instance.RequestChangeMode(GameMode.Pause);
        mainPanel.SetActive(true);
    }

    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(PanelRequestEvent evt)
    {
        var panelType = evt.actionBase.GetType();
        _panelControllerDict.TryGetValue(panelType, out var panelController);
        panelController?.gameObject.SetActive(true);
        panelController?.SetupPanel(evt.actionBase);
    }

    /// <summary>
    /// 启用对象时注册事件或初始化状态。
    /// </summary>
    void OnEnable()
    {
        EventBus.Subscribe<PanelRequestEvent>(this);
        EventBus.Subscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    void OnDisable()
    {
        EventBus.Unsubscribe<PanelRequestEvent>(this);
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 判断当前是否有面板处于显示状态。
    /// </summary>
    /// <returns>判断结果</returns>
    private bool IsAnyPanelActive()
    {
        foreach (var panel in _allPanelList)
        {
            if (panel.gameObject.activeSelf)
                return true;
        }

        return false;
    }


    /// <summary>
    /// 关闭所有已注册面板。
    /// </summary>
    private void CloseAllPanel()
    {
        foreach (var panel in _allPanelList)
        {
            panel.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// 将取消操作交给当前显示的面板处理。
    /// </summary>
    private bool TryHandleCancelByActivePanel()
    {
        foreach (var panel in _allPanelList)
        {
            if (!panel.gameObject.activeSelf)
                continue;
            if (panel.HandleCancelInput())
                return true;
        }

        return false;
    }

    private void ApplyUIRootMode(GameMode mode)
    {
        bool isBattle = mode == GameMode.Battle;
        fieldUIroot.SetActive(!isBattle);
        battleUiRoot.SetActive(isBattle);
    }

    public void OnEvent(GameModeChangeEvent evt)
    {
        ApplyUIRootMode(evt.newMode);
    }
}