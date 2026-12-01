# Hearts Take Time

中文副标题：更真实的好感度

## 当前状态

核心好感缩放和 GMCM 配置页面已经实现；首轮海莉实机测试确认主倍率生效，但完整存档和大型模组兼容性测试仍待完成。

- 作者：`ModHoarderHamster`
- 唯一 ID：`ModHoarderHamster.HeartsTakeTime`
- 当前版本：`0.1.0`
- 目标游戏：Stardew Valley 1.6
- 目标 SMAPI：4.5.2（最低 4.0.0）

## 功能说明

- 0～3 心保持原版速度。
- 按每个当前心数独立缩放正向好感。
- 大额奖励跨越多个心数区间时分段计算。
- 每日疏于联系衰减使用 0.1 倍。
- 其他负向事件使用 0.5 倍。
- 正向结果至少 +1，负向结果至少 -1。
- 不修改 250 点一颗心、事件条件、花束门槛、结婚门槛或最大心数。
- 支持 GMCM 游戏内配置；未安装 GMCM 时可继续使用 `config.json`。
- 配置界面支持英语、德语、西班牙语、法语、意大利语、巴西葡萄牙语、越南语和中文。
- 配置异常时自动修正到安全值。

## 默认倍率

| 当前心数 | 影响阶段 | 倍率 |
|---|---|---:|
| 0～3 | 0→4 心 | 1.0 |
| 4 | 4→5 心 | 0.9 |
| 5 | 5→6 心 | 0.8 |
| 6 | 6→7 心 | 0.7 |
| 7 | 7→8 心 | 0.45 |
| 8 | 8→9 心 | 0.65 |
| 9 | 9→10 心 | 0.4 |
| 10 | 10→11 心 | 0.6 |
| 11 | 11→12 心 | 0.6 |
| 12 | 12→13 心 | 0.5 |
| 13 | 13→14 心 | 0.3 |
| 14 以上 | 超范围回退 | 0.3 |

负向默认值：每日衰减 0.1，其他负向事件 0.5。

## 安装

1. 先安装 SMAPI。
2. 将发布包中的 `HeartsTakeTime` 文件夹放到游戏的 `Mods` 目录。
3. 可选：安装 Generic Mod Config Menu（GMCM），用于在游戏内调整设置。
4. 启动游戏，确认 SMAPI 日志中没有 Hearts Take Time 的错误。

## 推荐搭配（可选）

下面列出的是个人推荐或重点关注的可选模组，不是必需依赖；不安装不会影响 Hearts Take Time。推荐不等于已经完成兼容性验证。

- [AliveNpcs](https://www.nexusmods.com/stardewvalley/mods/43475)：为 NPC 增加动态对话、记忆、流言和关系变化。它的多数好感变化会经过 `changeFriendship`，但直接写点数的路径仍会绕过本模组；目前尚未完成实机兼容性测试。

## 游戏内配置

安装 GMCM 后，可以在 GMCM 中打开 Hearts Take Time，调整：

- 模组总开关。
- 0～3 心倍率，以及 4～13 心每个阶段的倍率。
- 14 心以上回退倍率。
- 每日衰减和其他负向事件倍率。
- 正向最低增加和负向最低减少。
- 调试日志开关。

点击 GMCM 的保存后，设置会写入 `config.json`。清单把 GMCM 1.16.0 声明为可选依赖；没有安装 GMCM 时不会阻止本模组加载，直接编辑 `config.json` 也可以正常使用。

## 卸载

删除 `Mods\HeartsTakeTime` 文件夹即可。模组不新增必要存档字段；已有好感点数仍是原版数据，卸载后恢复原版增长逻辑。

## 存档与兼容性摘要

- 不修改存档结构。
- 只拦截 `Farmer.changeFriendship(int amount, NPC n)` 的正负金额。
- 直接写 `Friendship.Points` 的模组会绕过本模组，这是预期行为。
- 与其他 Harmony 修改 `changeFriendship` 的模组仍需检查补丁顺序。
- 当前没有完成游戏内兼容性测试，不能把源码检查当作“已兼容”。

## 已知限制

- 0.5 边界取整偏差已修复，仍需再次实机复测并继续完整测试。
- 直接写 `Friendship.Points` 的模组不会经过本模组。
- 某些模组把 +250 当作“一颗心”奖励时，这个奖励也会被倍率缩放。
- 与其他 Harmony 修改 `changeFriendship` 的模组仍需实机验证。
- 多国语言文本尚未经过母语玩家校对。

## 构建与测试

```powershell
dotnet clean .\HeartsTakeTime.sln -c Release
dotnet build .\HeartsTakeTime.sln -c Release --no-restore
dotnet test .\HeartsTakeTime.sln -c Release --no-build
```

构建默认使用 SMAPI 的路径探测。若本机无法自动找到游戏目录，可创建被 Git 忽略的 `Directory.Build.user.props` 并填写 `GamePath`。当前构建不会自动部署或启动游戏。

## 文档

- `docs/DESIGN.md`：数值和行为设计
- `docs/ARCHITECTURE.md`：目录和依赖
- `docs/LOCALIZATION.md`：本地化规则
- `docs/TESTING.md`：测试结果和待测项
- `docs/COMPATIBILITY.md`：兼容性记录
- `docs/RELEASE.md`：发布规则
- `docs/NEXT.md`：下一步
- `docs/PROGRESS.md`：项目进度
- `docs/DECISIONS.md`：重要决策
- `docs/MODULES.md`：模块索引

## 许可证

本项目使用 MIT License，详见 [LICENSE](LICENSE)。
