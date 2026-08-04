/*
 * 文件名：IEventReceiver.cs
 * 功能描述：
 *   - 定义事件接收者接口
 *   - 约束订阅者必须实现对应事件类型的 OnEvent 回调
 *
 * 备注：
 *   - TEvent 必须实现 IEvent 接口
 *   - EventBus 发布事件时会调用该接口完成事件响应
 */

namespace SFrameWork.Event;

public interface IEventReceiver<TEvent> where TEvent : IEvent
{
    public void OnEvent(TEvent evt);
}
