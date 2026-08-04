/*
 * 文件名：PlayerInteraction.cs
 * 功能描述：
 *   - 处理玩家与场景交互对象之间的触发检测
 *   - 在进入、离开交互范围时通知目标对象，并在确认键按下时执行交互
 *
 * 备注：
 *   - 依赖 CharacterIdentity 提供当前玩家角色定义
 *   - 当前交互者会被转换为 AllyDefinitionSO 传入交互系统
 */

public class PlayerInteraction : MonoBehaviour
{
    private CharacterIdentity _characterIdentity;
    private InteractionBase _target;

    /// <summary>
    /// 初始化组件引用和运行时数据。
    /// </summary>
    void Awake()
    {
        _characterIdentity = GetComponent<CharacterIdentity>();
    }

    /// <summary>
    /// 每帧处理当前对象的业务逻辑。
    /// </summary>
    void Update()
    {
        if (_target is null || _target.CacheCommandInfo.Count == 0) return;
        var input = InputSystemController.Instance;

        if (input is null) return;
        if (input.GetPlayerConfirmPressed() && _target is not null)
        {
            _target.Interact(_characterIdentity.CharacterDefinition as AllyDefinitionSO);
        }
    }
    /// <summary>
    /// 进入交互触发范围时记录当前交互目标。
    /// </summary>
    /// <param name="other">触发碰撞体</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out InteractionBase interactionbase))
        {
            _target = interactionbase;
            interactionbase.OnFocus(_characterIdentity.CharacterDefinition as AllyDefinitionSO);
        }
    }

    /// <summary>
    /// 离开交互触发范围时清理当前交互目标。
    /// </summary>
    /// <param name="other">触发碰撞体</param>
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out InteractionBase interactionbase))
        {
            interactionbase.OnLoseFocus(_characterIdentity.CharacterDefinition as AllyDefinitionSO);
        }
        _target = null;
    }
}
