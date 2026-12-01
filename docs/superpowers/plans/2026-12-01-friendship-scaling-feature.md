# Hearts Take Time 好感缩放功能实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** 实现按关系节点缩放正向好感、每日衰减 0.1、其他负向 0.5 的首个功能版本。

**Architecture:** 纯计算器负责所有数值规则，`FriendshipScalingRuntime` 负责读取当前点数并调用计算器，`Integrations/Game` 只负责 Harmony 与游戏对象适配。每日衰减通过 `resetFriendshipsForNewDay` 的临时作用域标记区分，不补丁点数 setter。

**Tech Stack:** C# / .NET 6 / SMAPI 4.5.2 / Harmony 2（SMAPI 内置）/ xUnit 2.9.2

**Spec:** `docs/superpowers/specs/2026-12-01-friendship-scaling-feature.md`

## Global Constraints

- 唯一 ID：`ModHoarderHamster.HeartsTakeTime`
- 作者：`ModHoarderHamster`
- 每心点数：250，不修改
- 正向：0～3 = 1.0、4 = 0.9、5 = 0.8、6 = 0.7、7 = 0.45、8 = 0.65、9 = 0.4、10 = 0.6、11 = 0.6、12 = 0.5、13 = 0.3、14+ = 0.3
- 每日衰减：0.1；其他负向：0.5
- 正向最少 +1，负向最少 -1
- 取整：半数远离零
- 文本 UTF-8 无 BOM
- 不修改存档结构、游戏 DLL、心数门槛、事件、花束和结婚条件
- 不部署、不启动游戏，直到代码与自动化测试验证通过并得到下一步确认

---

### Task 1：配置模型和校验

**Files:**
- Modify: `src/HeartsTakeTime/Core/Config/ModConfig.cs`
- Create: `src/HeartsTakeTime/Core/Config/ModConfigNormalizer.cs`
- Modify: `tests/HeartsTakeTime.Tests/ConfigTests.cs`
- Create: `tests/HeartsTakeTime.Tests/ConfigNormalizerTests.cs`

**Interfaces:**
- Produces: `ModConfig` 的逐心倍率和负向倍率字段
- Produces: `ModConfigNormalizer.Normalize(ModConfig config) -> IReadOnlyList<string>`

- [x] **Step 1: 先写失败测试**

测试默认值必须使用确认表；测试 `NaN`、超出范围和最低值校正。运行：

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~Config
```

预期：编译失败，因为新字段和 `ModConfigNormalizer` 不存在。

- [x] **Step 2: 实现配置字段**

配置字段：

```csharp
public bool Enabled { get; set; } = true;
public float MultiplierHearts0To3 { get; set; } = 1.0f;
public float MultiplierHeart4 { get; set; } = 0.9f;
public float MultiplierHeart5 { get; set; } = 0.8f;
public float MultiplierHeart6 { get; set; } = 0.7f;
public float MultiplierHeart7 { get; set; } = 0.45f;
public float MultiplierHeart8 { get; set; } = 0.65f;
public float MultiplierHeart9 { get; set; } = 0.4f;
public float MultiplierHeart10 { get; set; } = 0.6f;
public float MultiplierHeart11 { get; set; } = 0.6f;
public float MultiplierHeart12 { get; set; } = 0.5f;
public float MultiplierHeart13 { get; set; } = 0.3f;
public float MultiplierHeart14AndAbove { get; set; } = 0.3f;
public float DailyDecayMultiplier { get; set; } = 0.1f;
public float OtherNegativeMultiplier { get; set; } = 0.5f;
public int MinimumPositiveGain { get; set; } = 1;
public int MinimumNegativeLoss { get; set; } = 1;
public bool DebugLogging { get; set; }
```

- [x] **Step 3: 实现校验**

倍率夹在 `0.01..1.0`；NaN/无穷回退到对应默认值；最小正值和最小负值不低于 1。返回需要写入日志的修正说明；没有修正时返回空列表。

- [x] **Step 4: 运行测试转 GREEN**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~Config
```

预期：全部通过。

### Task 2：纯好感计算器

**Files:**
- Create: `src/HeartsTakeTime/Modules/FriendshipScaling/Domain/FriendshipChangeCalculator.cs`
- Create: `tests/HeartsTakeTime.Tests/FriendshipChangeCalculatorTests.cs`

**Interfaces:**
- Consumes: `ModConfig`
- Produces: `int ScaleChange(int currentPoints, int amount, ModConfig config, bool isDailyDecay)`

- [x] **Step 1: 写失败测试**

测试至少包含：

| 当前点数 | 金额 | 每日衰减 | 预期 |
|---:|---:|---|---:|
| 0 | 20 | false | 20 |
| 1000 | 20 | false | 18 |
| 1250 | 20 | false | 16 |
| 1500 | 20 | false | 14 |
| 1750 | 20 | false | 9 |
| 2000 | 20 | false | 13 |
| 2250 | 20 | false | 8 |
| 2500 | 20 | false | 12 |
| 2750 | 20 | false | 12 |
| 3000 | 20 | false | 10 |
| 3250 | 20 | false | 6 |
| 3500 | 20 | false | 6 |
| 750 | 1000 | false | 850 |
| 3000 | 5 | false | 3 |
| 3250 | 1 | false | 1 |
| 2500 | -40 | false | -20 |
| 2500 | -30 | false | -15 |
| 2500 | -20 | true | -2 |
| 2000 | -8 | true | -1 |
| 1000 | -2 | true | -1 |
| 2500 | -1 | false | -1 |
| 2500 | 0 | any | 0 |

测试配置关闭时，任何金额原样返回。

- [x] **Step 2: 运行并观察 RED**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~FriendshipChangeCalculatorTests
```

预期：类型不存在。

- [x] **Step 3: 实现正向分段**

当前点数使用 `long` 模拟，按 250 点边界消耗原始正向金额。总权重使用 `double`，最后 `Math.Round(total, MidpointRounding.AwayFromZero)`，低于最低正值时提升。

- [x] **Step 4: 实现负向分支**

负向绝对值乘每日或普通负向倍率，半数远离零取整，最低损失为配置值，返回负数。处理 `int.MinValue` 时不使用会溢出的 `Math.Abs(int)`。

- [x] **Step 5: 运行测试转 GREEN**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~FriendshipChangeCalculatorTests
```

预期：全部通过。

### Task 3：每日衰减范围

**Files:**
- Create: `src/HeartsTakeTime/Modules/FriendshipScaling/Domain/DailyDecayScope.cs`
- Create: `src/HeartsTakeTime/Integrations/Game/DailyDecayScopePatch.cs`
- Create: `tests/HeartsTakeTime.Tests/DailyDecayScopeTests.cs`
- Create: `tests/HeartsTakeTime.Tests/GameTargetTests.cs`

**Interfaces:**
- Produces: `DailyDecayScope.Enter()`, `Exit()`, `IsActive`
- Produces: `DailyDecayScopePatch.Apply(Harmony harmony)`

- [x] **Step 1: 写失败测试**

测试嵌套进入/退出后 `IsActive` 正确；异常式退出后深度不会残留；`typeof(Farmer).GetMethod("resetFriendshipsForNewDay")` 和 `changeFriendship(int, NPC)` 均可解析。

- [x] **Step 2: 运行并观察 RED**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter "FullyQualifiedName~DailyDecayScopeTests|FullyQualifiedName~GameTargetTests"
```

- [x] **Step 3: 实现线程局部深度**

`DailyDecayScope` 使用 `[ThreadStatic]` 深度；`Exit()` 不得减到负数。

- [x] **Step 4: 实现 Harmony 作用域补丁**

Prefix 进入作用域，Finalizer 无论成功或异常都退出。使用 `AccessTools.Method` 精确指定 `Farmer.resetFriendshipsForNewDay`。

- [x] **Step 5: 运行测试转 GREEN**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter "FullyQualifiedName~DailyDecayScopeTests|FullyQualifiedName~GameTargetTests"
```

### Task 4：游戏入口补丁和运行时装配

**Files:**
- Create: `src/HeartsTakeTime/Modules/FriendshipScaling/FriendshipScalingRuntime.cs`
- Create: `src/HeartsTakeTime/Integrations/Game/ChangeFriendshipPatch.cs`
- Modify: `src/HeartsTakeTime/Modules/FriendshipScaling/FriendshipScalingModule.cs`
- Modify: `src/HeartsTakeTime/ModEntry.cs`
- Modify: `src/HeartsTakeTime/HeartsTakeTime.csproj`
- Create: `tests/HeartsTakeTime.Tests/FriendshipScalingRuntimeTests.cs`

**Interfaces:**
- Produces: `FriendshipScalingRuntime.Apply(Farmer farmer, ref int amount, NPC npc)`
- Produces: `ChangeFriendshipPatch.Apply(Harmony harmony, FriendshipScalingRuntime runtime)`

- [x] **Step 1: 写失败测试**

测试运行时在配置关闭、NPC 为空、好感数据不存在时保持原金额；使用真实 `Friendship` 数据时调用计算器并应用正负结果。测试运行时只使用可构造的真实对象，不 mock 计算器。

- [x] **Step 2: 运行并观察 RED**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~FriendshipScalingRuntimeTests
```

- [x] **Step 3: 实现 Runtime**

Runtime 从 `farmer.friendshipData` 读取目标 NPC 的 `Friendship.Points`，调用计算器并写回 `amount`。仅在调试开关开启时记录 NPC、原金额、结果、点数、是否每日衰减。

- [x] **Step 4: 实现 ChangeFriendshipPatch**

通过 `AccessTools.Method(typeof(Farmer), nameof(Farmer.changeFriendship), new[] { typeof(int), typeof(NPC) })` 安装 Prefix。Prefix 不跳过原版方法，只改金额。

- [x] **Step 5: 装配模块**

模块初始化时：

- `ConfigNormalizer.Normalize` 已由 `ModEntry` 完成。
- 新建 Runtime。
- 安装 `ChangeFriendshipPatch`。
- 安装 `DailyDecayScopePatch`。
- 记录补丁安装成功日志。

`ModEntry` 仍只负责配置、日志和模块装配。

- [x] **Step 6: 开启 Harmony 构建引用**

在 csproj 中设置 `<EnableHarmony>true</EnableHarmony>`。

- [x] **Step 7: 运行测试转 GREEN**

```powershell
dotnet test .\HeartsTakeTime.sln -c Release
```

预期：全部通过。

### Task 5：文档、完整验证和交付

**Files:**
- Modify: `README.md`
- Modify: `docs/ARCHITECTURE.md`
- Modify: `docs/LOCALIZATION.md`
- Modify: `docs/TESTING.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/NEXT.md`
- Modify: `docs/DECISIONS.md`
- Modify: `CHANGELOG.md`
- Modify: `docs/superpowers/specs/2026-12-01-friendship-scaling-feature.md`
- Modify: `docs/superpowers/plans/2026-12-01-friendship-scaling-feature.md`

- [x] **Step 1: 更新文档**

记录最终倍率、负向规则、新目录、测试结果、DLL 大小、SHA256、未部署状态和未完成项。

- [x] **Step 2: 最终 Release 验证**

```powershell
dotnet clean .\HeartsTakeTime.sln -c Release
dotnet build .\HeartsTakeTime.sln -c Release --no-restore
dotnet test .\HeartsTakeTime.sln -c Release --no-build
```

预期：0 错误、0 警告、0 失败。

- [x] **Step 3: 输出检查**

确认 DLL、manifest、i18n、assets 都在输出中；没有 `config.json`、测试 DLL、游戏 DLL 或 Harmony DLL。

- [x] **Step 4: 检查部署状态**

确认 游戏 `Mods\HeartsTakeTime` 未创建，游戏进程未启动。

- [x] **Step 5: 报告并停止**

更新 PROGRESS/NEXT，报告修改文件、测试结果、DLL 大小、SHA256、是否部署和待实机验证项。