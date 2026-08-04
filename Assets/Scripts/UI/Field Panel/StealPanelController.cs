using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StealPanelController : PanelController
{
    [Header("Steal Panel")]
    [SerializeField] private StealItemButton stealItemButtonPrefab;
    [SerializeField] private RectTransform contentroot;

    [Header("Popup")]
    [SerializeField] private RectTransform confirmPopup;
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    public override Type PanelActionType => typeof(StealAction);

    private readonly List<StealItemButton> _stealItemButton = new();

    private StealAction CurrentStealAction => (StealAction)CurrentAction;

    private ItemDefinitionSO _pendingItem;

    public override void SetupPanel(ActionBase actionBase)
    {
        base.SetupPanel(actionBase);

        confirmPopup.gameObject.SetActive(false);
        RefreshItemList();
    }

    private void RefreshItemList()
    {
        ClearItemList();

        foreach (InventoryItem item in CurrentStealAction.itemsToSteal)
        {
            StealItemButton stealItemButton = Instantiate(stealItemButtonPrefab, contentroot);
            stealItemButton.SetupButton(item, OpenConfirmPopup);
            _stealItemButton.Add(stealItemButton);

            FirstButton = _stealItemButton[0].CurrentButton;
            SetDefaultSelection();
        }
    }

    private void OpenConfirmPopup(ItemDefinitionSO itemDefinition)
    {
        _pendingItem = itemDefinition;
        FirstButton = confirmButton;
        confirmPopup.gameObject.SetActive(true);
        cancelButton.gameObject.SetActive(true);

        popupText.text = $"{itemDefinition.name} 成功率:{itemDefinition.RarityWeight}%";
        SetButtonInteractable(false);

        RebindButtons(confirmButton, OnConfirm);
        RebindButtons(cancelButton, ClosePopup);

        SetDefaultSelection();
    }

    protected override void OnConfirm()
    {
        bool success = CurrentStealAction.TrySteal(_pendingItem);
        popupText.text = success ? "偷取成功" : "偷取失败";
        cancelButton.gameObject.SetActive(false);
        RebindButtons(confirmButton, ClosePopup);
    }
    private void ClosePopup()
    {
        HidePopup();
        RefreshItemList();
    }

    private void HidePopup()
    {
        _pendingItem = null;
        confirmPopup.gameObject.SetActive(false);
        SetButtonInteractable(true);
    }

    public override bool HandleCancelInput()
    {
        if (confirmPopup.gameObject.activeSelf)
        {
            ClosePopup();
            return true;
        }
        return false;
    }
    private void SetButtonInteractable(bool interactor)
    {
        foreach (StealItemButton stealItemButton in _stealItemButton)
            stealItemButton.CurrentButton.interactable = interactor;
    }

    private void ClearItemList()
    {
        foreach (StealItemButton item in _stealItemButton)
            Destroy(item.gameObject);

        _stealItemButton.Clear();
        FirstButton = null;
    }
}
