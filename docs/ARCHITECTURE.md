# 架构

## 当前形态

单 DLL 的纯 C# SMAPI 模组。

```text
ModEntry（组合根）
  -> Core/Config
  -> Modules/FriendshipScaling
  -> Integrations/Game
  -> Integrations/GenericModConfigMenu
```

`ModEntry` 读取并校验配置，创建业务模块，然后把运行时交给游戏适配层安装 Harmony 补丁。

## 依赖方向

```text
ModEntry -> Core + Modules + Integrations
Integrations/Game -> Modules/FriendshipScaling
Integrations/GenericModConfigMenu -> Core + StardewModdingAPI（可选 GMCM API）
Modules -> Core
Core -> 不依赖业务模块
```

`Modules` 不直接引用 Stardew Valley 或 Harmony 类型。所有游戏对象和 Harmony 都放在
`Integrations/Game`。`Integrations` 可以依赖业务模块公开的运行时契约。

## 目录职责

| 路径 | 职责 |
|---|---|
| `src/HeartsTakeTime/ModEntry.cs` | 配置、模块装配和补丁安装 |
| `Core/Config/ModConfig.cs` | 玩家级配置 |
| `Core/Config/ModConfigNormalizer.cs` | 配置范围校验与安全回退 |
| `Modules/FriendshipScaling/Domain/FriendshipChangeCalculator.cs` | 纯倍率和取整算法 |
| `Modules/FriendshipScaling/Domain/DailyDecayScope.cs` | 每日衰减临时作用域 |
| `Modules/FriendshipScaling/FriendshipScalingRuntime.cs` | 业务运行时和调试日志 |
| `Modules/FriendshipScaling/FriendshipScalingModule.cs` | 模块装配对象 |
| `Integrations/Game/ChangeFriendshipPatch.cs` | 主好感入口 Prefix |
| `Integrations/Game/DailyDecayScopePatch.cs` | 每日重置作用域 Prefix/Finalizer |
| `Integrations/Game/FriendshipScalingPatches.cs` | Harmony 安装和失败回退 |
| `Integrations/GenericModConfigMenu/` | 可选 GMCM 配置页、API 契约和配置保存 |
| `tests/HeartsTakeTime.Tests` | 自动化测试 |
| `assets` / `i18n` | 发布资源与短文本 |

## 数据流

```text
Farmer.changeFriendship(amount, npc)
  -> ChangeFriendshipPatch
  -> 读取 npc 当前 Friendship.Points
  -> FriendshipScalingRuntime.Scale
  -> FriendshipChangeCalculator.ScaleChange
  -> 写回 ref amount
  -> 原版方法继续执行

Farmer.resetFriendshipsForNewDay()
  -> DailyDecayScopePatch Prefix
  -> 每日衰减中的 changeFriendship 标记为 daily decay
  -> Finalizer 清理作用域
```

```text
GameLaunched
  -> 获取可选 GMCM API
  -> GMCM 配置页修改同一个 ModConfig 实例
  -> Save 时校验并写回 config.json
  -> 运行时立即读取同一实例
```

## 失败处理

- 配置非法：修正到安全值、写日志并保存修正后的配置。
- 主补丁执行异常：捕获异常，保留原版金额，写错误日志。
- Harmony 安装失败：记录错误，不主动终止游戏。
- 调试日志默认关闭，避免性能开销。

## 当前没有的结构

- `Shared`：没有跨模块契约。
- `Persistence`：没有模组存档字段。
- `Presentation`：没有自建菜单或 HUD；GMCM 使用外部可选菜单。
- `Prompting`、`AI`：不使用 AI。


## 存档与资源

- 不新增存档字段。
- `config.json` 是玩家级运行时配置，不提交、不打包。
- 当前没有额外玩法资源。
- 文本规则见 `docs/LOCALIZATION.md`。
