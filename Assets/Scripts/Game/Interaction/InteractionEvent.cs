/*
 * 文件名：InteractionEvent.cs
 * 功能描述：
 *   - 定义交互系统相关事件数据
 *   - 用于通知UI显示头顶行动图标或打开交互菜单
 *
 * 备注：
 *   - InteractionChangedEvent 表示玩家进入或离开交互范围
 *   - InteractionMenuRequestEvent 表示玩家请求打开当前目标的交互菜单
 */

using SFrameWork.Event;

public readonly struct InteractionChangedEvent : IEvent
{
    public readonly InteractionBase target;// target 字段

    public readonly bool inRange;// inRange 字段

    /// <summary>
    /// 创建交互范围变化事件。
    /// </summary>
    /// <param name="target">交互目标</param>
    /// <param name="inRange">是否在交互范围内</param>
    public InteractionChangedEvent(InteractionBase target, bool inRange)
    {
        this.target = target;
        this.inRange = inRange;
    }
}

public readonly struct InteractionMenuRequestEvent : IEvent
{
    public readonly InteractionBase target;// target 字段

    /// <summary>
    /// 创建交互菜单请求事件。
    /// </summary>
    /// <param name="target">交互目标</param>
    public InteractionMenuRequestEvent(InteractionBase target)
    {
        this.target = target;
    }

}
