/*
 * 文件名：ActionBase.cs
 * 功能描述：
 *   - 定义路径行动的通用基础逻辑
 *   - 提供显示条件、执行条件、触发入口和职业匹配判断
 *
 * 备注：
 *   - 具体路径行动可继承该类并重写 CanShow、CanExecute、Execute 等方法
 *   - ActionCommandInfo 用于向UI提供按钮文本、图标和排序信息
 */

public class ActionBase : MonoBehaviour
{
    public PlayerJob MatchJob = PlayerJob.Any;

    public ActionCommandInfo CommandInfo;

    /// <summary>
    /// 判断当前行动是否可以显示。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    /// <returns>判断结果</returns>
    public virtual bool CanShow(AllyDefinitionSO interactor)
    {
        return IsJobMatch(interactor);
    }

    /// <summary>
    /// 判断当前行动是否可以执行。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    /// <returns>判断结果</returns>
    public virtual bool CanExecute(AllyDefinitionSO interactor)
    {
        return true;
    }

    /// <summary>
    /// 触发路径行动。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    public virtual void TriggerAction(AllyDefinitionSO interactor)
    {
        //TODO: 触发逻辑 如果触发就重写这个逻辑

        Execute(interactor);
    }

    /// <summary>
    /// 执行路径行动的具体效果。
    /// </summary>
    /// <param name="context">执行上下文</param>
    public virtual void Execute(object context = null)
    {

    }
    /// <summary>
    /// 判断交互角色职业是否满足行动要求。
    /// </summary>
    /// <param name="interactor">交互角色</param>
    /// <returns>判断结果</returns>
    public virtual bool IsJobMatch(AllyDefinitionSO interactor)
    {
        if (MatchJob == PlayerJob.Any) return true;
        return interactor.Job == MatchJob;

    }


}

[Serializable]
public struct ActionCommandInfo
{
    public string DisplayName;// DisplayName 字段

    public Sprite Icon;// Icon 字段

    public int Order;// Order 字段
}