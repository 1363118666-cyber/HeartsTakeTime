# 兼容性记录

最后更新：2026-12-01

> 当前没有任何模组通过游戏内实测。以下“源码检查”只表示对已安装 DLL 的静态观察，
> 不是兼容性保证。

## 测试环境

| 项目 | 版本 / 状态 |
|---|---|
| Windows | Windows 11 10.0.26100 |
| Stardew Valley | 1.6.15，build 24356 |
| SMAPI | 4.5.2 |
| .NET SDK | 6.0.428 |
| GMCM | 1.16.0 |
| Mods 目录 | `<Stardew Valley>\Mods` |
| 2026-11-30 SMAPI 日志 | 记录加载 264 个模组 |
| 反编译参考源码 | `<game decompiled source>` |

日志中原有噪音：

- SMAPI 报告部分原版内容文件被修改或损坏，主要是肖像资源。
- SpaceCore 被列为修改存档序列化器。
- 同时安装了 UI Info Suite 2 2.3.7 和 UI Info Suite 2 Alternative 2.9.3。

这些不是本模组造成的；后续测试时必须保留原始日志，避免把环境原有问题算到本模组头上。

## 重点模组清单

| 模组 | 已安装版本 | 静态检查 | 游戏内测试 | 结论 |
|---|---|---|---|---|
| Stardew Valley Expanded | 1.15.11 | 未发现直接调用或同目标补丁 | 未测 | 未验证 |
| Ridgeside Village | 2.5.17 | 未发现直接调用或同目标补丁 | 未测 | 未验证 |
| East Scarp Remastered | 3.0.9 | 未发现直接调用或同目标补丁 | 未测 | 未验证 |
| Lookup Anything | 1.55.0 | 全 DLL 字符串扫描未发现 `changeFriendship` | 未测 | 未验证；预计读取心数 |
| UI Info Suite 2 Alternative | 2.9.3 | 全 DLL 字符串扫描未发现 `changeFriendship` | 未测 | 未验证；预计读取心数 |
| NPC Map Locations | 3.5.2 | 全 DLL 字符串扫描未发现 `changeFriendship` | 未测 | 未验证；预计读取心数 |
| PolyamorySweet | 1.6.1 | 多处调用入口；离婚路径直接写 `Points` | 未测 | 未验证；存在绕过风险 |
| Marriage Overhaul | 1.7.4 | 通过 `changeFriendship` 改变配偶好感 | 未测 | 未验证 |
| Custom Kissing Mod | 1.3.3 | 亲吻和嫉妒通过 `changeFriendship`，内含正负金额 | 未测 | 未验证 |
| CJB Cheats Menu | 1.42.0 | 设置心和恢复衰减时直接写 `Points` | 未测 | 预期绕过；未实测 |
| GMCM | 1.16.0 | 已核对 API；清单声明为可选依赖；页面单元测试通过 | 未测 | 未进游戏验证；缺少 GMCM 时可正常回退 |
| Love Festival | 1.4.3 | 同样 Prefix `Farmer.changeFriendship`，特定 NPC 金额乘 1.2 | 未测 | 有补丁顺序风险 |
| AliveNpcs | 1.8.5 | 大量正向奖励走入口；NPC 不存在时直接写 `Points`；README 已列为可选推荐 | 部分测试 | +20 和 +150 奖励经过本模组并按阶段缩放；其他路径仍未验证 |
| AliveNpcs Economy | 0.6.2 | 通过 `changeFriendship` 增加好感 | 未测 | 未验证 |
| Button's Extra Trigger Action Stuff | 3.5.2 | 存在直接写 `Points` 的路径 | 未测 | 预期部分绕过 |
| MS Books | 2.0.6 | 存在直接写 `Points` 的路径 | 未测 | 预期部分绕过 |

## 已知冲突面

### Love Festival 1.4.3

静态源码发现它也修改：

```csharp
Farmer.changeFriendship(int amount, NPC n)
```

它在特定 NPC 和特定活动条件下把 `amount` 乘 1.2。两个 Prefix 都可能改写同一参数，
所以数值会受到 Harmony 补丁顺序影响。两者本质上都是倍率，通常不会崩溃，但需要实测：

- 普通日子；
- 情人节活动；
- 目标 NPC 和非目标 NPC；
- 低心数和 10 心以后。

### 直接写 `Friendship.Points`

以下路径不会经过 `changeFriendship`，因此不会应用本模组的曲线：

- CJB Cheats Menu 设置心数；
- CJB Cheats Menu 恢复友谊衰减；
- Polyamory Sweet 离婚后的点数重置；
- AliveNpcs 在 NPC 对象不存在时的回退写入；
- 其他直接改点数的模组。

这是“绕过”而不是崩溃。文档不能把它们描述为已兼容。

## 需要关注的未验证风险

- SVE、Ridgeside 和 East Scarp 的大量事件通过原版事件系统发放好感，预计会进入
  `changeFriendship`，但必须用日志证明。
- 大型模组可能把 250 点或更大金额当作“一颗心”的语义奖励。接入后会按曲线变慢，
  这是预期数值变化，不是 bug。
- 配偶和 14 心内容需要单独验证，不能只测普通 0～10 心。
- 多配偶模组可能改变 `getSpouse()` 或“谁是配偶”的判断，需要实测。
- 其他模组如果也补丁 `changeFriendship`，必须看 SMAPI Trace 日志中的补丁顺序。

## 尚未完成的检查

- 对所有 264 个已加载模组进行完整 Harmony 目标扫描。
- 游戏内逐项测试。
- 读取每个重点模组的 SMAPI Trace 日志片段。
- 与存档重载、崩溃恢复、卸载相关的实测。
- GMCM 页面在真实游戏中的显示、保存和重置流程。

## 2026-12-01 核心实现后的兼容性备注

- 主入口为 `Farmer.changeFriendship` Prefix，另有一个每日好感重置作用域补丁。
- 每日衰减和其他负向事件的倍率已拆分。
- 直接写 `Friendship.Points` 的模组仍然绕过本模组。
- 同目标 Harmony 补丁的顺序风险仍然存在，尤其是 Love Festival。
- 自动化测试只能证明纯算法和补丁目标签名；所有游戏内兼容性结论仍未验证。
