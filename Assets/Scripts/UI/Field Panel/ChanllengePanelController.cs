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

    //public override Type PanelActionType => typeof(chanllengePanel);
}