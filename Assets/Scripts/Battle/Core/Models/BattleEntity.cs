using UnityEngine;

/// <summary>
/// 战斗实体模型类 - 封装单个角色的完整数据（玩家或敌人）
/// </summary>
/// <remarks>
/// 设计思想：
/// 1. 作为 Model-View 分离的中间层，连接数据 (RuntimeData) 与视图 (BattleUnit)
/// 2. 提供只读属性保护数据安全，防止外部随意修改核心数据
/// 3. 通过派生属性简化常用数据的获取（如生命值、战斗力等）
/// 
/// 职责分工：
/// - RuntimeData: 存储原始数据（HP、状态、装备等）
/// - Unit: 关联 GameObject 上的 BattleUnit 组件（负责渲染、动画等）
/// - DefinitionSo: 从脚本中读取角色配置（初始属性、技能等）
/// </remarks>
public class BattleEntity
{
    /// <summary>
    /// 角色的运行时数据 - 包含 HP、状态、 buff 等动态变化的信息
    /// </summary>
    public CharacterRuntimeData RuntimeData { get; }

    /// <summary>
    /// 角色定义资源 - 从 CharacterDefinitionSO 读取的角色基础配置
    /// </summary>
    public CharacterDefinitionSO DefinitionSo => RuntimeData.Definition;

    /// <summary>
    /// 对应的 BattleUnit 组件引用 - 用于操作 GameObject（移动、播放动画等）
    /// </summary>
    public BattleUnit Unit { get; }

    /// <summary>
    /// 实体唯一标识符 - 用于快速查找和区分不同单位
    /// </summary>
    public string ID { get; }

    /// <summary>
    /// 阵营标识 - 判断是玩家还是敌人
    /// </summary>
    public bool IsPlayer { get; }

    /// <summary>
    /// 存活状态检查 - 根据当前 HP 判断是否还活着
    /// </summary>
    public bool IsAlive => RuntimeData.CurrentHP > 0;

    /// <summary>
    /// 当前生命值 - 快捷访问，避免重复调用 RuntimeData
    /// </summary>
    public int CurrentHp => RuntimeData.CurrentHP;

    /// <summary>
    /// 综合战力计算 - 从 RuntimeData 聚合所有 buff 后的最终属性
    /// </summary>
    public StatBlock Stats => RuntimeData.GetTotalStats();

    /// <summary>
    /// 构造函数 - 创建战斗实体实例
    /// </summary>
    /// <param name="runtimeData">运行时数据，存储战斗中的动态信息</param>
    /// <param name="unit">战斗单元引用，关联游戏对象</param>
    /// <param name="id">唯一标识符，可用于团队内部查找</param>
    /// <param name="isPlayer">阵营标识，true 为玩家，false 为敌人</param>
    public BattleEntity(CharacterRuntimeData runtimeData, BattleUnit unit, string id, bool isPlayer)
    {
        RuntimeData = runtimeData;
        Unit = unit;
        ID = id;
        IsPlayer = isPlayer;
    }
}