# v1.1.0 · 秒级自定义保存间隔

适用于 Windows + ArcMap 10.8；预发布版本。默认仍是每 5 分钟，不改变既有保存策略。

## 新增

- 保存间隔扩展为 **1 秒至 24 小时**。
- 工具栏可直接输入时间并回车：`5秒`、`10s`、`15`、`1.5分钟`、`1分30秒`、`01:30`、`1h20m`。
- 下拉预设：10/30 秒，1/3/5/10/15/30 分钟；自定义项可打开设置窗口。
- 设置窗口分开输入小时、分钟、秒，提供常用间隔快捷按钮。
- 计时检查由 5 秒调整为 1 秒；忙碌时延后 2–5 秒。保存耗时和 UI 阻塞会延长实际周期，不保证准点完成。

## 修正与兼容

- 修复旧 XML 只有分钟字段时被默认 300 秒覆盖的问题；原设置自动转为秒。
- 修复极大数值转换溢出，避免错误变成 1 秒高频保存。
- 完整匹配英文长单位；拒绝零值、负数、非有限数和非法冒号字段。
- 保留尚未回车的工具栏输入，避免保存状态通知覆盖输入内容。
- 设置窗口拒绝超过 24 小时的组合。
- 保留原 Add-In ID、配置目录、备份路径和 MIT 许可证。

## 安装 / 升级

1. 下载附件 **AutoSave108.esriAddIn**，不是源码压缩包。
2. 保存工作并退出 ArcMap，双击安装包。
3. 重新启动 ArcMap，在加载项管理器确认版本 **1.1.0**。
4. 在可丢弃的测试地图中输入 `10秒` 并回车，检查日志和备份，再重开副本核对内容。
5. 无需删除旧配置；纯数字输入按秒处理。

附件 **yushang_SHA256SUMS.txt** 提供安装包 SHA-256。可用：

```powershell
Get-FileHash .\AutoSave108.esriAddIn -Algorithm SHA256
```

## 验证范围

本机全量编译、**86,484 项配置/解析断言**、清单/程序集版本与 7 项包内容校验通过。断言含 1–86,400 秒的全部格式化→解析往返；不代表实际执行了这些保存周期。

旧实例的未命名 MXD 文件落盘已确认；新版工具栏、秒级定时保存、重开恢复及编辑会话未完成 ArcMap 端到端回归，因此继续标为 **pre-release**。详见 [验证记录](https://github.com/junhai-geo/arcmap-autosave/blob/v1.1.0/docs/yushang_validation.md)。

未上传原始聊天、个人日志、地图数据、配置实例或 Esri SDK 程序集。v1.0.0 发布页保持不变。

---

**English:** Adds 1-second to 24-hour intervals, editable toolbar input and an hours/minutes/seconds settings UI. Fixes legacy minute-only XML migration, oversized-number conversion, long English units and preservation of unfinished input during save notifications. Defaults remain 5 minutes. Local build, 86,484 configuration/parser assertions and package checks passed; new ArcMap UI and recovery regression remain unverified. Restart ArcMap after installation. MIT licensed; no Esri SDK binaries bundled.
