/*
 * 文件名：ItemButton.cs
 * 业务说明：控制 UI 按钮显示、选择和点击交互。
 */

using TMPro;
using Unity.VisualScripting;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemDescription;
    [SerializeField] private TMP_Text itemQuantity;
    [SerializeField] private GameObject itemTips;

    private Button _button;
    public Button CurrentButton => _button;

    protected InventoryItem _currentItem;
    public ItemDefinitionSO CurrentItemDefinition => _currentItem.ItemDefinition;

    private Action<ItemDefinitionSO> _onItemClick;

    #region 生命周期

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    protected virtual void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnClick);
    }

    #endregion

    /// <summary>
    /// 使用默认点击回调初始化物品按钮。
    /// </summary>
    /// <param name="inventoryItem">背包物品</param>
    public virtual void SetupButton(InventoryItem inventoryItem) => SetupButton(inventoryItem, null);

    /// <summary>
    /// 设置按钮显示数据和点击回调。
    /// </summary>
    /// <param name="inventoryItem">背包物品</param>
    /// <param name="onItemClick">点击回调</param>
    public virtual void SetupButton(InventoryItem inventoryItem, Action<ItemDefinitionSO> onItemClick)
    {
        _currentItem = inventoryItem;
        _onItemClick = onItemClick;
        itemIcon.sprite = InventoryManager.Instance.IconSet.GetIcon(inventoryItem.ItemDefinition.itemIconKey);
        itemName.text = inventoryItem.ItemDefinition.ItemName;
        itemDescription.text = inventoryItem.ItemDefinition.ItemDescription;

        if (itemQuantity is not null)
            itemQuantity.text = inventoryItem.Quantity.ToString();
        if (itemTips != null)
            itemTips.SetActive(false);
    }

    public void SetEquipedNameFormat()
    {
        if (CurrentItemDefinition != null)
            itemName.text = CurrentItemDefinition.ItemName + " (装备中)";
    }

    /// <summary>
    /// 处理按钮点击逻辑。
    /// </summary>
    protected virtual void OnClick()
    {
        if (_onItemClick is not null)
            _onItemClick.Invoke(CurrentItemDefinition);
    }

    /// <summary>
    /// 处理按钮取消选中时的显示逻辑。
    /// </summary>
    /// <param name="eventData">选择事件数据</param>
    public void OnDeselect(BaseEventData eventData)
    {
        itemTips.SetActive(false);
    }

    /// <summary>
    /// 处理按钮选中时的显示逻辑。
    /// </summary>
    /// <param name="eventData">选择事件数据</param>
    public void OnSelect(BaseEventData eventData)
    {
        itemTips.SetActive(true);
    }

    public void UpdateQuantity(int newQuantity)
    {
        if (itemQuantity is not null)
            itemQuantity.text = newQuantity.ToString();
    }
}