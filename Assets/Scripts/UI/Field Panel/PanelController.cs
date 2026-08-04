/*
 * 文件名：PanelController.cs
 * 业务说明：控制 PanelController 对应对象的表现和交互流程。
 */

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SFrameWork.Event;
using UnityEngine.Events;

public class PanelController : MonoBehaviour, IEventReceiver<GameModeChangeEvent>
{
    [Header("Action")]
    public ActionBase CurrentAction;

    [Header("Button")]
    public Button FirstButton;

    [Header("Icon")]
    public Image actionIcon;

    public virtual Type PanelActionType => null;

    /// <summary>
    /// 根据行动数据初始化面板显示。
    /// </summary>
    /// <param name="actionBase">行动数据</param>
    public virtual void SetupPanel(ActionBase actionBase)
    {
        CurrentAction = actionBase;
        if (actionIcon is not null)
            actionIcon.sprite = actionBase.CommandInfo.Icon;
    }

    /// <summary>
    /// 关闭当前面板。
    /// </summary>
    public virtual void ClosePanel()
    {
        gameObject.SetActive(false);
    }


    /// <summary>
    /// 启用对象时注册事件或初始化状态。
    /// </summary>
    void OnEnable()
    {
        EventBus.Subscribe<GameModeChangeEvent>(this);
    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    void OnDisable()
    {
        EventBus.Unsubscribe<GameModeChangeEvent>(this);
    }


    /// <summary>
    /// 确认并执行当前面板行动。
    /// </summary>
    protected virtual void OnConfirm()
    {
        CurrentAction.Execute();
        ClosePanel();
    }
    /// <summary>
    /// 取消当前面板操作并关闭面板。
    /// </summary>
    public virtual void OnCancel()
    {
        GameModeManager.Instance.RequestChangeMode(GameMode.Explore);
        ClosePanel();
    }

    /// <summary>
    /// 响应事件总线分发的事件。
    /// </summary>
    /// <param name="evt">事件数据</param>
    public void OnEvent(GameModeChangeEvent evt)
    {
        if (evt.newMode == GameMode.Explore)
            ClosePanel();
    }
    /// <summary>
    /// 设置面板默认选中的按钮。
    /// </summary>
    public void SetDefaultSelection()
    {
        FirstButton.Select();
        EventSystem.current.SetSelectedGameObject(FirstButton.gameObject);

        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);//强制刷新UI
    }

    public virtual bool HandleCancelInput()
    {
        return false;
    }
    /// <summary>
    /// 重新绑定按钮点击事件。
    /// </summary>
    /// <param name="button">按钮</param>
    /// <param name="action">按钮回调</param>
    protected void RebindButtons(Button button, UnityAction action)
    {
        if (button is null) return;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
    }

}


