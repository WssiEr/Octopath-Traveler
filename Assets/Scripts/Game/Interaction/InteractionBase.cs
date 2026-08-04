/*
 * 文件名：InteractionBase.cs
 * 功能描述：
 *   - 作为场景可交互对象的基础组件
 *   - 负责缓存路径行动、判断可显示命令，并向UI发布交互状态事件
 *
 * 备注：
 *   - 通过挂载多个 ActionBase 组件组合不同交互行为
 *   - 当前交互命令会根据角色职业条件筛选并按 Order 排序
 */

using SFrameWork.Event;
using Unity.Collections;
using UnityEngine;

public class InteractionBase : MonoBehaviour
{
    [Header("Sign Trans")]
    public Transform HeadAnchor;
    private AllyDefinitionSO _currentInteractor;
    private ActionBase[] _actionCache;

    private readonly List<ActionCommandInfo> _cacheCommandInfo = new(8);
    private readonly List<VisibleActionEntry> _visibleActionEntries = new(8);

    public IReadOnlyList<ActionCommandInfo> CacheCommandInfo => _cacheCommandInfo;

    private struct VisibleActionEntry
    {
        public ActionBase Action;// Action 字段
        public ActionCommandInfo CommandInfo;// CommandInfo 字段
    }
    #region 生命周期
    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        CacheActons();
        HeadAnchor = transform.GetChild(0);
    }

    /// <summary>
    /// 禁用对象时取消事件注册并清理状态。
    /// </summary>
    void OnDisable()
    {
        _currentInteractor = null;
        _cacheCommandInfo.Clear();
        _visibleActionEntries.Clear();
    }
    #endregion
    /// <summary>
    /// 触发当前交互目标的交互流程。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public virtual void Interact(AllyDefinitionSO interactor)
    {
        EventBus.Publish(new InteractionMenuRequestEvent(this));
    }

    /// <summary>
    /// 玩家进入交互范围时缓存可用行动。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public virtual void OnFocus(AllyDefinitionSO interactor)
    {
        CacheActons();
        _currentInteractor = interactor;
        Debug.Log(interactor.name + " " + interactor.Job);

        RebuildCommands();
        PublishEvent(true);
    }
    /// <summary>
    /// 玩家离开交互范围时清理交互状态。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public virtual void OnLoseFocus(AllyDefinitionSO interactor)
    {
        _currentInteractor = null;
        _cacheCommandInfo.Clear();
        Debug.Log("失去焦点");

        PublishEvent(false);
        HeadAnchor.gameObject.SetActive(true);
    }

    /// <summary>
    /// 缓存当前交互对象挂载的所有路径行动。
    /// </summary>
    private void CacheActons() => _actionCache = GetComponents<ActionBase>();

    /// <summary>
    /// 重新构建当前可显示的交互命令。
    /// </summary>
    private void RebuildCommands()
    {
        _cacheCommandInfo.Clear();
        _visibleActionEntries.Clear();
        for (int i = 0; i < _actionCache.Length; i++)
        {
            var action = _actionCache[i];

            //if (!action.CanShow(_currentInteractor))
            if (!CanAnyPartyMemberExecute(action))
                continue;
            _visibleActionEntries.Add(new VisibleActionEntry
            {
                Action = action,
                CommandInfo = action.CommandInfo
            });
        }

        if (_visibleActionEntries.Count > 1)
            _visibleActionEntries.Sort((a, b) => a.CommandInfo.Order.CompareTo(b.CommandInfo.Order));
        for (int i = 0; i < _visibleActionEntries.Count; i++)
        {
            _cacheCommandInfo.Add(_visibleActionEntries[i].CommandInfo);
            Debug.Log(_visibleActionEntries[i].CommandInfo.DisplayName);
        }

        if (_visibleActionEntries.Count > 0)
            HeadAnchor.gameObject.SetActive(false);
    }

    /// <summary>
    /// 判断队伍中是否有成员可执行行动。
    /// </summary>
    /// <param name="actionBase">行动数据</param>
    /// <returns>判断结果</returns>
    private bool CanAnyPartyMemberExecute(ActionBase actionBase)
    {
        var partyMembers = PartyManager.Instance.PartyMembers;
        if (partyMembers.Count > 0)
        {
            for (int i = 0; i < partyMembers.Count; i++)
            {
                var member = partyMembers[i];
                if (member.Definition == null)
                    continue;
                if (actionBase.CanShow(member.Definition as AllyDefinitionSO))
                    return true;
            }
            return false;
        }
        return false;
    }

    /// <summary>
    /// 发布交互范围变化事件。
    /// </summary>
    /// <param name="inRange">是否在交互范围内</param>
    private void PublishEvent(bool inRange)
    {
        EventBus.Publish(new InteractionChangedEvent(this, inRange));
    }

    #region UI 回调入口
    /// <summary>
    /// 执行 UI 菜单选择的交互命令。
    /// </summary>
    /// <param name="commandIndex">命令索引</param>
    /// <returns>判断结果</returns>
    public bool ExecuteCommandFromUI(int commandIndex)
    {
        if (commandIndex >= _visibleActionEntries.Count || commandIndex < 0)
            return false;

        var action = _visibleActionEntries[commandIndex].Action;
        if (!action.CanExecute(_currentInteractor))
            return false;

        action.TriggerAction(_currentInteractor);
        return true;

    }


    #endregion
}
