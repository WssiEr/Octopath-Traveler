/*
 * 文件名：InquirePanelController.cs
 * 业务说明：控制 InquirePanelController 对应对象的表现和交互流程。
 */

using TMPro;
using UnityEngine.UI;


public class InquirePanelController : PanelController
{
    [Header("打听面板")]
    [SerializeField] private TMP_Text npcNameText;
    [SerializeField] private Image npcAvatar;
    [SerializeField] private TMP_Text messageTitleText;
    [SerializeField] private TMP_Text messageContentText;

    public InquireAction _currentAction;
    private int _currentIndex = -1;

    [Header("按钮")]
    [SerializeField] private Button confirmButton;

    public override Type PanelActionType => typeof(InquireAction);


    /// <summary>
    /// 根据行动数据初始化面板显示。
    /// </summary>
    /// <param name="actionBase">行动数据</param>
    public override void SetupPanel(ActionBase actionBase)
    {
        base.SetupPanel(actionBase);

        FirstButton = confirmButton;
        BindButtons();
        SetDefaultSelection();
        _currentAction = (InquireAction)CurrentAction;

        ApplyMessage(_currentAction.PickRandomMessageIndex());
    }


    /// <summary>
    /// 应用打听消息到面板显示。
    /// </summary>
    /// <param name="messageIndex">消息索引</param>
    private void ApplyMessage(int messageIndex)
    {
        _currentAction.GetInquireActionData(messageIndex, out InquireActionData inquireActionData);
        _currentIndex = messageIndex;

        npcNameText.text = inquireActionData.personName;
        npcAvatar.sprite = inquireActionData.portraitOverride;
        messageContentText.text = inquireActionData.messages;
        messageTitleText.text = inquireActionData.title;
    }

    /// <summary>
    /// 绑定面板按钮事件。
    /// </summary>
    private void BindButtons()
    {
        RebindButtons(confirmButton, OnCancel);
    }
}
