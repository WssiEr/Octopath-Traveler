/*
 * 文件名：RecruitAction.cs
 * 业务说明：处理路径行动相关业务和执行入口。
 */

using SFrameWork.Event;
using UnityEngine;

public class RecruitAction : ActionBase
{
    public CharacterDefinitionSO CurrentCharacter { get; private set; }

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        CurrentCharacter = GetComponent<CharacterIdentity>().CharacterDefinition;
    }

    /// <summary>
    /// 触发路径行动。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public override void TriggerAction(AllyDefinitionSO interactor)
    {
        EventBus.Publish(new PanelRequestEvent(this));
    }

    /// <summary>
    /// 执行路径行动的具体效果。
    /// </summary>
    /// <param name="context">执行上下文</param>
    public override void Execute(object context = null)
    {
        PartyManager.Instance.RecruitMember(CurrentCharacter);
        HideSceneNPC();
    }

    /// <summary>
    /// 隐藏已被招募的场景 NPC。
    /// </summary>
    private void HideSceneNPC()
    {
        this.gameObject.SetActive(false);
    }
}
