# Hearts Take Time 框架搭建实施计划

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** 建立可构建、可测试、可扩展的 SMAPI 模组空框架，不实现好感缩放玩法。

**Architecture:** 一个 C# SMAPI 模组、一个 DLL。`ModEntry` 只负责读取配置、加载本地化和装配唯一业务模块；`FriendshipScalingModule` 暂不安装 Harmony 补丁。游戏 API 与 Harmony 的后续位置预留为 `Integrations/Game`，本阶段不创建空文件。

**Tech Stack:** C# / .NET 6 / SMAPI 4.5.2 / Pathoschild.Stardew.ModBuildConfig 4.4.0 / xUnit 2.9.2 / Microsoft.NET.Test.Sdk 17.11.1

**Spec:** `docs/superpowers/specs/2026-12-01-hearts-take-time-design.md`

## Global Constraints

- 唯一 ID：`ModHoarderHamster.HeartsTakeTime`
- 作者：`ModHoarderHamster`
- 游戏版本：Stardew Valley 1.6.15 build 24356
- SMAPI：4.5.2
- 目标框架：`net6.0`
- 文本文件：UTF-8 无 BOM
- 本阶段不部署、不启动游戏、不实现 Harmony、不实现倍率计算、不接 GMCM
- 不新增第三方运行库；只使用本机已缓存的 SMAPI 构建包和 xUnit
- `config.json` 是运行时文件，不提交、不打包
- 无存档字段；`SaveData` 不属于本阶段

---

### Task 1: 建立测试骨架并观察 RED

**Files:**
- Create: `HeartsTakeTime.sln`
- Create: `src/HeartsTakeTime/HeartsTakeTime.csproj`
- Create: `tests/HeartsTakeTime.Tests/HeartsTakeTime.Tests.csproj`
- Create: `tests/HeartsTakeTime.Tests/ManifestTests.cs`
- Create: `tests/HeartsTakeTime.Tests/LocalizationTests.cs`
- Create: `tests/HeartsTakeTime.Tests/ConfigTests.cs`

**Interfaces:**
- Consumes: 无
- Produces: `HeartsTakeTime.Core.Config.ModConfig` 的测试契约；`manifest.json` 和根 `i18n/*.json` 的文件契约

- [x] **Step 1: 创建模组项目和空类库结构**

`src/HeartsTakeTime/HeartsTakeTime.csproj`：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <AssemblyName>HeartsTakeTime</AssemblyName>
    <RootNamespace>HeartsTakeTime</RootNamespace>
    <Version>0.1.0</Version>
    <EnableModDeploy>false</EnableModDeploy>
    <EnableModZip>false</EnableModZip>
    <EnableGameDebugging>false</EnableGameDebugging>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Pathoschild.Stardew.ModBuildConfig" Version="4.4.0" />
  </ItemGroup>
</Project>
```

`tests/HeartsTakeTime.Tests/HeartsTakeTime.Tests.csproj`：

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net6.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <IsPackable>false</IsPackable>
    <EnableModDeploy>false</EnableModDeploy>
    <EnableModZip>false</EnableModZip>
    <EnableGameDebugging>false</EnableGameDebugging>
    <BundleExtraAssemblies>All</BundleExtraAssemblies>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.11.1" />
    <PackageReference Include="xunit" Version="2.9.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\src\HeartsTakeTime\HeartsTakeTime.csproj" />
  </ItemGroup>
</Project>
```

- [x] **Step 2: 写 manifest、i18n 和配置失败测试**

`ManifestTests.cs`：

```csharp
using System.Text.Json;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class ManifestTests
{
    [Fact]
    public void Manifest_has_expected_identity_and_entry_assembly()
    {
        using var document = JsonDocument.Parse(ReadManifest());
        var root = document.RootElement;

        Assert.Equal("Hearts Take Time", root.GetProperty("Name").GetString());
        Assert.Equal("ModHoarderHamster", root.GetProperty("Author").GetString());
        Assert.Equal("ModHoarderHamster.HeartsTakeTime", root.GetProperty("UniqueID").GetString());
        Assert.Equal("HeartsTakeTime.dll", root.GetProperty("EntryDll").GetString());
    }

    private static string ReadManifest()
    {
        var path = Path.Combine(TestPaths.ProjectRoot, "src", "HeartsTakeTime", "manifest.json");
        return File.ReadAllText(path);
    }
}
```

`LocalizationTests.cs`：

```csharp
using System.Text.Json;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class LocalizationTests
{
    [Fact]
    public void English_and_Chinese_translation_keys_match_and_are_non_empty()
    {
        var i18n = Path.Combine(TestPaths.ProjectRoot, "src", "HeartsTakeTime", "i18n");
        var english = ReadKeys(Path.Combine(i18n, "default.json"));
        var chinese = ReadKeys(Path.Combine(i18n, "zh.json"));

        Assert.Equal(english.Keys.Order(), chinese.Keys.Order());
        Assert.All(english.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
        Assert.All(chinese.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
    }

    private static Dictionary<string, string> ReadKeys(string path)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.EnumerateObject()
            .ToDictionary(property => property.Name, property => property.Value.GetString() ?? "");
    }
}
```

`ConfigTests.cs`：

```csharp
using HeartsTakeTime.Core.Config;
using Xunit;

namespace HeartsTakeTime.Tests;

public sealed class ConfigTests
{
    [Fact]
    public void Defaults_match_the_approved_initial_curve()
    {
        var config = new ModConfig();

        Assert.True(config.Enabled);
        Assert.Equal(1.0f, config.MultiplierHearts0To3);
        Assert.Equal(0.8f, config.MultiplierHeart4);
        Assert.Equal(0.6f, config.MultiplierHeart5);
        Assert.Equal(0.5f, config.MultiplierHearts6To7);
        Assert.Equal(0.4f, config.MultiplierHearts8To9);
        Assert.Equal(0.3f, config.MultiplierHearts10To13);
        Assert.Equal(0.3f, config.MultiplierHeart14);
        Assert.Equal(0.3f, config.FallbackMultiplier);
        Assert.Equal(1, config.MinimumPositiveGain);
        Assert.False(config.DebugLogging);
    }
}
```

另创建 `TestPaths.cs`，从测试输出目录向上寻找含 `HeartsTakeTime.sln` 的项目根目录。

- [x] **Step 3: 运行失败测试**

Run: `dotnet test .\HeartsTakeTime.sln -c Release --no-restore`

Expected: FAIL。缺少 `manifest.json`、`i18n` 文件、`ModConfig` 或 `TestPaths`，且失败原因必须是框架尚未创建，而不是测试代码拼写错误。

- [x] **Step 4: 恢复并还原依赖**

Run: `dotnet restore .\HeartsTakeTime.sln`

Expected: 使用本机 NuGet 缓存成功还原。

### Task 2: 创建最小可运行框架并转 GREEN

**Files:**
- Create: `src/HeartsTakeTime/manifest.json`
- Create: `src/HeartsTakeTime/ModEntry.cs`
- Create: `src/HeartsTakeTime/Core/Config/ModConfig.cs`
- Create: `src/HeartsTakeTime/Modules/FriendshipScaling/FriendshipScalingModule.cs`
- Create: `src/HeartsTakeTime/i18n/default.json`
- Create: `src/HeartsTakeTime/i18n/zh.json`
- Create: `src/HeartsTakeTime/assets/README.md`
- Modify: `src/HeartsTakeTime/HeartsTakeTime.csproj`

**Interfaces:**
- Consumes: `ModConfig` 测试契约
- Produces: `public sealed class ModEntry : Mod`；`public sealed class ModConfig`；`public sealed class FriendshipScalingModule`

- [x] **Step 1: 写最小 manifest**

使用唯一 ID `ModHoarderHamster.HeartsTakeTime`、作者 `ModHoarderHamster`、入口 DLL `HeartsTakeTime.dll`、版本 `0.1.0`、最低 SMAPI `4.0.0`、最低游戏 `1.6.0`。`UpdateKeys` 为空数组，因为尚未取得发布页键。

- [x] **Step 2: 写配置类和模块装配点**

`ModConfig` 只保存已确认字段和默认值，不执行缩放。`FriendshipScalingModule.Initialize()` 只写 Trace 日志，不安装 Harmony。

- [x] **Step 3: 写最小 ModEntry**

`ModEntry.Entry` 只做三件事：读取配置、初始化模块、写启动日志。不得包含玩法、Harmony、菜单或存档逻辑。

- [x] **Step 4: 写中英文基础文本**

两文件键集合严格一致，至少包含 `mod.loaded` 与 `mod.debug_enabled`。英文为默认回退，中文值完整且非空。

- [x] **Step 5: 配置构建复制规则**

在 csproj 中确保 `manifest.json`、`i18n/**`、`assets/**` 复制到构建输出；保持 `EnableModDeploy=false`、`EnableModZip=false`。

- [x] **Step 6: 运行测试转 GREEN**

Run: `dotnet test .\HeartsTakeTime.sln -c Release`

Expected: 全部通过，0 failures。

### Task 3: 补齐项目规范和架构检查

**Files:**
- Create: `AGENTS.md`
- Create: `.editorconfig`
- Create: `.gitignore`
- Create: `docs/ARCHITECTURE.md`
- Create: `docs/LOCALIZATION.md`
- Create: `docs/RELEASE.md`
- Create: `docs/NEXT.md`
- Create: `docs/MODULES.md`
- Create: `docs/WORKFLOW.md`
- Modify: `README.md`
- Modify: `docs/PROGRESS.md`
- Modify: `docs/DECISIONS.md`
- Modify: `docs/TESTING.md`
- Modify: `CHANGELOG.md`
- Modify: `docs/superpowers/specs/2026-12-01-hearts-take-time-design.md`
- Test: `tests/HeartsTakeTime.Tests/FrameworkStructureTests.cs`

**Interfaces:**
- Consumes: 已存在的项目目录和测试项目
- Produces: 文档入口、目录落位规则、构建和发布规则

- [x] **Step 1: 先写目录与文档检查失败测试**

测试必须验证 `AGENTS.md`、`docs/ARCHITECTURE.md`、`docs/NEXT.md`、`docs/LOCALIZATION.md`、`docs/RELEASE.md`、`docs/MODULES.md`、`docs/WORKFLOW.md` 存在，并验证 `NEXT.md` 不超过 20 行。

- [x] **Step 2: 运行并观察失败**

Run: `dotnet test .\HeartsTakeTime.sln -c Release --filter FullyQualifiedName~FrameworkStructureTests`

Expected: FAIL，缺少新规范文档。

- [x] **Step 3: 写入口和架构文档**

`AGENTS.md` 说明阅读顺序、代码落位、禁止事项和交付前检查。`ARCHITECTURE.md` 说明当前结构、未来 `Integrations/Game`、`Modules/FriendshipScaling`、配置、存档、资源、本地化和测试归属。不得要求创建当前不需要的空目录。

- [x] **Step 4: 写本地化、发布、工作流和模块索引**

`LOCALIZATION.md` 规定根 `i18n`、英文回退、中文键集合一致、UTF-8 无 BOM。`RELEASE.md` 规定不打包 `config.json`，Release 必须包含 manifest、DLL、i18n 和实际使用的 assets。`MODULES.md` 只登记当前的 `FriendshipScaling`。`WORKFLOW.md` 说明当前单主控模式，一个文件只有一个主要维护者。

- [x] **Step 5: 更新现有文档**

README 补作者、唯一 ID、构建方法和当前阶段状态。PROGRESS 最新一条放最上面。DECISIONS 记录方案 A、单模块、暂不创建空目录、暂不接 Harmony/GMCM。TESTING 写实际可运行命令和本阶段已验证项。CHANGELOG 增加框架初始化。

- [x] **Step 6: 运行测试转 GREEN**

Run: `dotnet test .\HeartsTakeTime.sln -c Release`

Expected: 全部通过，0 failures。

### Task 4: Release 构建、静态检查和交付报告

**Files:**
- No source changes expected

**Interfaces:**
- Consumes: Task 1-3 全部交付物
- Produces: 可安装前检查所需的 DLL 路径、大小和 SHA256；不部署

- [x] **Step 1: 清理并重新 Release 构建**

Run: `dotnet clean .\HeartsTakeTime.sln -c Release; dotnet build .\HeartsTakeTime.sln -c Release --no-restore`

Expected: exit 0，0 errors，0 warnings。

- [x] **Step 2: 运行完整测试**

Run: `dotnet test .\HeartsTakeTime.sln -c Release --no-build`

Expected: 全部通过，0 failures。

- [x] **Step 3: 校验构建输出**

检查输出中包含 `HeartsTakeTime.dll`、`manifest.json`、`i18n/default.json`、`i18n/zh.json`、`assets/README.md`，且没有 `config.json`、测试 DLL 或游戏 DLL。

- [x] **Step 4: 计算 DLL 大小和 SHA256**

Run: `Get-Item <dll> | Select-Object Length; Get-FileHash <dll> -Algorithm SHA256`

- [x] **Step 5: 确认没有部署或启动游戏**

检查游戏 `Mods\HeartsTakeTime` 不存在；未运行游戏或 SMAPI。若已存在，停止并报告，不覆盖。

- [x] **Step 6: 更新 PROGRESS、NEXT 和 CHANGELOG**

记录实际构建结果、测试数、DLL 大小、SHA256、未验证项和下一阶段内容。完成后 STOP，等待用户确认功能阶段。