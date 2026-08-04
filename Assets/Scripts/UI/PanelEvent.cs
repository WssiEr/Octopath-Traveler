/*
 * 文件名：PanelEvent.cs
 * 业务说明：定义事件数据或事件分发相关逻辑。
 */

using SFrameWork.Event;
using UnityEngine;

public readonly struct PanelRequestEvent : IEvent
{
    public readonly ActionBase actionBase;// actionBase 字段

    /// <summary>
    /// 创建面板请求事件。
    /// </summary>
    /// <param name="actionBase">行动数据</param>
    public PanelRequestEvent(ActionBase actionBase)
    {
        this.actionBase = actionBase;
    }
}
