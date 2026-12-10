# AutoSave108 v1.0.0 — ArcMap 10.8 自动保存（预发布）

首个开源版本：自动加载、可配置定时保存、未命名地图副本与可选历史备份。

## 下载与安装

下载本页附件 **AutoSave108.esriAddIn**，保存当前工作并退出 ArcMap 后双击安装，再重启 ArcMap 10.8。`yushang_SHA256SUMS.txt` 提供安装包校验值。完整用法见仓库 README。

## 功能

- 启动时自动运行；默认 5 分钟，可设 1–120 分钟。
- 暂停/恢复、立即保存、中文工具栏与设置窗口。
- 已命名 MXD 原路径保存，未命名含图层地图静默副本。
- 可选历史副本、1–30 份前缀分组保留策略。
- 定时保存遇到弹窗、鼠标操作、编辑草图时延后。
- 可选要素编辑保存，默认关闭。

## 开源整理

- 中英文说明、MIT 许可证、构建与验证脚本、Windows CI。
- 构建脚本从注册表定位 ArcGIS，支持手动指定目录。
- 不包含 Esri SDK DLL、个人数据、聊天记录或本机日志。

## 验证状态

已在本机构建，执行 12 项配置断言、清单检查及安装包逐项哈希校验。已有日志确认自动启动及控制操作。尚未完成定时保存落盘、恢复、只读与编辑会话的完整运行回归，因此标为预发布，不宣称生产就绪。仅面向 ArcMap 10.8；不支持 ArcGIS Pro。

MXD 不包含底层数据；普通保存会覆盖原文件。要素编辑保存可能清空撤销记录，同名/未命名地图共享备份配额。请先用测试数据完成 README 中的验证步骤。

---

First open-source prerelease for ArcMap 10.8. Automatic startup, configurable timed saves, untitled-map copies and optional rolling backups. Download `AutoSave108.esriAddIn` and install with Esri's add-in utility. Built locally; configuration/manifest/package checks pass. End-to-end runtime save/recovery testing remains incomplete. See the English README for exact scope and limitations.
