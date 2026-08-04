/*
 * 文件名：RecruitPanelController.cs
 * 业务说明：控制 RecruitPanelController 对应对象的表现和交互流程。
 */

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class RecruitPanelController : PanelController
{
    [Header("招募数据")]
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button confimButton;
    [SerializeField] private Button cancelButton;

    public override Type PanelActionType => typeof(RecruitAction);
    /// <summary>
    /// 根据行动数据初始化面板显示。
    /// </summary>
    /// <param name="actionBase">行动数据</param>
    public override void SetupPanel(ActionBase actionBase)
    {
        base.SetupPanel(actionBase);

        RecruitAction recruitAction = (RecruitAction)actionBase;

        npcNameText.text = recruitAction.CurrentCharacter.Name;
        characterImage.sprite = recruitAction.CurrentCharacter.Portrait;
        levelText.text = recruitAction.CurrentCharacter.baseLevel.ToString();

        BindButtons();
        SetDefaultSelection();
    }

    /// <summary>
    /// 绑定面板按钮事件。
    /// </summary>
    private void BindButtons()
    {
        RebindButtons(confimButton, OnConfirm);
        RebindButtons(cancelButton, OnCancel);
    }
}

