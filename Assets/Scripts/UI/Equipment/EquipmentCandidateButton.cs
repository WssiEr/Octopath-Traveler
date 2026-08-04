using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentCandidateButton : MonoBehaviour, ISelectHandler
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text ownedCountText;

    [Header("Color")] [SerializeField] private Color normalTextColor;
    [SerializeField] private Color selectedTextColor;

    private Button _button;
    private int _index;
    public Action<int> OnSelect;
    public Action<int> OnClick;
    public Button Button => _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(HandleClick);
    }

    public void Setup(int index, EquipmentItemSO item, int ownedCount, bool interactable, ItemIconSetSO iconset)
    {
        _index = index;
        _button.interactable = interactable;

        itemNameText.text = item != null ? item.ItemName : "无装备";
        ownedCountText.text = item != null ? ownedCount.ToString() : "-";

        if (item != null)
        {
            itemIcon.sprite = iconset.GetIcon(item.itemIconKey);
            itemIcon.enabled = true;
        }
        else
        {
            itemIcon.sprite = null;
            itemIcon.enabled = false;
        }
    }

    void ISelectHandler.OnSelect(BaseEventData eventData)
    {
        Debug.Log($"[CandidateButton] OnSelect index={_index}, interactable={_button.interactable}");
        if (!_button.interactable) return;
        OnSelect?.Invoke(_index);
    }

    private void HandleClick()
    {
        if (!_button.interactable) return;
        OnClick?.Invoke(_index);
    }
}