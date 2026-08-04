/*
 * 文件名：GameModeEvent.cs
 * 功能描述：
 *   - 定义游戏模式切换事件
 *   - 用于通知输入、相机、UI等系统当前游戏模式发生变化
 *
 * 备注：
 *   - 事件数据只保存切换后的新模式
 *   - 通过 EventBus 发布和分发
 */

using SFrameWork.Event;
public readonly struct GameModeChangeEvent : IEvent
{
    public readonly GameMode newMode;// newMode 字段

    /// <summary>
    /// 创建游戏模式切换事件。
    /// </summary>
    /// <param name="newMode">新游戏模式</param>
    public GameModeChangeEvent(GameMode newMode)
    {
        this.newMode = newMode;
    }
}
