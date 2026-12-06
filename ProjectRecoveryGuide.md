# 歧路旅人复刻项目 · 重启与模块地图

> 用途：长时间未开发后，用最短时间回忆工程结构、业务分层与 Battle 断点。
> 生成方式：基于当前工作区源码、场景与资产文件逐项核对，不含推测性功能。
> 统计口径：`Assets/Scripts` 下自研脚本共 **80** 个，第三方插件与美术资源不计入。

---

## 0. 30 分钟快速重启路线（先做这个，不要从第一行代码读起）

| 步骤 | 操作 | 预期结果 / 判断依据 |
|---|---|---|
| 1 | 用 Unity 6.3 打开工程，等待编译结束 | Console 无红色报错 |
| 2 | 打开 `Assets/Scenes/Persistent.unity` | Hierarchy 里应同时恢复 Persistent / Town01 / Battle01 三个场景 |
| 3 | 确认 Persistent 是场景列表中最上方（Active） | 菜单对象、UI、相机都在 Persistent 中 |
| 4 | 直接点 Play | 进入 Explore 模式，Town01 中的角色出现 |
| 5 | 控制角色走到 `Boss1` 旁边，按确认键 | 出现头顶行动图标 → 打开交互菜单 |
| 6 | 选择「挑战」并确认 | 黑屏/擦除过渡后加载 `Battle01`，队伍从屏幕外走入 |
| 7 | 观察战斗 | 会停在"选择命令 → 选目标"之后，**不会真正结算伤害** |

> 关键认知：这个项目**不是从空场景开始跑的**。`Persistent` 承载全部单例管理器与 UI，`Town01` / `Battle01` 是 Addressables 附加加载的玩法场景。单独打开 `Battle01` 点 Play 不会得到完整流程。

### 上次编辑器状态（`Library/LastSceneManagerSetup.txt`）

```
Persistent  : isLoaded=1, isActive=1
Town01      : isLoaded=1, isActive=0
Battle01    : isLoaded=1, isActive=0
```

---

## 1. 工程分层（一句话架构）

| 层 | 目录 | 职责 |
|---|---|---|
| 框架层 | `Assets/Scripts/SFrameWork` | 事件总线、单例基类、事件接口，项目内所有模块的通信底座 |
| 游戏通用层 | `Assets/Scripts/Game` | 角色数据、队伍、背包、路径行动、交互、输入、相机、场景切换 |
| 玩家层 | `Assets/Scripts/Player` | 探索场景中的移动与触发器交互 |
| 战斗层 | `Assets/Scripts/Battle` | 战斗数据模型、状态机、战场生成、战斗服务 |
| UI 层 | `Assets/Scripts/UI` | 战斗 HUD/命令、探索交互面板、背包、商店、装备 |
| 公共定义 | `Assets/Scripts/Utillity` | 全局枚举、global using |

### 脚本数量统计

| 模块 | 脚本数 | 说明 |
|---|---:|---|
| `Battle` | 17 | 最后开发的部分，状态机 + 数据模型 + 战场 |
| `Game` | 30 | 角色 / 队伍 / 背包 / 路径行动 / 场景 / 输入 |
| `UI` | 25 | 战斗 UI + 探索 UI + 装备 / 商店 / 背包 |
| `SFrameWork` | 4 | 事件总线 + 单例 |
| `Player` | 2 | 移动 + 交互触发 |
| `Utillity` | 2 | 枚举 + 全局 using |
| **合计** | **80** | 不含第三方插件 |

---

## 2. 模块总览（按业务）

| 业务模块 | 职责 | 核心脚本 | 完成度 |
|---|---|---|---|
| 事件与单例框架 | 模块间解耦通信、全局访问点 | `EventBus`、`Singleton<T>` | 可用 |
| 游戏模式 | Explore / InteractionMenu / Battle / Pause 四态切换 | `GameModeManager`、`GameModeEvent` | 可用，但 Battle 中禁止切出 |
| 输入 | 按模式切换 Player / UI ActionMap | `InputSystemController` | 可用 |
| 场景切换 | 淡入淡出 + Addressables 附加加载/卸载 | `SceneLoadManager`、`FadeController` | 可用，落点定位仍是 TODO |
| 角色数据 | ScriptableObject 定义 + 运行时数据 + 等级成长 + 装备加成 | `CharacterDefinitionSO`、`AllyDefinitionSO`、`CharacterRuntimeData` | 可用 |
| 队伍 | 初始队伍、招募、场景跟随者 | `PartyManager`、`PartyFieldController`、`FieldFollower` | 可用 |
| 背包 / 物品 | 增删查、货币、装备/消耗品定义 | `InventoryManager`、`ItemDefinitionSO` 等 | 可用 |
| 路径行动 | NPC 身上可组合的行动（打听/挑战/招募/商店/偷窃） | `ActionBase` + 5 个子类 | 框架可用，各行动深度不一 |
| 交互 | 触发器靠近 NPC → 收集可用行动 → 头顶图标/菜单 | `InteractionBase`、`PlayerInteraction` | 可用 |
| 探索 UI | 界面根节点切换、全局菜单/取消、面板注册 | `UIManager`、`InteractionUIController`、`PanelController` | 可用 |
| 装备 UI | 角色页签、槽位、候选列表、属性对比 | `EquipmentPanelController`、`EquipmentService` | 可用 |
| 商店 / 偷窃 UI | 买卖、偷窃列表 | `ShopPanelController`、`StealPanelController` | 可用 |
| **战斗** | 入场布阵、回合输入、目标选择、动作执行 | `BattleService`、`BattleController`、6 个 State | **骨架完成，结算未完成** |

---

## 3. Battle 业务链路（重点回忆）

### 3.1 完整调用链

```
Town01 玩家靠近 Boss1
  │
  ▼ PlayerInteraction.OnTriggerEnter
InteractionBase.OnFocus(ally)
  │  缓存 NPC 身上的 ActionBase，按职业过滤并排序
  ▼ 按确认键
InteractionBase.Interact() → InteractionMenuRequestEvent
  │
  ▼ InteractionUIController 生成菜单按钮
选择「挑战」→ InteractionBase.ExecuteCommandFromUI
  │
  ▼ ChanllengeAction.TriggerAction
PanelRequestEvent → UIManager 打开 ChanllengePanel
  │
  ▼ 面板确认 → ChanllengeAction.Execute
BattleService.StartBattleFromAction(this)
  │ 1. 复制 PartyManager.PartyMembers 作为我方
  │ 2. 把 npcTeamMembers 包装成敌方 CharacterRuntimeData
  │ 3. 生成 BattleStartPayload 存入 _pendingPayload
  ▼ 4. SceneLoadManager.RequestLoad(Battle01, Battle 模式)
GameModeManager.AppleMode(Battle) → GameModeChangeEvent
  │
  ▼ BattleController.OnEvent
StartBattleIfReady → ConsumeStartPayload
  │
  ▼ BattleLoopRoutine（协程驱动状态机）
BattleSetupState → SelectNextEntityState → PlayInputState
                                            │
                              ┌─────────────┴─────────────┐
                              ▼                           ▼
                    TargetSelectionState          PreformActionState
                       （攻击时选目标）              （当前仅 StopBattle）
```

### 3.2 状态机逐个说明

| 状态 | 文件 | 进入时做什么 | 退出去哪 | 当前状态 |
|---|---|---|---|---|
| `BattleSetupState` | `Core/FSM/BattleSetupState.cs` | 生成双方单位、创建 `BattleEntity`、友军从场外走入、发布 `BattleStartEvent` | `SelectNextEntityState` | 可用 |
| `SelectNextEntityState` | `Core/FSM/SelectNextEntityState.cs` | 找第一个存活玩家并设为 `CurrentEntity` | `PlayInputState` | **只处理玩家；找到空值会 NRE** |
| `PlayInputState` | `Core/FSM/PlayInputState.cs` | 当前单位走到 Action Position，打开命令 UI，等待回调 | 攻击→选目标；防御→执行 | 只接了攻击/防御 |
| `TargetSelectionState` | `Core/FSM/TargetSeclectionState.cs` | 收集合法目标、左右切换、光标高亮 | `PreformActionState` | 可用（单目标） |
| `PreformActionState` | `Core/FSM/PreformActionState.cs` | 本应结算动作 | 直接 `StopBattle()` | **TODO：没有伤害、动画、死亡、回合推进** |
| `BattleState` | `Core/FSM/BattleState.cs` | 抽象基类：`Enter/Execute/Exit` 协程 | — | 模板方法基类 |

### 3.3 关键数据模型

| 类型 | 作用 |
|---|---|
| `BattleStartPayload` | 战斗启动包：`Allies` / `Enemies` / `Formation`，由 `BattleService` 生产、`BattleController` 消费一次 |
| `BattleEntity` | 运行时战斗单位：连接 `CharacterRuntimeData`（数值）与 `BattleUnit`（表现），提供 `IsAlive`、`Stats` |
| `BattleUnit` | 场景表现层：Animator、SpriteRenderer、目标光标、移动协程、HP 动画参数 |
| `BattleCommandRequest` | 一条待执行指令：`CommandType` + `Target` |
| `BattleTargetRequest` | 目标请求：`TargetType` + 目标 EntityID |
| `BattleTargeting` | 静态工具：收集合法目标、根据选择构建目标请求 |
| `BattleFieldLayout` | 场景站位点：我方上下端点、敌方上下端点、Boss 点、Action 点、入场点 |
| `BattleFieldManager` | 按数量生成 `BattleUnit`，记录每个单位的 Home 位置 |

### 3.4 战斗 UI 与输入配合

| 环节 | 代码 | 说明 |
|---|---|---|
| 命令面板 | `BattleCommandUI.RequestInput(entity, callback)` | 显示 5 个按钮，点击后关闭面板并回调 |
| 输入映射 | `InputSystemController` | `GameMode.Battle` → `ActiveMap.UI`，因此读 `Navigate / Submit / Cancel` |
| 目标光标 | `BattleController.SetSelectedTarget` | 遍历所有单位，仅目标显示光标 |
| HUD | `BattleHUDController` | 收到 `BattleStartEvent` 显示 CTB/血条；任意模式变化先隐藏 |
| UI 根切换 | `UIManager.ApplyUIRootMode` | Battle 时隐藏 FieldUI，显示 BattleUI |

### 3.5 当前战斗断点清单（必须知道，否则会误以为工程坏了）

1. **动作不结算**：`PreformActionState.Execute()` 只有 `StopBattle()`，没有伤害、动画、死亡处理。
2. **没有敌方回合**：`SelectNextEntityState` 只处理 `IsPlayer`，敌方分支为空。
3. **Battle 中无法切出**：`GameModeManager.CanSwitchMode()` 只要当前是 Battle 就返回 `false`，所以不能靠切模式回城。
4. **回城引用未使用**：`BattleService._returnSceneAfterBattle` 已保存但没有任何地方消费。
5. **命令按钮只接了两个**：`PlayInputState.OnCommandSelected` 只处理 `Attack` 和 `Defend`；点技能/道具/逃跑不会回调，状态会一直等待。
6. **重复战斗会残留单位**：`BattleFieldManager.ClearAllUnits()` 中 `_spawnedAllyUnits.Clear()` 被注释，第二次开战会保留旧引用。
7. **随机目标/全体验证不足**：`BattleTargeting` 已支持全体类型，但 `TargetSelectionState` 只做单目标循环。

---

## 4. 文件树（按业务分组，逐文件职责）

### 4.1 Battle（17 个文件）

```
Assets/Scripts/Battle/
├── Core/
│   ├── FSM/                                # 战斗状态机（模板方法 + 协程）
│   │   ├── BattleState.cs                  # 状态基类：Enter / Execute / Exit
│   │   ├── BattleSetupState.cs             # 入场布阵、创建实体、发 BattleStartEvent
│   │   ├── SelectNextEntityState.cs        # 选择下一个行动者（目前仅玩家）
│   │   ├── PlayInputState.cs               # 命令输入、移动到 Action 位、分支到选目标/执行
│   │   ├── TargetSeclectionState.cs        # 目标收集、左右切换、光标、确认
│   │   └── PreformActionState.cs           # 动作执行占位（TODO：真正结算）
│   ├── Models/                             # 战斗数据对象
│   │   ├── BattleEntity.cs                 # 运行时战斗单位（数据 + 表现绑定）
│   │   ├── BattleCommandRequest.cs         # 指令请求（攻击/防御工厂方法）
│   │   └── BattleTargetRequest.cs          # 目标请求（单体/全体/自己）
│   └── Systems/
│       └── BattleTargeting.cs              # 目标筛选与请求构建
├── Event/
│   └── BattleEvent.cs                      # BattleStartEvent（HUD 显示信号）
└── Runtime/
    ├── Components/
    │   ├── BattleController.cs             # 战斗总控：事件入口、状态机循环、目标高亮
    │   ├── BattleFieldManager.cs           # 生成/清理 BattleUnit、记录站位
    │   ├── BattleFieldLayout.cs            # 线性与 Boss 三角站位算法
    │   └── BattleUnit.cs                   # 单位表现：动画、光标、移动、HP 参数
    └── Service/
        ├── BattleService.cs                # 战斗数据准备、Payload 缓存、触发场景加载
        └── BattleStartPayload.cs           # 启动包（我方/敌方/阵型）
```

### 4.2 Game / Character（6 个文件）

```
Assets/Scripts/Game/Character/
├── CharacterDefinitionSO.cs     # 角色静态定义基类：ID/Name/Portrait/BaseStats/动画控制器
├── AllyDefinitionSO.cs          # 我方角色：职业、成长档位、可装备武器、初始装备
├── EnemyDefinitionSO.cs         # 敌方角色定义（当前仅继承，无额外字段）
├── CharacterIdentity.cs         # GameObject 与定义资产的“身份证”组件
├── CharacterRuntimeData.cs      # 运行时数据：等级/HP/MP/BP/装备/属性合计/战力评估
└── GlobalGrowthConfigSO.cs      # S~D 五档成长曲线（AnimationCurve）
```

### 4.3 Game / Party（3 个文件）

```
Assets/Scripts/Game/Party/
├── PartyManager.cs              # 队伍单例：初始成员、招募、战斗时隐藏/恢复场景角色
├── PartyFieldController.cs      # 追随者生成、队长轨迹采样、按距离跟随
└── FieldFollower.cs             # 单个跟随者：CharacterController 移动 + 动画参数 + 重力
```

### 4.4 Game / Inventory（5 个文件）

```
Assets/Scripts/Game/Inventory/
├── InventoryManager.cs          # 背包单例：增删查、货币、InventoryItem 结构
├── ItemDefinitionSO.cs          # 物品基类：名称/描述/类型/图标键/买价/卖价/堆叠
├── EquipmentItemSO.cs           # 装备：分类、武器类型、属性加成
├── ConsumableItemSO.cs          # 消耗品：恢复量
└── ItemIconSetSO.cs             # 图标键 → Sprite 映射
```

### 4.5 Game / Path Action（6 个文件）

```
Assets/Scripts/Game/Path Action/
├── ActionBase.cs                # 行动基类：职业匹配、CanShow/CanExecute/TriggerAction/Execute
├── ChanllengeAction.cs          # 挑战：评估难度、带敌人队伍与战斗场景引用、触发战斗
├── InquireAction.cs             # 打听：多条消息数据、随机选取
├── RecruitAction.cs             # 招募：加入队伍并隐藏场景 NPC
├── ShopAction.cs                # 商店：买/卖交易
└── StealAction.cs               # 偷窃：按稀有度权重随机成功
```

### 4.6 Game / Interaction 与 Player（4 个文件）

```
Assets/Scripts/Game/Interaction/
├── InteractionBase.cs           # 交互容器：缓存 ActionBase、职业过滤、排序、发布 UI 事件
└── InteractionEvent.cs          # InteractionChangedEvent / InteractionMenuRequestEvent

Assets/Scripts/Player/
├── PlayerController.cs          # 探索移动：输入 → CharacterController + 重力 + 动画
└── PlayerInteraction.cs         # 触发器：进入/离开交互范围、确认键触发 Interact
```

### 4.7 Game / 场景、相机、输入、模式（9 个文件）

```
Assets/Scripts/Game/
├── SceneTransition/
│   ├── SceneLoadManager.cs      # Addressables 加载/卸载 + 淡入淡出流程
│   ├── SceneLoadRequest.cs      # 加载请求：场景、淡入风格、目标模式、落点 ID
│   ├── SceneLoadCompleteEvent.cs# 场景加载完成事件
│   └── FadeController.cs        # 全屏 PanelFade / WipeMask 两种过渡
├── Camera/
│   └── CameraModeController.cs  # Explore / Battle 相机切换
├── Input/
│   └── InputSystemController.cs # ActionMap 切换 + 移动/确认/UI 导航/提交/取消
└── Game Mode/
    ├── GameModeManager.cs       # 当前模式 + 切换限制 + 发布 GameModeChangeEvent
    └── GameModeEvent.cs         # 模式变化事件
```

### 4.8 UI（25 个文件）

```
Assets/Scripts/UI/
├── UIManager.cs                     # FieldUI/BattleUI 根切换、面板注册、全局菜单/取消
├── PanelEvent.cs                    # PanelRequestEvent（ActionBase → 面板）
├── BattleUI/
│   ├── BattleCommandUI.cs           # 5 个命令按钮，回调 BattleCommandType
│   └── BattleHUDController.cs       # CTB 与血条显隐
├── Field Panel/
│   ├── PanelController.cs           # 面板基类：Setup/Close/确认/取消/默认选中
│   ├── InteractionUIController.cs   # 头顶图标 + 行动菜单（对象池）
│   ├── ActionMenuButton.cs          # 单个行动按钮
│   ├── ChanllengePanelController.cs # 挑战面板（难度/阵容）
│   ├── InquirePanelController.cs    # 打听面板
│   ├── RecruitPanelController.cs    # 招募面板
│   ├── ItemPanelController.cs       # 道具面板
│   └── StealPanelController.cs      # 偷窃面板
├── Inventory/
│   ├── ItemButton.cs                # 物品按钮基类（图标/数量/选中态）
│   └── StealItemButton.cs           # 偷窃物品按钮
├── Shop/
│   ├── ShopPanelController.cs       # 商店面板（买/卖）
│   └── ShopItemButton.cs            # 商店物品按钮
└── Equipment/
    ├── MainPanelController.cs       # 主菜单：道具 / 装备入口、货币显示
    ├── EquipmentPanelController.cs  # 装备主面板：角色页签、槽位、候选联动
    ├── EquipmentService.cs          # 候选筛选、可支配数量、预览属性计算
    ├── EquipmentCandidatePanelController.cs # 候选装备列表
    ├── EquipmentCandidateButton.cs  # 候选装备按钮
    ├── EquipmentCharacterTabButton.cs# 角色页签
    ├── EquipmentSlotButton.cs       # 装备槽位
    ├── EquipmentStatCompareRow.cs   # 单行属性对比
    └── EquipmemtStatPreview.cs      # 属性预览整体刷新
```

### 4.9 SFrameWork 与 Utillity（6 个文件）

```
Assets/Scripts/SFrameWork/
├── Event/
│   ├── EventBus.cs              # Dictionary<Type, List<object>> 订阅/退订/发布（快照遍历）
│   ├── IEvent.cs                # 事件标记接口
│   └── IEventReceiver.cs        # OnEvent(TEvent) 约束
└── Singleton/
    └── Singleton.cs             # MonoBehaviour 单例基类（重复实例自毁）

Assets/Scripts/Utillity/
├── Enum.cs                      # GameMode/Job/Item/Equip/Battle 等全部枚举
└── globalUsing.cs               # global using UnityEngine / System / Generic
```

---

## 5. 场景、资产与构建入口

### 5.1 场景职责

| 场景 | 地址名 | 内容 |
|---|---|---|
| `Persistent` | `Persistent` | 全部管理器单例（GameMode / BattleService / Party / Inventory / BattleController / SceneLoadManager）、主相机与战斗相机、Fade Canvas、Field UI、Battle UI、EventSystem |
| `Town01` | `Town01` | 探索玩法场景：Terrain、Baker_house、Shop_door、Sign、Leon / Zane / Boss1 等 NPC |
| `Battle01` | `Battle01` | 战斗专用场景：BattleFieldLayout、我方上下站位、敌方上下站位、Boss 位、Action Position、Init Position、Terrain、平行光 |

> 三个场景都登记在 Addressables 的 `Scene` 组中；`ProjectSettings/EditorBuildSettings.asset` 里只有 Persistent / Town01 且都是 disabled，实际加载以 Addressables 为准。

### 5.2 数据资产（`Assets/Game Data`）

| 路径 | 内容 |
|---|---|
| `Character/Ally/Leon.asset`、`Lyra.asset`、`Zane.asset` | 三名可玩角色定义 |
| `Character/Enemy/克总.asset` | 敌人定义 |
| `Character/Npc/Boss1.asset` | 挑战 NPC 定义 |
| `Character/Growth Config/GlobalGrowthConfigSO.asset` | 全局成长曲线 |
| `Items/Consumable/Sp药水.asset`、`恢复药水.asset` | 消耗品 |
| `Items/Equipment/帽子1 / 法杖1 / 法杖2 / 短剑 / 绿色的帽子` | 装备 |
| `Inventory/Item Icon Set SO.asset` | 图标映射 |

### 5.3 关键预制体

| 路径 | 用途 |
|---|---|
| `Assets/Prefabs/Character/BattleUnit.prefab` | 战斗单位（被 `BattleFieldManager` 实例化） |
| `Assets/Prefabs/Character/Follower.prefab` | 探索队伍跟随者 |
| `Assets/Prefabs/UI/Field/*` | 头顶行动图标、行动菜单按钮、各类物品按钮、确认弹窗 |

---

## 6. 当前完成度与待办（按优先级）

### P0：让战斗真正“跑完一回合”

| 问题 | 位置 | 建议 |
|---|---|---|
| 动作无结算 | `PreformActionState.Execute()` | 根据 `CurrentCommand` 计算伤害、调用 `RuntimeData.ModifyHP`、刷新 `BattleUnit.UpdateVisuals()` |
| 无敌方回合 | `SelectNextEntityState.Execute()` | 按速度/CTB 选下一个实体；敌方走简单 AI → 复用 `PreformActionState` |
| 无胜负判定 | 状态机缺失 | 新增 `CheckBattleEndState` 或结算后插入判断，全员 HP ≤ 0 时结束 |
| 战斗无法退出 | `GameModeManager.CanSwitchMode()` | Battle 结束后允许切回 Explore，并消费 `_returnSceneAfterBattle` |
| 命令按钮无响应 | `PlayInputState.OnCommandSelected()` | 补齐 Skill / Item / Escape 或暂时隐藏按钮 |

### P1：稳定性

| 问题 | 位置 |
|---|---|
| 二次战斗残留我方单位引用 | `BattleFieldManager.ClearAllUnits()` 中恢复 `_spawnedAllyUnits.Clear()` |
| `SelectNextEntityState` 可能对 null 调 `.IsPlayer` | 找到实体后先判空，再决定是否继续 |
| 攻击目标为空仍进入执行 | `TargetSelectionState` 已做空列表保护，但 `TryConfirmSelection` 需确保索引有效 |
| 死亡动画未实现 | `BattleUnit.UpdateVisuals()` 的 TODO |
| 场景落点定位未实现 | `SceneLoadManager` 中两处 TODO（恢复队伍/相机位置） |

### P2：补全玩法

- CTB（`CTB root` 已在 HUD 中占位）与 BP 系统（`CurrentBP` 已有字段，`ResetBattleBP()` 已接入）。
- 技能/道具/逃跑三类指令。
- 多目标（`TargetType.AllEnemies / AllAllies` 已有枚举与收集逻辑）。
- 战斗结果界面与经验/掉落。

---

## 7. 建议的重新启动开发顺序（最小闭环）

> 目标：不是一次补完所有系统，而是先让「攻击 → 扣血 → 敌人行动 → 胜负 → 回城」闭环成立。

1. **打开并跑通现状**：按第 0 节走一遍，确认能进战斗并看到命令 UI。
2. **实现一次攻击结算**：只改 `PreformActionState`，用 `CurrentEntity` 和 `CurrentCommand.Target.TargetEntityID` 找目标，扣固定/属性伤害，刷新血条。
3. **实现最简单的行动者轮转**：在 `SelectNextEntityState` 里维护一个行动索引，玩家和敌人交替；敌人用「普攻当前玩家」。
4. **加入结束判定**：一方全灭时发布事件、停止状态机。
5. **补回城**：让 `BattleService` 在战斗结束后使用 `_returnSceneAfterBattle` 调用 `SceneLoadManager.RequestLoad(..., GameMode.Explore)`，并放开 `CanSwitchMode` 的 Battle 限制。
6. **最后才扩展 CTB / BP / 技能**。

---

## 8. 调试速查

| 场景 | 操作 |
|---|---|
| 想直接看战斗场景布局 | 打开 `Battle01`，查看 `BattleFieldLayout` 下各站位点 |
| 想知道为什么没进战斗 | 看 Console：`Game mode is not battle` / `No pending payload` |
| 想知道交互菜单为什么空 | `InteractionBase.RebuildCommands()` 会打印每个可见命令名 |
| 想换初始角色 | `Persistent` 中 `Party Manager` 的 `PlayerDefinition` |
| 想换挑战敌人 | `Town01` 中 `Boss1` 的 `ChanllengeAction.npcTeamMembers` 与 `BattleSceneReference` |
| 输入没反应 | 检查 `GameModeManager.CurrentGameMode` 与 `InputSystemController` 的 ActiveMap 是否匹配 |

### 常用按键（由 `CharacterInputActions` 决定）

- 移动：Player Map `Move`
- 确认：Player Map `Confirm`
- 菜单：UI/Player `Menu`
- UI 导航 / 提交 / 取消：UI Map `Navigate` / `Submit` / `Cancel`

---

## 9. 命名与历史遗留（读代码时别被绕晕）

| 项 | 现状 | 说明 |
|---|---|---|
| `TargetSeclectionState.cs` | 文件名拼写错误 | 类名是正确的 `TargetSelectionState` |
| `PreformActionState` | 应为 `Perform` | 类名与文件名一致，暂未重命名 |
| `ChanllengeAction` | 应为 `Challenge` | 路径行动与面板均使用该拼写 |
| `EquipmemtStatPreview` | 应为 `Equipment` | 文件名拼写错误 |
| `BulidPreviewTotalStats` | 应为 `Build` | `EquipmentService` 方法名 |
| 命名空间 | 不统一 | `Battle.Core.Models`、`Game.SceneTransition` 有 namespace；多数脚本在全局命名空间 |
| 开发记录 | 只有 `v0.0.3`、`v0.0.4` | Battle 阶段尚未写 changelog |

---

## 10. 一页纸记忆卡

```
入口：Persistent（常驻） + Town01（探索） + Battle01（战斗）
模式：Explore ⇄ InteractionMenu ⇄ Battle / Pause
战斗触发：Boss1 的 ChanllengeAction → BattleService → Addressables 加载 Battle01
战斗核心：BattleController 协程驱动 6 个 State
已打通：布阵 → 选人 → 命令 → 选目标
未打通：结算 → 敌方回合 → 胜负 → 回城
下一步：先改 PreformActionState，再改 SelectNextEntityState
```
