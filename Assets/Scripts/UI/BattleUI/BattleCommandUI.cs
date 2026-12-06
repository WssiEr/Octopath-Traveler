using UnityEngine.UI;

public class BattleCommandUI : Singleton<BattleCommandUI>
{
    [Header("主命令面板")][SerializeField] private CanvasGroup commandMenuCanvasGroup;

    [Header("Buttons")][SerializeField] private Button btnAttack;
    [SerializeField] private Button btnSkill;
    [SerializeField] private Button btnItem;
    [SerializeField] private Button btnDefand;
    [SerializeField] private Button btnEscape;

    private BattleEntity _currentEntity;
    private Action<BattleCommandType> _onCommandSelected;

    protected override void Awake()
    {
        base.Awake();
        BindPrimaryButtons();
        commandMenuCanvasGroup.gameObject.SetActive(false);
    }

    private void BindPrimaryButtons()
    {
        btnAttack.onClick.AddListener(() => OnCommandClicked(BattleCommandType.Attack));
        btnSkill.onClick.AddListener(() => OnCommandClicked(BattleCommandType.Skill));
        btnItem.onClick.AddListener(() => OnCommandClicked(BattleCommandType.Item));
        btnDefand.onClick.AddListener(() => OnCommandClicked(BattleCommandType.Defend));
        btnEscape.onClick.AddListener(() => OnCommandClicked(BattleCommandType.Escape));
    }

    public void RequestInput(BattleEntity entity, Action<BattleCommandType> onCommandSelected)
    {
        // TODO: Request input from the entity for the command type
        _currentEntity = entity;
        _onCommandSelected = onCommandSelected;
        ShowPanel();
    }

    private void CloseAndInvoke(BattleCommandType commandType)
    {
        ClosePanel();
        _onCommandSelected?.Invoke(commandType);
        _onCommandSelected = null;
    }

    private void OnCommandClicked(BattleCommandType commandType)
    {
        CloseAndInvoke(commandType);
    }

    public void ShowPanel()
    {
        commandMenuCanvasGroup.gameObject.SetActive(true);
        btnAttack.Select();
    }

    public void ClosePanel() => commandMenuCanvasGroup.gameObject.SetActive(false);
}