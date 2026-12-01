# AGENTS.md

这是本项目的唯一必读入口。

## 每次开工先读

1. `AGENTS.md`
2. `docs/ARCHITECTURE.md`
3. `docs/NEXT.md`
4. `docs/LOCALIZATION.md`
5. `docs/TESTING.md`
6. `docs/RELEASE.md`
7. `docs/DECISIONS.md`
8. 涉及业务时再读 `docs/MODULES.md` 和对应模块文档

## 当前阶段

核心好感缩放和 GMCM 配置页面已经实现并获首个实机验证。0.5 取整边界已修复；下一步处理 GMCM 被隐藏文件夹跳过的问题，并继续实机、存档和兼容性测试；新增玩法或修改数值曲线必须先和用户确认。

## 代码落位

- `ModEntry.cs`：配置读取、配置校验、模块装配和补丁安装。
- `Core/Config`：玩家级配置和校验。
- `Modules/FriendshipScaling`：计算器、运行时和每日衰减作用域。
- `Integrations/Game`：游戏 API、Harmony 和补丁适配。
- `assets`：随模组发布的资源。
- `i18n`：玩家可见短文本，根目录只有这一处。
- `tests`：自动化测试。

## 禁止事项

- 不修改游戏原始 DLL、反编译源码或用户存档。
- 不把每存档数据放进 `config.json`。
- 不创建当前不需要的空目录、空接口或未来功能文件。
- 不绕过失败测试直接写玩法代码。
- 不新增第三方依赖，除非先说明必要性、版本、许可证和维护风险。
- 未备份测试存档前不启动游戏测试。

## 完成前检查

- 运行 `dotnet build .\HeartsTakeTime.sln -c Release`
- 运行 `dotnet test .\HeartsTakeTime.sln -c Release`
- 检查 UTF-8 无 BOM
- 更新 `docs/NEXT.md` 和 `docs/PROGRESS.md`
- 报告修改文件、测试结果、DLL 大小、SHA256、是否部署和未完成项
