/*
 * 文件名：InteractionUIController.cs
 * 功能描述：
 *   - 管理场景交互相关UI，包括头顶行动图标和交互菜单按钮
 *   - 监听交互事件，根据当前目标的可用命令动态刷新UI
 *
 * 备注：
 *   - 使用对象池复用图标和按钮，减少频繁创建销毁
 *   - 打开交互菜单时会请求切换到 InteractionMenu 游戏模式
 */

using SFrameWork.Event;
using UnityEngine.EventSystems;
using UnityEngine.LowLevel;
using UnityEngine.Pool;
using UnityEngine.UI;

public class InteractionUIController : MonoBehaviour,
IEventReceiver<InteractionChangedEvent>,
IEventReceiver<InteractionMenuRequestEvent>,
IEventReceiver<GameModeChangeEvent>
{
    [Header("Head Icon")]
    [SerializeField] private RectTransform actionIconHolder;
    [SerializeField] private GameObject actionIconPrefab;

    [Header("Menu Botton")]
    [SerializeField] private RectTransform actionMenuHolder;
    [SerializeField] private GameObject actionMenuBottonPrefab;

    private ObjectPool<GameObject> _iconPool;
    private ObjectPool<GameObject> _menubuttonPool;

    private readonly List<GameObject> _activeIcons = new(8);
    private readonly List<GameObject> _activeButtons = new(8);

    private IReadOnlyList<ActionCommandInfo> _currentCommmandList;

    private Transform _headAnchor;

    private InteractionBase _target;

    #region 代码周期
    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        InitPool();
        actionIconHolder.gameObject.SetActive(false);
    }

    /// <summary>
    /// 启用对象时注册事件或初始化状态。
    /// </summary>
    void OnEnable()
    {
        EventBus.Subscribe<InteractionChangedEvent>(this);
        EventBus.Subscribe<InteractionMenuRequestEvent>(this);
        EventBus.Subscribe<GameModeChangeEvent>(this);

    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    void OnDisable()
    {
        EventBus.Unsubscribe<InteractionChangedEvent>(this);
        EventBus.Unsubscribe<InteractionMenuRequestEvent>(this);
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }

    // /// <summary>
    // /// 每帧处理当前对象的业务逻辑。
    // /// </summary>
    // void Update()
    // {
    //     if (GameModeManager.Instance.CurrentGameMode is not GameMode.InteractionMenu)
    //         return;
    //     var input = InputSystemController.Instance;
    //     if (input.GetUICancelPressed())
    //     {
    //         CloseMenu(true);
    //         GameModeManager.Instance.RequestChangeMode(GameMode.Explore);
    //     }
    // }


    /// <summary>
    /// 在帧末更新对象位置或显示状态。
    /// </summary>
    void LateUpdate()
    {
        if (!actionIconHolder.gameObject.activeSelf || _headAnchor == null)
            return;
        UpdateHeadIconPosition();
    }

    #endregion

    /// <summary>
    /// 更新头顶行动图标位置。
    /// </summary>
    private void UpdateHeadIconPosition()
    {
        if (_target is null || !_target.isActiveAndEnabled)
        {
            HideHeadIcons();
            return;
        }
        var worldPos = _headAnchor.position;
        var screenPos = Camera.main.WorldToScreenPoint(worldPos);

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(transform as RectTransform, screenPos, null, out var localPoint))
            actionIconHolder.anchoredPosition = localPoint;
    }

    #region 对象池相关方法
    /// <summary>
    /// 初始化交互 UI 对象池。
    /// </summary>
    private void InitPool()
    {
        _iconPool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(actionIconPrefab, actionIconHolder),
            actionOnGet: (obj) =>
            {
                obj.SetActive(true);
                obj.transform.SetAsLastSibling();
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            defaultCapacity: 8,
            maxSize: 20);

        _menubuttonPool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(actionMenuBottonPrefab, actionMenuHolder),
            actionOnGet: (obj) =>
            {
                obj.SetActive(true);
                obj.transform.SetAsLastSibling();
            },
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            defaultCapacity: 8,
            maxSize: 20);
    }

    /// <summary>
    /// 同步对象池活动对象数量。
    /// </summary>
    /// <param name="activeList">活动对象列表</param>
    /// <param name="pool">对象池</param>
    /// <param name="targetCount">目标数量</param>
    private void SyncPool(List<GameObject> activeList, ObjectPool<GameObject> pool, int targetCount)
    {
        while (activeList.Count > targetCount)
        {
            int lastIndex = activeList.Count - 1;
            GameObject item = activeList[lastIndex];
            pool.Release(item);
            activeList.RemoveAt(lastIndex);
        }

        while (activeList.Count < targetCount)
        {
            GameObject item = pool.Get();
            activeList.Add(item);
        }
    }

    /// <summary>
    /// 释放所有活动对象回对象池。
    /// </summary>
    /// <param name="activelist">活动对象列表</param>
    /// <param name="pool">对象池</param>
    private void ReleaseAll(List<GameObject> activelist, ObjectPool<GameObject> pool)
    {
        // 遍历活动列表中的所有游戏对象
        for (int i = 0; i < activelist.Count; i++)
        {
            // 将当前游戏对象释放回对象池
            pool.Release(activelist[i]);
        }
        // 清空活动列表，因为所有对象都已回收到对象池
        activelist.Clear();
    }

    #endregion


    #region 事件相关方法
    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(InteractionChangedEvent evt)
    {
        _target = evt.target;
        if (!evt.inRange || evt.target is null)
        {
            //关闭头顶显示icon
            HideHeadIcons();
            _currentCommmandList = null;
            _target = null;
            return;
        }

        _currentCommmandList = evt.target.CacheCommandInfo;
        _headAnchor = evt.target.HeadAnchor;

        ShowHeadIcons();
    }
    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(InteractionMenuRequestEvent evt)
    {
        HideHeadIcons();

        actionMenuHolder.gameObject.SetActive(true);
        OpenMenu(evt.target);
    }

    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(GameModeChangeEvent evt)
    {
        if (evt.newMode == GameMode.InteractionMenu)
            return;
        if (actionMenuHolder.gameObject.activeSelf)
            HideActionMenu();
        if (evt.newMode == GameMode.Explore)
        {
            if (_currentCommmandList is not null && _currentCommmandList.Count > 0)
                ShowHeadIcons();
            return;
        }

        HideHeadIcons();
    }

    #endregion
    /// <summary>
    /// 打开当前目标的交互菜单。
    /// </summary>
    /// <param name="target">交互目标</param>
    private void OpenMenu(InteractionBase target)
    {
        GameModeManager.Instance.RequestChangeMode(GameMode.InteractionMenu);

        SyncPool(_activeButtons, _menubuttonPool, _currentCommmandList.Count);

        Button firstBtn = null;
        for (int i = 0; i < _activeButtons.Count; i++)
        {
            var btn = _activeButtons[i];
            var cmd = _currentCommmandList[i];

            int commandIndex = i;
            btn.GetComponent<ActionMenuButton>().SetButton(cmd, () =>
            {
                target.ExecuteCommandFromUI(commandIndex);
                CloseMenu(false);
            });

            if (firstBtn is null)
                firstBtn = btn.GetComponent<Button>();

            if (firstBtn is not null)
            {
                firstBtn.Select();
                EventSystem.current.SetSelectedGameObject(firstBtn.gameObject);
            }
        }

    }

    /// <summary>
    /// 关闭交互菜单。
    /// </summary>
    /// <param name="restoreHeadIcons">是否恢复头顶图标</param>
    private void CloseMenu(bool restoreHeadIcons)
    {
        HideActionMenu();
        if (restoreHeadIcons)
            ShowHeadIcons();
        else
            HideHeadIcons();
    }

    /// <summary>
    /// 隐藏头顶行动图标。
    /// </summary>
    private void HideHeadIcons()
    {
        actionIconHolder?.gameObject.SetActive(false);
        ReleaseAll(_activeIcons, _iconPool);
    }

    /// <summary>
    /// 隐藏交互行动菜单。
    /// </summary>
    private void HideActionMenu()
    {
        actionMenuHolder?.gameObject.SetActive(false);
        ReleaseAll(_activeButtons, _menubuttonPool);

    }

    /// <summary>
    /// 显示当前可用行动的头顶图标。
    /// </summary>
    private void ShowHeadIcons()
    {
        if (_currentCommmandList == null || _currentCommmandList.Count == 0)
        {
            /*actionIconHolder.gameObject.SetActive(false);
            SyncPool(_activeIcons, _iconPool, 0);*/
            return;
        }

        actionIconHolder.gameObject.SetActive(true);

        SyncPool(_activeIcons, _iconPool, _currentCommmandList.Count);

        for (int i = 0; i < _activeIcons.Count; i++)
        {
            var obj = _activeIcons[i];
            var cmd = _currentCommmandList[i];

            obj.GetComponent<Image>().sprite = cmd.Icon;
        }
    }


}
