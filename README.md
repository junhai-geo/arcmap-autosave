# AutoSave108 · ArcMap 10.8 自动保存插件

[English](README.en.md) · [下载安装包](https://github.com/junhai-geo/arcmap-autosave/releases/tag/v1.1.0) · [问题反馈](https://github.com/junhai-geo/arcmap-autosave/issues) · [MIT License](LICENSE)

**打开 ArcMap，自动开始计时保存。** 无需反复点击保存按钮，可调整间隔、暂停恢复，并为尚未命名的地图创建 MXD 副本。

原生 C# / ArcObjects Add-In，面向 **Windows + ArcGIS Desktop (ArcMap) 10.8**，中文工具栏和设置窗口。不是 ArcGIS Pro 插件。

> **v1.1.0 预发布**：已完成本机构建、86,484 项配置/解析断言和安装包校验。旧运行实例已确认生成未命名 MXD 副本；新版秒级 UI、恢复及编辑会话尚未完成 ArcMap 端到端回归。详细范围见 [验证记录](docs/yushang_validation.md)。

## 功能

| 功能 | 行为 |
| --- | --- |
| 自动加载 | ArcMap 启动时加载扩展；关闭工具栏不停止计时 |
| 定时保存 | 默认 5 分钟；支持 1 秒–24 小时自定义间隔 |
| 快捷控制 | 10 秒、30 秒、1/3/5/10/15/30 分钟；输入间隔后回车；暂停/恢复、立即保存 |
| 已命名 MXD | 保存到原路径；历史副本需单独启用 |
| 未命名地图 | 当前活动数据框包含图层时，静默保存副本，不改变当前文档名称 |
| 只读 MXD | 文件具有只读属性时，转为备份副本；其他写入错误记入日志 |
| 操作中暂缓 | 检测模态对话框、鼠标按下、未完成编辑草图，定时任务延后 2–5 秒（取决于设置间隔） |
| 保留策略 | 默认保留 5 份，可设为 1–30 份，按备份文件名前缀清理 |
| 编辑会话 | 可选保存要素编辑，默认关闭 |
| 状态与日志 | 设置窗口可查看状态、打开备份目录与本地日志 |

计时器每 1 秒检查一次；忙碌检测、UI 阻塞和保存耗时会延长实际间隔，不保证每秒准点完成。保存运行在 ArcMap UI 线程，不是后台工作线程；大型 MXD 保存期间仍可能短暂阻塞界面。

## 安装与首次验证

1. 在 [v1.1.0 发布页](https://github.com/junhai-geo/arcmap-autosave/releases/tag/v1.1.0) 下载 **`AutoSave108.esriAddIn`**，无需下载 Source code ZIP。
2. 保存当前工作并退出 ArcMap，双击安装包，通过 Esri 安装程序安装。
3. 启动 ArcMap 10.8，在 **自定义 → 加载项管理器** 中确认插件；需要显示工具栏时，选择 **自定义 → 工具条 → 自动保存工具**。
4. 打开一个可丢弃的测试 MXD，做一次明显修改，在间隔框输入 `10秒` 后按回车，关闭弹窗并结束草图操作。
5. 在空闲状态下等待一个完整周期及少量计时余量，检查状态栏、日志、MXD 修改时间，并关闭后重新打开核对内容。成功后改回日常间隔。

未命名地图测试：在活动数据框中添加至少一个测试图层，等待定时保存，再从备份文件夹打开生成的 MXD。空白未命名地图会跳过定时保存；“立即保存”可以触发空白地图副本。

安装失败时，先确认产品是 ArcMap 10.8、`.esriAddIn` 文件关联正常，以及组织的加载项策略允许该插件。不要修改策略来规避管理员设置。更多步骤见 [Esri 加载项文档](https://desktop.arcgis.com/en/arcobjects/latest/net/AdvancedConcepts.htm)。

## v1.1.0 自定义间隔

在工具栏的间隔框直接输入并按 **Enter**：

| 输入示例 | 保存间隔 |
| --- | --- |
| `5秒` / `10s` / `15` | 5 / 10 / 15 秒；纯数字按秒 |
| `2分` / `5分钟` / `3m` | 2 / 5 / 3 分钟 |
| `1.5分钟` / `1分30秒` / `1m30s` / `01:30` | 90 秒 |
| `1小时` / `1h20m` / `1:02:03` | 1 小时 / 80 分钟 / 1 小时 2 分 3 秒 |

也可选择“自定义设置...”或“设置”，分别填写小时、分钟、秒，或使用 5 秒至 10 分钟的快捷按钮。保存设置后重新开始倒计时。

- 范围 **1–86,400 秒**；默认仍为 300 秒，不会自动改成高频保存。
- 正小数换算为秒后四舍六入、恰好半秒取偶数（例如 `2.5` → 2 秒，`3.5` → 4 秒），然后限制到有效范围；正数不足 1 秒取 1 秒，超过 24 小时取 24 小时。设置窗口中超过 24 小时会要求重新输入。
- 冒号格式为 `mm:ss` 或 `hh:mm:ss`，后续字段必须是 0–59；零、负数、无穷值和非法文本不改变当前间隔。
- 小数点使用 `.`；支持英文 `hours/minutes/seconds` 及常见缩写。
- 从 v1.0.0 升级保留原分钟间隔并转为秒；已有 `IntervalSeconds` 时优先使用秒字段。升级无需删除配置。
- 安装新版后须重启 ArcMap，已运行的进程不会自动换用新 DLL。发布说明见 [v1.1.0](docs/yushang_release_v1.1.0.md)。

## 默认设置与文件位置

| 设置 | 默认值 |
| --- | --- |
| 启动时自动开启 / 当前启用 | 开启 / 开启 |
| 保存间隔 | 5 分钟 |
| 未命名地图副本 | 开启 |
| 已命名地图历史副本 | 关闭 |
| 每组备份保留数量 | 5 |
| 保存要素编辑 | 关闭 |
| 状态栏提示 | 开启 |

- 配置：`%APPDATA%\ArcGIS108AutoSave\config.xml`
- 日志：`%APPDATA%\ArcGIS108AutoSave\autosave.log`；超过约 512 KiB 时轮转为 `.old`。
- 默认副本目录：Windows“文档”文件夹下的 `ArcGIS\AutoSaveBackups`，以系统实际文档位置为准，可在设置中修改。
- 启动时自动开启为选中状态时，上一次的暂停不会延续到下一次启动。若需保持暂停，请同时取消该选项。

## 保存和恢复的边界

- **MXD 副本不是数据集备份**：它保存地图配置和数据引用，不包含图层的原始数据。移动、删除数据或改变相对路径后，副本可能需要重新连接数据源。参见 [Esri：保存地图](https://desktop.arcgis.com/en/arcmap/10.7/map/working-with-arcmap/saving-a-map.htm)。
- 普通自动保存会覆盖原 MXD。历史副本是保存后的副本，不是覆盖前快照；需要版本保留时，先开启历史副本功能。
- 可选的编辑会话保存调用 `StopEditing(true)` 后重新 `StartEditing`，可能清空撤销/重做记录。复杂数据库、版本化编辑场景尚未验证。
- 定时保存的忙碌检测不适用于手动“立即保存”；未命名地图判断仅看活动数据框，不遍历其他数据框或布局元素。
- 备份按名称前缀共享保留配额：同名 MXD、多个未命名地图可能互相挤占备份。时间戳精度为秒，多实例同时保存也可能冲突。
- 日志和配置可能含本地文件路径。提交 Issue 前请移除个人路径、数据名称和其他私密信息。

恢复时先将所需备份复制到其他位置，再在 ArcMap 中打开，并另存为正式工作文件。卸载插件不会删除配置、日志或备份；在加载项管理器中卸载后重启 ArcMap。

## 从源码构建

前提：Windows PowerShell 5.1、.NET Framework 编译器，以及本机安装的 ArcGIS Desktop 10.8 对应 .NET 程序集。脚本引用 GAC 中的 `10.8.0.0` 程序集，不下载或分发 Esri SDK。10.8.1、10.8.2 和其他版本未验证。

```powershell
git clone https://github.com/junhai-geo/arcmap-autosave.git
cd arcmap-autosave
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_build.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_verify.ps1 -YushangPackage
```

成功时输出 `BUILD PASS`、`CONFIG PASS`、`MANIFEST PASS` 和 `PACKAGE PASS`；产物为根目录下的 `AutoSave108.esriAddIn`。默认只构建，不安装，不关闭 ArcMap，不修改用户配置。

自动检测失败时，明确指定安装目录；缺少引用时安装匹配的 .NET 组件后重试：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\yushang_build.ps1 -YushangArcGISHome 'C:\Program Files (x86)\ArcGIS\Desktop10.8'
```

构建并安装使用 `-YushangInstall`。保留的 `build_and_install.ps1` 会重新绘制工具栏图标并默认安装，添加 `-YushangBuildOnly` 可只构建。

无 ArcGIS 的 Windows 环境可运行 `yushang_verify.ps1`，执行不依赖 SDK 的配置和清单测试；这不是 ArcMap 运行时测试。

## 项目结构

```text
src/                    插件逻辑、配置、工具栏和设置窗口
Images/                 程序绘制的工具栏图标
Config.xml              Esri Add-In 清单
tests/                  不依赖 ArcGIS 的配置测试
docs/                   验证记录及发布说明
yushang_build.ps1        自动定位安装目录、构建、打包，可选安装
yushang_verify.ps1       配置、清单、安装包一致性校验
build_and_install.ps1   图标重绘及构建安装入口
```

## 贡献与许可

欢迎提交 [Issue](https://github.com/junhai-geo/arcmap-autosave/issues) 或 Pull Request。请注明 ArcMap 完整版本、操作步骤、预期与实际结果，并附去除私密路径后的日志。新增自有代码标识符使用 `yushang` 前缀；保持既有 ArcGIS ID 和 XML 配置字段兼容。

本项目代码与自行绘制的图标采用 [MIT License](LICENSE)。ArcGIS、ArcMap 和 ArcObjects 属于 Esri 产品；其安装文件及 SDK 程序集不包含在仓库或发布包中，仍适用各自条款。本项目独立维护，不是 Esri 官方插件。初版开发使用 Gemini/Antigravity 辅助，开源整理与发布使用 Codex 辅助；聊天记录及本机运行数据不随项目发布。
