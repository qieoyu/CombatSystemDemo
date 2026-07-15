# CombatSystemDemo

Unity 第三人称近战战斗系统 Demo，作为 **Unity 客户端求职作品**，展示基于 ScriptableObject 的招式配置、连招 / 受击框、反击，以及敌人 AI 状态机。

**引擎版本：** Unity 2022.3.50f1 LTS  

## 作品亮点

### 1. 近战战斗核心（`MeeleFighter`）

- 招式阶段：`Windup` → `Impact` → `Cooldown`，按动画时间窗口开关 Hitbox
- 连招输入缓冲：动作窗口内再次按下可衔接下一段
- 多 Hitbox：剑 / 手脚，由 `AttackData` 指定
- 近远程招式切换：超出阈值时使用 `longRangeAttacks`
- 反击：敌人处在可反击窗口（`IsCounterable`）时可打断反击

### 2. 招式数据驱动（`AttackData`）

- ScriptableObject 配置动画名、出伤起止、位移贴脸参数
- 策划可调参数，代码与数值解耦

### 3. 玩家战斗控制（`CombatController` + `PlayerController`）

- 锁定战斗模式：朝向目标、移动减速
- 优先反击攻击中的敌人；否则按意图方向选最近目标（`EnemyManager`）
- 受击时切换锁定目标；死亡退出战斗态

### 4. 敌人 AI 状态机

泛型 `StateMachine<T>` + 状态：

| 状态 | 说明 |
|------|------|
| Idle | 待机 / 视野警戒 |
| CombatMovement | 战斗走位 |
| Attack | 发起攻击 |
| RetreatAfterAttack | 攻击后后撤 |
| GettingHit | 受击 |
| Dead | 死亡 |

- NavMesh 寻路 + CharacterController / Root Motion 配合
- `VisionSensor` 视野与警戒；受击可惊动附近敌人
- `EnemyManager` 统一管理在场敌人、攻击中敌人、方向最近敌人查询

### 5. 其他

- 第三人称相机 `CameraController`
- SkinnedMesh 受击高亮 `SkinnedMeshHighlighter`

## 工程结构

```
Assets/Scripts/
├── Combat System/
│   ├── AttackData.cs          # 招式 SO
│   ├── MeeleFighter.cs        # 近战实体（血量/连招/Hitbox/反击）
│   └── CombatController.cs    # 玩家战斗模式与目标
├── Player/
│   ├── PlayerController.cs
│   └── CameraController.cs
├── Enemy/
│   ├── EnemyController.cs
│   ├── EnemyManager.cs
│   ├── VisionSensor.cs
│   └── States/                # Idle / Attack / Retreat / ...
Assets/ART/Util/
├── State Machine/             # 通用状态机
└── SkinnedMeshHighlighter.cs
```

## 本地运行

1. Unity Hub 打开本仓库根目录  
2. 打开 `Assets/Scenes` 中的演示场景并 Play  

`Library/` 等已忽略，克隆后由 Unity 重新生成。

## 面试可延展话题

- 帧事件 vs 时间占比驱动 Hitbox 的取舍  
- 多目标锁定、索敌与相机冲突  
- AI Behavior Tree / Utility 替代手写状态机  
- 伤害结算、霸体、无敌帧与网络同步前置设计  

---

> 用于求职作品展示：近战战斗与敌人 AI 架构练习 Demo。
