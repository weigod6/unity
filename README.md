# unity

巨人时刻（Giant Moment）的 Unity 源工程与开发交接仓库。

## 打开工程

1. 克隆本仓库，在 Unity Hub 中添加 **`Game/` 文件夹**，不是仓库根目录。
2. 使用工程指定的 **Unity 6000.6.12f1** 打开，等待 Package Manager 导入和脚本编译。
3. 打开 `Game/Assets/GiantMoment/Scenes/M0.unity`。

Windows 本机也可使用 `Open-Unity.cmd`；如果编辑器安装位置不同，需调整其中的本机路径。不要为打开工程而自动升级 Unity 或包版本。

M0 使用运行时几何体生成：编辑状态下场景只有启动对象是预期行为；城市、怪兽、相机和双手在运行时创建。是否运行游戏、修改玩法或构建，应按当前开发任务授权执行。

## 仓库内容

- `Game/Assets/`：核心规则、运行时、场景、编辑器工具及测试源码。
- `Game/Packages/`、`Game/ProjectSettings/`：固定依赖和工程设置。
- `Game/Packages/com.coplaydev.unity-mcp/`：嵌入式 MCP for Unity 10.3.0；保留其 MIT 许可证。
- `Game/tools/`：工程检查和验证工具。
- `docs/`：开发交接、任务约束及 Unity 开发回报。
- `deliverables/handoff/` 和两份小型历史测试文本：历史基线记录，不代表在当前提交上重新测试通过。

## 不提交的本机内容

Unity 的 Library、Temp、Logs、UserSettings、Builds，Python 虚拟环境、下载的 MCP Server 源码、本机诊断日志、可执行构建及 zip 交付包均不进入 Git。

因此，源码克隆不包含可运行的 Windows 构建；`Play-Demo.cmd` 需要本机已有对应构建。旧文档中的本机绝对路径和构建/截图链接是历史环境记录，并不保证在其他电脑存在。

MCP 编辑器插件随源工程提交，但本机服务进程、端口、Codex 配置、凭据及 EditorPrefs 不随 Git 同步。其他电脑需要单独配置 MCP，不能假定连接本仓库就自动接通。

## 开发与验收

- [项目中文说明](README.zh-CN.md)
- [Unity 工程说明](Game/README.zh-CN.md)
- [Unity 开发交接](docs/05-unity-development-handoff.zh-CN.md)
- [项目协作与任务约束](docs/06-project-coordination.zh-CN.md)
- [已有验证记录](Game/VALIDATION.json)
- [Unity 开发回报](docs/unity-reports/)

已有 M0 自动化结果仅是历史基线；真实键鼠体验和 XR 硬件验收仍未完成。Git 初始化和推送不等同于重新测试、构建或玩法验收。
