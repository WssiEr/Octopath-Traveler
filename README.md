<div align="center">

# 🗺️ Octopath Traveler

一个用 **Unity 6** 重制的《歧路旅人》学习项目 —— 复刻「城镇探索 → 路径行动 → 回合制战斗」的核心玩法循环。

[![Unity](https://img.shields.io/badge/Unity-6.3-57b9d3?logo=unity&logoColor=white)](https://unity.com/)
[![Render](https://img.shields.io/badge/Render%20Pipeline-URP-7a6efc)]()
[![UI](https://img.shields.io/badge/UI-UI%20Toolkit-2196f3)]()
[![License](https://img.shields.io/badge/For-Learning%20Only-blue)]()

</div>

> ⚠️ **本项目仅用于学习交流。** 游戏内美术、音乐等资源版权归原作者 **Square Enix** 所有，请勿用于商业用途。

---

## 📖 简介

本项目尝试用现代 Unity 技术栈复刻《歧路旅人》的核心体验：在城镇中自由探索、与 NPC 触发「路径行动」，并进入经典的回合制指令战斗。代码按模块解耦，战斗部分用有限状态机驱动，适合作为 Unity 架构学习的参考。

## ✨ 当前功能

| 模块 | 内容 |
| --- | --- |
| 🧭 **探索** | 城镇场景移动、NPC 交互、相机模式控制 |
| 🎯 **路径行动** | 挑战 / 打听 / 招募 / 偷窃 / 商店 |
| ⚔️ **战斗** | FSM 状态机驱动（Setup → 选人 → 指令 → 选目标 → 执行），HP / SP / BP 系统 |
| 🎬 **场景流转** | Addressables 异步加载 `Persistent` / `Town01` / `Battle01` 三个场景 |
| 🔌 **架构** | EventBus 事件总线 + Request / Controller 分层解耦 |
| 🖼️ **UI** | UI Toolkit 实现战斗界面、字段面板、背包、商店、装备等 |

## 🏗️ 项目结构

```
Assets/Scripts/
├── SFrameWork/        基础设施：EventBus 事件总线、Singleton 单例
├── Game/              游戏逻辑：角色 / 队伍 / 背包 / 路径行动 / 场景切换 / 相机 / 输入 / 游戏模式
├── Battle/            战斗系统：FSM 状态机 / Models 数据模型 / Systems 子系统 / Components / Service
├── UI/                UI 面板：BattleUI / Field Panel / Inventory / Shop / Equipment
├── Player/            玩家控制与交互
└── Utillity/          枚举定义、全局 using
```

## 🚀 快速开始

1. 用 **Unity Hub** 打开项目（需 **Unity 6.3** 或更高版本）
2. 打开场景 `Assets/Scenes/Persistent.unity`
3. 点击 **Play** → 在 `Town01` 中找到 **Boss1** → 选择「挑战」→ 进入 `Battle01` 战斗场景

## 📌 开发进度

战斗主链路已跑通，以下内容仍在补完中：

- 伤害结算与数值反馈
- 敌方回合行动
- 战斗胜负判定与回城流程
- 多目标选择

更详细的模块拆解与断点清单见 [ProjectRecoveryGuide.md](./ProjectRecoveryGuide.md)。

## 🛠️ 技术栈

**Unity 6** · **URP** · **UI Toolkit** · **Input System** · **Addressables** · **C# Events**

---

<div align="center">
<sub>Made with ❤️ for learning — Octopath Traveler © Square Enix</sub>
</div>
