# 本地化

## 短文本

玩家可见短文本统一放在：

```text
src/HeartsTakeTime/i18n/
  default.json   英语回退
  de.json        德语
  es.json        西班牙语
  fr.json        法语
  it.json        意大利语
  pt-BR.json     巴西葡萄牙语
  vi.json        越南语
  zh.json        中文
```

语言集合与 AliveNpcs 1.8.5 的 `i18n` 目录保持一致。

- `default.json` 使用英文，作为回退层。
- 其他语言使用对应语言代码。
- 所有语言文件的键集合必须完全一致。
- 所有语言文件必须保留相同数量的 `{{Placeholder}}` 占位符。
- 值为空白视为失败。
- 缺失语言回退英文，不显示键名或未替换占位符。
- 模组内部 ID、NPC 名、地点 ID 和物品 ID 不翻译。
- 当前翻译尚未经过母语玩家校对；自动测试只能检查键、空值和占位符，不能判断语气是否自然。

## 长内容

长文本不放进 i18n。将来使用：

```text
assets/friendship-scaling/content/{default,de,es,fr,it,pt-BR,vi,zh}
```

每个语言目录的文件 ID 集合必须一致。

## 当前键

- `mod.*`：加载和调试状态。
- `gmcm.*`：GMCM 页面标题、分区、选项名称、说明和注册状态。
- 每个 GMCM 数值选项都有 `.name` 和 `.tooltip`，所有语言键集合必须一致。

业务文本继续使用模块前缀，例如 `friendship_scaling.*`。

## 文件规则

- UTF-8 无 BOM。
- JSON 必须有效。
- `.editorconfig` 已统一字符集。
- 不在 C# 代码中硬编码玩家可见的单一语言文本。
- 开发者日志可以保持英文，但不能替代玩家可见本地化。
