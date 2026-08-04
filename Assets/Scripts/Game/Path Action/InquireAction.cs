/*
 * 文件名：InquireAction.cs
 * 功能描述：
 *   - 定义“打听消息”路径行动的数据结构
 *   - 保存可被打听的信息标题、人物名称、消息内容和图标覆盖配置
 *
 * 备注：
 *   - 当前主要完成数据承载，实际展示和执行逻辑可在后续版本扩展
 *   - 继承 ActionBase 后可复用路径行动的职业匹配和UI命令机制
 */

using SFrameWork.Event;
using UnityEngine;

public class InquireAction : ActionBase
{
    [Header("打听消息")]
    [SerializeField] private List<InquireActionData> inquireActionDatas = new();


    /// <summary>
    /// 随机选择一条打听消息。
    /// </summary>
    /// <returns>消息索引</returns>
    public int PickRandomMessageIndex() => UnityEngine.Random.Range(0, inquireActionDatas.Count);
    /// <summary>
    /// 根据索引获取打听消息数据。
    /// </summary>
    /// <param name="index">消息索引</param>
    /// <param name="inquireActionData">打听消息数据</param>
    public void GetInquireActionData(int index, out InquireActionData inquireActionData) => inquireActionData = inquireActionDatas[index];

    /// <summary>
    /// 触发路径行动。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public override void TriggerAction(AllyDefinitionSO interactor)
    {
        EventBus.Publish(new PanelRequestEvent(this));
    }
}

[System.Serializable]
public class InquireActionData
{
    [Header("消息显示信息")]
    public string title;

    public string personName;

    [TextArea(2, 6)]
    public string messages;

    public Sprite portraitOverride;
}

