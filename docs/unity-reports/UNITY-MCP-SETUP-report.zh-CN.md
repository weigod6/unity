# UNITY-MCP-SETUP：Unity MCP 接入回报

## 1. 基本信息

- 日期/时区：2026-12-07（Asia/Shanghai）。执行：本 Unity 专项聊天。
- 授权范围：只安装、配置、验证 Unity MCP；不改玩法、不升级现有依赖、不构建、不推送 GitHub。
- 状态：**原生 Codex → MCP → Unity 连接验证完成，临时脚本已清理；附设置差异与遥测注意事项，待用户验收。**
- 当前工程：`D:\tiganGAME\Game`；Unity `6000.6.12f1`；实例 `Game@796b385cfef56c23`。
- 接手基线：`M0-HANDOFF-20261207`。任务开始时 107 个工程文件、13 个历史证据、3 个交付物哈希匹配。
- 无工作区 Git 提交基线；未初始化、连接或推送用户的 GitHub 仓库。
- 证据：[任务目录](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP)。没有生成新构建。

## 2. 变更摘要

**未修改运行时代码、核心规则或入口场景。** 安装新增第三方工具包及验证脚本；不是玩法任务。

| 文件绝对路径 | 具体变更 | 影响/边界 |
| --- | --- | --- |
| `D:\tiganGAME\Game\Packages\manifest.json` | 新增 MCP 本地包引用 | 原有直接依赖和值全部保持不变 |
| `D:\tiganGAME\Game\Packages\packages-lock.json` | 新增 MCP 与 Newtonsoft JSON 两项 | 原有 lock 条目整体保持不变；没有升级原有依赖 |
| `D:\tiganGAME\Game\Packages\com.coplaydev.unity-mcp` | 嵌入 MCP for Unity 10.3.0 | 744 个上游文件最终哈希仍一致；额外补入 MIT LICENSE.md 与 meta |
| `C:\Users\zhao wei\.codex\config.toml` | 新增 `unity_tiganGAME` HTTP MCP 项 | 移除此新增项后，TOML 语义与原配置一致；未改写其他客户端配置 |
| `D:\tiganGAME\deliverables\tooling\unity-mcp-v10.3.0` | 固定版本源码及隔离 Server 环境 | 不修改系统 Python 已安装包 |
| `D:\tiganGAME\Game\tools\Verify-UnityMcp.py` | 新增只读 SDK 探针 | 不 Play、不保存场景、不运行测试或构建；修正 SDK 资源结果的 `contents` 字段读取 |
| `D:\tiganGAME\Game\Assets\UnityMcpSetup` | 安装期临时 Editor 脚本，现已通过 MCP 删除 | 目录、关联 meta 与安装标记均已清理；脚本归档留作证据 |
| `D:\tiganGAME\Game\ProjectSettings\PackageManagerSettings.asset`、`D:\tiganGAME\Game\ProjectSettings\URPProjectSettings.asset` | 打开/导入工程后新增的编辑器设置文件 | 不在原 107 文件基线；保留并记录，不自行清除 |
| 本报告与任务证据目录 | 更新最终结果及差异 | 原有 VALIDATION.json 和历史验证产物未覆盖 |

来源：CoplayDev MCP for Unity，标签 `v10.3.0`，固定提交 `aa5fc638d623f56178d50329d9ad8c541a57fe66`。UPM Git 拉取遭遇连接重置后，改用相同提交的嵌入包；没有使用浮动分支或升级 Unity。

插件声明 Newtonsoft 最低版本 `3.0.2`，**UPM 最终为这个新增依赖解析到 `3.2.2`**，并非此前准备阶段预计的 `3.0.2`。现有 Test Framework 仍为 `1.8.0`，其他已有依赖亦未变化。最终依据是 [file-audit-final.json](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/file-audit-final.json)。

### 原有渲染设置的额外差异

最终 107 个原工程文件中，102 个保持原哈希，5 个有差异：除上述 manifest / lock 外，还发现下列 3 项。它们是在编辑器打开/导入后观察到的，**不能将具体触发者或影响一概当作已证实；没有执行自动还原**。

| 文件 | 实际差异 | 证据 |
| --- | --- | --- |
| `D:\tiganGAME\Game\Assets\UniversalRenderPipelineGlobalSettings.asset` | `m_RuntimeSettings.m_List` 由 16 个引用变为 `[]`；其他文本不变 | [diff](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/UniversalRenderPipelineGlobalSettings-editor-import.diff) |
| `D:\tiganGAME\Game\ProjectSettings\GraphicsSettings.asset` | `m_LightsUseLinearIntensity`、`m_LightsUseColorTemperature` 均由 0 变为 1 | [diff](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/GraphicsSettings-editor-import.diff) |
| `D:\tiganGAME\Game\ProjectSettings\QualitySettings.asset` | 一个质量档的 `antiAliasing` 由 2 变为 4 | [diff](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/QualitySettings-editor-import.diff) |

基线原字节已从原源码 zip 读取，并验证匹配交接哈希后单独保存至证据 `before/Game/...`；没有用旧包覆盖当前工程。渲染效果是否受影响，本任务未进入 Play 或构建验证，不能承诺完全不变。

## 3. 实际验证

| 层级 | 本次结果 | 操作与证据 | 边界 |
| --- | --- | --- | --- |
| 包与源码来源 | 通过 | 744 个上游文件逐一哈希；`package-provenance.json`、`file-audit-final.json` | 没有修改插件源码 |
| Server 隔离安装 | 通过，退出码 0 | `uv sync --frozen --no-dev`；`server-installation.json` | 安装环境版本不冒充当前 UI 启动进程的全部运行时依赖版本 |
| HTTP 与绑定 | 通过 | `/health`：healthy / 10.3.0；仅 `127.0.0.1:8080` 监听 | 不是公网或局域网服务 |
| 当前聊天原生 MCP | 通过 | 列举资源、绑定指定实例，读取 project/info、editor/state，调用 scene/package 工具 | [native-mcp-verification.json](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/native-mcp-verification.json)；不是仅配置成功 |
| SDK 独立端到端复核 | 清理前、后均通过，退出码 0 | [probe-03](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/mcp-probe-03-before-cleanup.json)、[probe-04](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/mcp-probe-04-after-cleanup.json) | 工程路径匹配 `D:/tiganGAME/Game`；保留早期失败证据 |
| 场景/层级 | 通过，只读 | M0 场景已加载、`isDirty=false`；一个入口根对象 `Giant Moment M0` / DemoBootstrap | 完整城市由 Awake 创建，编辑态没有完整城市不是资源丢失；未启动它 |
| 编译与清理后状态 | 通过就绪检查 | 删除临时脚本后发生正常脚本编译/域重载；最终 idle、ready、非 Play、无测试运行 | 不等于做过干净全量编译或玩家构建 |
| Console / 日志 | 读取成功；连接后未检出新的错误 | 原有连接失败保留在 Editor.log；按首次 Session connected 后区间扫描，无新增错误匹配；清理后 Console 读取返回 0 条 | [console-log-audit.json](D:/tiganGAME/deliverables/validation/UNITY-MCP-SETUP/console-log-audit.json)；未执行 Console clear，也不声称历史无错误 |
| 原有依赖与配置保护 | 通过，有渲染设置差异单列 | 原 manifest 项、原 lock 全条目不变；原 Codex 配置语义不变 | 最终文件审计为准，不使用导入前审计代替最终结果 |
| 独立 C#、工程结构测试、EditMode、PlayMode、Windows 构建、smoke、真实键鼠、XR | **本次全部未运行** | 本任务不要求这些测试，也未调用相关执行入口 | 历史 46 条规则、1 个 EditMode、9 个 PlayMode、12 项 smoke 仅继承交接记录，变更后未重测 |

## 4. 问题记录

| 问题 | 状态及处理 |
| --- | --- |
| UPM Git 拉取连接被重置 | 已采用同一固定源码的嵌入包解决；原始错误留存 |
| 自动启动进程命令被环境策略拒绝 | 没有绕过；用户手动启动 Unity/服务后连接成功 |
| 首次探针连接失败 | `mcp-probe-01.json`：当时服务器未监听；后续复验已通过 |
| 第二次 SDK 探针失败 | 握手已成功，但辅助脚本误读 ReadResourceResult.content；修正为 contents 后 probe-03/04 均通过，不是 Unity 断线 |
| 三个渲染设置文件出现差异 | 已归档原字节与 diff，保留当前文件；尚未获准处理，也未验证视觉影响 |
| 遥测未完全关闭 | MCP 读取 EditorPrefs 确认编辑器端关闭；但 `manage_editor(telemetry_status)` 返回的是 **Python 服务端状态，当前 true**。两者不是同一个开关。未修改上游代码或重启用户服务来掩盖差异 |

当前不需要用户额外操作即可继续使用本聊天的 Unity MCP。若要求服务端也关闭遥测，需要在启动服务前设置其支持的 `UNITY_MCP_DISABLE_TELEMETRY=1` 并重启相应服务，再用 MCP 复核为 false；这一步**尚未实施，不描述成已经关闭**。启动环境变更必须落到实际服务进程，单改 Codex HTTP 客户端配置不会影响服务端。

## 5. 真实输入验收与用户反馈

- A01–A14、真人键鼠通关、XR 设备跟踪和舒适度：本次全部未测。
- 本次用户反馈为“已启动”；没有游玩反馈，不作为玩法验收证据。
- 未切换平台、启用 XR loader、进入 Play Mode 或运行游戏；未执行 UNITY-001。

## 6. 回滚、风险与交付物

- 工程备份：证据 `before` 内包含原 manifest、lock、ProjectVersion、EditorBuildSettings、107 文件哈希、EditorPrefs 及上述 3 个设置的哈希核验基线原字节。
- 全局配置备份：`C:\Users\zhao wei\.codex\config.toml.before-unity-mcp-20261207.bak`。保持在配置目录，不将其他私有配置/凭据复制到工程。
- 临时脚本删除前，检查了绝对目标、完整文件清单、归档哈希；经 `manage_asset.delete` 清理精确目录及 meta；安装标记也已删除。归档脚本与失败探针保留。
- 回滚需先停止使用本连接、确认工程是否有后续编辑，再只撤销 MCP 新增项与相关 EditorPrefs；不能覆盖整个全局配置或用旧源码 zip 覆盖工程。`codex mcp remove unity_tiganGAME` 可单独删除客户端项；本次没有执行回滚。
- 13 个原证据与 3 个交付物哈希仍一致，`Game/VALIDATION.json` 未变。旧源码 zip 不含 MCP 接入，不能当成当前完整工程镜像；旧 Windows 构建仍是历史构建，不是本次重新构建。
- 没有初始化 Git、创建提交或推送。没有更新 Unity/已有包版本，没有调用批量构建。
- MCP 原生工具已具备编辑能力，但本次只执行连接核验与精确临时安装资源清理。后续修改、Play、测试、构建必须受新任务范围约束。

## 7. 请求项目管理决策

- 请求验收 **Unity MCP 安装、配置与连接验证**；不请求验收玩法、画面或头显能力。
- 请后续确认是否保留/复核三个渲染设置差异，以及是否安排服务端遥测关闭与重启复验；当前连接不受这两项阻塞。
- **等待明确下一任务，不自动开始 UNITY-001、玩法修改、GitHub 仓库接入、测试或构建。**
