# 测试与验证

## 当前状态

核心功能和 GMCM 配置页面已实现，自动化测试通过。首轮海莉实机测试确认主倍率生效；取整边界已修复并通过自动化回归测试，仍需继续测试 GMCM、存档和大型模组。

## 命令

```powershell
dotnet restore .\HeartsTakeTime.sln --ignore-failed-sources
dotnet clean .\HeartsTakeTime.sln -c Release
dotnet build .\HeartsTakeTime.sln -c Release --no-restore
dotnet test .\HeartsTakeTime.sln -c Release --no-build
```

## 2026-12-01 海莉 3 心与 4 心实机对比

结论：主倍率逻辑已经生效。3 心保持原样，4 心聊天和送礼都按约 0.9 缩放，每日衰减也按最低损失规则生效。

| 时间点 | 当前点数 | 动作 | SMAPI 调试记录 |
|---|---:|---|---|
| 第一天 | 750 | 赠送黄水仙 | `45 -> 45` |
| 第一天 | 795 | 聊天 / 对话奖励 | `20 -> 20` |
| 第一天 | 815 | AliveNpcs 额外 +20 | `20 -> 20` |
| 第一天 | 835 | AliveNpcs 额外 +150 | `150 -> 150` |
| 第二天 | 985 | 睡觉每日衰减 | `-2 -> -1`，`daily decay: True` |
| 第二天 | 1000 | 赠送同一黄水仙 | `45 -> 40` |
| 第二天 | 1040 | 聊天 / 对话奖励 | `20 -> 18` |
| 第二天 | 1058 | AliveNpcs 额外 +20 | `20 -> 18` |
| 第三天 | 1076 | 睡觉每日衰减 | `-2 -> -1`，`daily decay: True` |

观察结果：

- 3 心阶段所有经过 `changeFriendship` 的正向奖励都保持原金额。
- 4 心阶段普通聊天从 20 变为 18，符合 0.9 倍率。
- AliveNpcs 的额外 +20 奖励也经过本模组并变为 18，证明模组奖励走同一入口。
- 每日 `-2` 衰减变为 `-1`，符合 0.1 倍率加最低损失 1。
- 日志中没有 Hearts Take Time 产生的异常或缩放失败。
- 游戏成功保存并进入下一天，没有发现当前测试导致存档保存失败。

发现的问题：

- 45 × 0.9 的数学结果是 40.5。首轮日志显示 40；已用 decimal 修正浮点误差，并增加回归测试，自动化结果为 41。该修正尚未再次进游戏复测。
- GMCM 在本轮测试时没有加载。日志显示 `Mods\.Generic Mod Config Menu 1.16.0...` 因文件夹名以点开头被 SMAPI 跳过；因此本轮只验证了 `config.json` 回退。当前目录检查只看到不带点的正常文件夹，GMCM 页面和翻译仍需下次启动复测。
- 本轮没有测试 4 心以后其他区间、婚姻、事件前置条件、临时卸载或大型模组完整兼容性。

## 2026-12-01 核心功能与 GMCM 验证

| 项目 | 结果 |
|---|---|
| Release 构建 | 0 错误、0 警告 |
| 自动化测试 | 56 通过、0 失败、0 跳过 |
| 配置默认值 | 通过 |
| 配置异常回退 | 通过 |
| 正向逐心倍率 | 通过 |
| 大额跨区间 | 通过 |
| 半数远离零取整 | 通过 |
| 正向最低 +1 / 负向最低 -1 | 通过 |
| 每日衰减 0.1 | 通过 |
| 其他负向 0.5 | 通过 |
| 嵌套每日作用域 | 通过 |
| 游戏目标方法存在性 | 通过 |
| GMCM 页面选项注册 | 通过 |
| GMCM 保存与重置共用配置实例 | 通过 |
| 无 GMCM 时 config.json 回退 | 通过 |
| GMCM 可选依赖声明 | 通过 |
| 8 种语言的键集合与占位符 | 通过 |
| UTF-8 BOM 检查 | 通过 |
| 部署检查 | 已部署并完成首轮启动测试 |
| 游戏进程 | 已启动并正常退出 |

## 自动化测试覆盖

- `ConfigTests`：最终默认倍率。
- `ConfigNormalizerTests`：范围、NaN、无穷和最低值修正。
- `FriendshipChangeCalculatorTests`：全部正向心数、跨区间、取整、正负最低值和溢出保护。
- `DailyDecayScopeTests`：嵌套进入、退出和异常清理基础行为。
- `FriendshipScalingRuntimeTests`：运行时正负分支、每日作用域和调试日志。
- `GameTargetTests`：`changeFriendship(int, NPC)` 与 `resetFriendshipsForNewDay` 签名。
- `GmcmConfigPageTests`：18 个配置项注册、保存校验、重置共享实例和 GMCM 缺失回退。
- `LocalizationTests`：8 种语言的键集合、非空文本和占位符一致性。
- `ManifestTests`：清单身份、入口程序集和 GMCM 可选依赖声明。
- `FrameworkStructureTests`：项目契约。

## 实机待测

- 已完成：SMAPI 日志确认两个 Harmony 补丁安装成功。
- GMCM 中能看到并保存全部配置项，未安装 GMCM 时 config.json 仍有效。
- 切换不同游戏语言，确认对应配置文本正常显示。
- 0～3 心原速，4～14 心逐段倍率。
- 聊天、送礼、任务和事件奖励。
- 每日衰减 0.1 和其他负向 0.5。
- 事件、花束、约会、结婚和配偶 10～14 心。
- 新存档、老存档、保存重载和临时卸载。
- SVE、Ridgeside、East Scarp、Polyamory Sweet、Marriage Overhaul、Custom Kissing、
  CJB Cheats Menu、Love Festival 和 AliveNpcs。
