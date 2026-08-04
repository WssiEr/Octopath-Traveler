/*
 * 文件名：EquipmentSlotButton.cs
 * 业务说明：装备槽位按钮组件，用于装备面板中展示单个装备槽（武器、防具等）。
 *           处理选中与点击事件，并根据槽位可用性及输入使能状态控制交互性。
 */

using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 装备槽位按钮组件。
/// 继承 MonoBehaviour 并实现 ISelectHandler，作为装备面板中的单个装备槽按钮，
/// 展示当前装备名称（无装备时显示"未装备"），并在被选中或点击时通过回调通知父级面板。
/// </summary>
public class EquipmentSlotButton : MonoBehaviour, ISelectHandler
{
    [SerializeField] private TMP_Text slotNameText; // 展示装备名称的文本组件
    [SerializeField] private Image slotIconImage;
    private Button _button; // 关联的按钮组件（懒加载获取）
    private int _index; // 当前槽位在父级面板中的索引

    private Action<int> _onSelect; // 被选中时的回调（参数为槽位索引）
    private Action<int> _onClicked; // 被点击时的回调（参数为槽位索引）

    public Sprite SlotIconSprite => slotIconImage.sprite;

    /// <summary>
    /// 获取关联的 Button 组件。
    /// 采用懒加载方式：首次访问时通过 GetComponent 获取，
    /// 同时缓存按钮的默认 Navigation 配置，以便后续禁用/恢复导航时使用。
    /// </summary>
    public Button Button
    {
        get
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
                _defaultNavigation = _button.navigation;
            }

            return _button;
        }
    }

    private bool _isSlotUsable = true; // 当前槽位是否可用（某些角色无法装备某类装备时为 false）
    private bool _isInputEnabled = false; // 是否已启用输入（由父级面板统一控制交互开关）

    private Navigation _defaultNavigation; // 缓存的按钮默认导航配置
    private CanvasGroup canvasGroup; // 关联的 CanvasGroup，用于控制透明度与交互性

    private void Awake()
    {
        // 绑定点击事件处理
        Button.onClick.AddListener(HandleClick);
        canvasGroup = GetComponent<CanvasGroup>();
    }

    /*private void OnDisable()
    {
        // 组件禁用时移除所有点击监听，防止残留回调
        _button.onClick.RemoveAllListeners();
    }*/

    /// <summary>
    /// 初始化装备槽位按钮。
    /// </summary>
    /// <param name="equipmentItem">该槽位对应的装备数据，为 null 表示未装备</param>
    /// <param name="index">槽位在父级面板中的索引</param>
    /// <param name="onSelect">被选中时的回调</param>
    /// <param name="onClicked">被点击时的回调</param>
    /// <param name="isSlotUsable">该槽位对当前角色是否可用</param>
    public void Setup(EquipmentItemSO equipmentItem, int index, Action<int> onSelect, Action<int> onClicked,
        bool isSlotUsable)
    {
        _index = index;
        _onSelect = onSelect;
        _onClicked = onClicked;
        _isSlotUsable = isSlotUsable;

        // 未装备时显示"未装备"，否则显示装备名称
        string displayname = equipmentItem != null ? equipmentItem.ItemName : "未装备";
        slotNameText.text = displayname;

        // 根据当前状态应用按钮的交互与视觉表现
        ApplyButtonInteractableState();
    }

    public void SetInputEnabled(bool isEnabled)
    {
        _isInputEnabled = isEnabled;
        ApplyButtonInteractableState();
    }

    /// <summary>
    /// 根据输入使能状态与槽位可用性，统一应用按钮的交互与视觉状态。
    /// 仅当输入已启用且槽位可用时按钮才可交互；不可交互时禁用导航避免被选中，
    /// 并通过 CanvasGroup 调整透明度以区分可用/不可用槽位。
    /// </summary>
    private void ApplyButtonInteractableState()
    {
        // 同时满足"输入已启用"与"槽位可用"才允许交互
        bool isInteractable = _isInputEnabled && _isSlotUsable;
        Button.interactable = isInteractable;
        // 不可用槽位降低透明度以作视觉提示
        canvasGroup.alpha = _isSlotUsable ? 1f : 0.5f;
        canvasGroup.interactable = isInteractable;

        // 不可交互时关闭导航，防止手柄/键盘焦点停留在此按钮
        Navigation navigation = _defaultNavigation;
        if (!isInteractable)
            navigation.mode = Navigation.Mode.None;
        Button.navigation = navigation;
    }

    /// <summary>
    /// 点击事件处理：按钮不可交互时直接返回，否则触发点击回调。
    /// </summary>
    private void HandleClick()
    {
        if (!_button.interactable)
            return;
        _onClicked?.Invoke(_index);
    }

    /// <summary>
    /// 实现 ISelectHandler：当按钮被选中（手柄/键盘导航）时触发选中回调，
    /// 用于父级面板展示对应槽位的装备对比信息。按钮不可交互时不响应。
    /// </summary>
    /// <param name="eventData">选中事件数据</param>
    public void OnSelect(BaseEventData eventData)
    {
        if (!_button.interactable)
            return;
        _onSelect?.Invoke(_index);
    }
}