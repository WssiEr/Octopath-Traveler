/*
 * 文件名：EventBus.cs
 * 功能描述：
 *   - 提供全局事件总线，用于模块之间的事件订阅、取消订阅和发布
 *   - 通过事件类型维护接收者列表，实现系统间解耦通信
 *
 * 备注：
 *   - 该类为静态工具类，不需要挂载到 GameObject
 *   - 事件接收者需要实现 IEventReceiver<TEvent> 接口
 */

namespace SFrameWork.Event;

public static class EventBus
{
    private static readonly Dictionary<Type, List<object>> EventDict = new();

    public static void Subscribe<TEvent>(IEventReceiver<TEvent> receiver) where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (!EventDict.TryGetValue(eventType, out var receivers))
        {
            receivers = new List<object>();
            EventDict[eventType] = receivers;
        }
        if (!receivers.Contains(receiver))
        {
            receivers.Add(receiver);
        }
    }
    public static void Unsubscribe<TEvent>(IEventReceiver<TEvent> receiver) where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (EventDict.TryGetValue(eventType, out var receivers))
        {
            receivers.Remove(receiver);

            if (receivers.Count == 0)
            {
                EventDict.Remove(eventType);
            }
        }
    }

    public static void Publish<TEvent>(TEvent evt) where TEvent : IEvent
    {
        Type eventType = typeof(TEvent);

        if (EventDict.TryGetValue(eventType, out var receivers))
        {
            var snapshot = receivers.ToArray();

            foreach (var receiver in snapshot)
            {
                ((IEventReceiver<TEvent>)receiver).OnEvent(evt);
            }
        }
    }
}