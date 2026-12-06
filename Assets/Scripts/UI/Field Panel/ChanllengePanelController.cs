using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChanllengePanelController : PanelController
{
    [Header("Chanllenge Panel")] [SerializeField]
    private Image characterImage;

    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private Button confimButton;
    [SerializeField] private Button cancelButton;

    public override Type PanelActionType => typeof(ChanllengeAction);

    public override void SetupPanel(ActionBase actionBase)
    {
        base.SetupPanel(actionBase);
        ChanllengeAction chanllengeAction = (ChanllengeAction)actionBase;
        var currentCharacter = chanllengeAction.CurrentCharacter;

        characterImage.sprite = currentCharacter.Portrait;
        npcNameText.text = currentCharacter.Name;
        difficultyText.text = "难度:" + chanllengeAction.Difficulty.ToString();
        RebindButtons(confimButton, OnConfirm);
        RebindButtons(cancelButton, OnCancel);
        FirstButton = confimButton;
        SetDefaultSelection();
    }
}