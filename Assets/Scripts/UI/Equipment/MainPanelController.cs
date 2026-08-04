using TMPro;
using UnityEngine.UI;

public class MainPanelController : PanelController
{
    [Header("Main Panel")] [SerializeField]
    private Button itemButton;

    [SerializeField] private Button equipmentButton;
    [SerializeField] private TMP_Text currencyAmountText;

    [Header("Panels")] [SerializeField] private EquipmentPanelController equipmentPanelController;
    [SerializeField] private ItemPanelController itemPanelController;
    [SerializeField] private CanvasGroup leftPartCanvasGroup;

    private GameObject _currentPanel;
    private Button _lastButtonPressed;

    private void Awake()
    {
        RebindButtons(itemButton, OpenItemPanel);
        RebindButtons(equipmentButton, OpenEquipmentPanel);
        UpdateCurrencyDisplay();
    }

    private void OnEnable()
    {
        FirstButton = itemButton;
        SetDefaultSelection();
        UpdateCurrencyDisplay();
    }

    void OnDisable()
    {
        if (_currentPanel != null)
            _currentPanel.SetActive(false);
        leftPartCanvasGroup.interactable = true;
        _currentPanel = null;
    }

    private void OpenItemPanel()
    {
        OpenPanel(itemPanelController.gameObject, itemButton);
        itemPanelController.SetupPanel(PanelType.Item);
    }

    private void OpenEquipmentPanel()
    {
        OpenPanel(equipmentPanelController.gameObject, itemButton);
        equipmentPanelController.SetupWithPartyMember(PartyManager.Instance != null
            ? PartyManager.Instance.PartyMembers
            : null);
    }

    private void OpenPanel(GameObject panel, Button sourceButton)
    {
        _lastButtonPressed = sourceButton;
        panel.SetActive(true);
        _currentPanel = panel;
        leftPartCanvasGroup.interactable = false;
    }

    private void UpdateCurrencyDisplay()
    {
        if (currencyAmountText == null)
            return;

        var inventory = InventoryManager.Instance;
        int currentMoney = inventory.Currency;
        currencyAmountText.text = $"持有金额:{currentMoney.ToString()}";
    }

    public override bool HandleCancelInput()
    {
        if (_currentPanel == null || !_currentPanel.activeSelf)
            return false;
        if (equipmentPanelController != null && _currentPanel == equipmentPanelController.gameObject &&
            equipmentPanelController.HandleCancelInput())
            return true;
        CloseCurrentPanel();
        return true;
    }

    private void CloseCurrentPanel()
    {
        FirstButton = _lastButtonPressed;
        _currentPanel.SetActive(false);
        _currentPanel = null;
        leftPartCanvasGroup.interactable = true;
        SetDefaultSelection();
    }
}