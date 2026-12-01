# 模块索引

## FriendshipScaling

| 项目 | 内容 |
|---|---|
| 命名空间 | `HeartsTakeTime.Modules.FriendshipScaling` |
| 运行时 | `FriendshipScalingRuntime` |
| 模块装配 | `FriendshipScalingModule` |
| 状态 | 核心功能和 GMCM 配置页已实现，待游戏内验证 |
| 职责 | 正向分段缩放、负向倍率、每日衰减作用域 |
| 游戏 API | 仅通过 `Integrations/Game` |
| 存档 | 无 |
| 配置 | `Core/Config/ModConfig` |
| 本地化前缀 | `friendship_scaling.*`、`gmcm.*` |

## 关键边界

- `FriendshipChangeCalculator` 不依赖游戏对象或 Harmony。
- 每日作用域状态不依赖游戏对象。
- `Integrations/Game` 负责读取 `Farmer` 和 `NPC`。
- `ModEntry` 是唯一组合根。

## GenericModConfigMenu 集成

| 项目 | 内容 |
|---|---|
| 路径 | `Integrations/GenericModConfigMenu` |
| 类型 | 可选第三方 UI 适配 |
| 职责 | 注册 GMCM 页面、编辑同一 `ModConfig` 实例、校验并保存 |
| 依赖 | `Core/Config`、StardewModdingAPI、GMCM 运行时 API |
| 存档 | 无 |
| 缺失行为 | 跳过 GMCM，继续使用 `config.json` |
