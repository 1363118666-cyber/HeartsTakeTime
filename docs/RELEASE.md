# 发布

## 当前状态

开发构建已部署到游戏 `Mods\HeartsTakeTime`，并完成首轮海莉实机测试；尚未生成发布压缩包。

## 发布包应包含

```text
HeartsTakeTime/
  HeartsTakeTime.dll
  manifest.json
  i18n/
    default.json
    de.json
    es.json
    fr.json
    it.json
    pt-BR.json
    vi.json
    zh.json
  assets/
    <实际使用的资源>
```

## 发布包不得包含

- `config.json`
- `bin/`、`obj/`
- 源代码和测试项目
- 测试 DLL
- 游戏 DLL、SMAPI DLL、MonoGame DLL
- `.pdb` 之外的调试文件，除非明确需要
- 用户存档、日志或私有数据

## 版本规则

- `manifest.json` 和 csproj 使用同一版本号。
- 版本变化必须更新 `CHANGELOG.md`。
- 发布前运行 Release 构建和完整测试。
- 发布前检查全部语言文件键集合和占位符。
- 发布前记录 DLL 大小和 SHA256。

## 依赖

- Stardew Valley 1.6
- SMAPI 4.0.0 或更高
- GMCM 1.16.0 为可选软依赖，不强制安装；未安装时使用 config.json
