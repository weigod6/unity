# Unity 开发交接书：巨人时刻 M0

- 交接日期：2026-12-07（Asia/Shanghai）
- 基线标识：`M0-HANDOFF-20261207`
- 交出职责：此前由项目管理会话完成的 Unity M0 工程实施、桌面构建与脚本化验证。
- 接收职责：专门 Unity 开发会话负责后续 Unity 实现、缺陷修复、工程维护、测试和构建。
- 本文性质：**既有成果的交接，不是要求重新从零搭建，也不是授权立即扩展全部功能。**

## 1. 一分钟结论

当前已经存在一个可编译、可独立启动并渲染的 Windows 几何体原型。玩家成为巨人，在微缩城市中对抗一只怪兽；世界时间随玩家动作推进，支持拳击、前臂格挡、一次光线，以及胜负、暂停和重开。

**工程基线已完成，体验验收尚未完成。** 已有测试主要通过显式注入姿态验证真实战斗代码；没有做过真人键鼠完整通关，也没有 VR 头显验收。不能把“9 个 PlayMode 测试通过”描述为“VR 已适配”。

后续第一件事是接管并复核这一基线、安排真实键鼠试玩和问题回报，而不是换引擎、升级依赖、重写架构或接入最终美术。

## 2. 权威位置、环境与阅读顺序

### 2.1 只维护这一份工作工程

| 内容 | 位置 |
| --- | --- |
| 工作区 | `D:\tiganGAME` |
| Unity 项目根目录（Hub 添加这个目录） | `D:\tiganGAME\Game` |
| 已安装编辑器 | `C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe` |
| 编辑器版本 / revision | `6000.6.12f1 / ab2f669eaf9f` |
| 入口场景 | `D:\tiganGAME\Game\Assets\GiantMoment\Scenes\M0.unity` |
| 桌面可执行文件 | `D:\tiganGAME\Game\Builds\Windows\GiantMoment.exe` |
| 用户试玩入口 | `D:\tiganGAME\Play-Demo.cmd` |
| 编辑器入口 | `D:\tiganGAME\Open-Unity.cmd` |
| Blender（本阶段不用） | `D:\Blender\blender.exe` |
| Python（可用于结构检查） | `D:\anaconda3\python.exe` |

此前可视化临时目录中的工程属于旧副本。**不要到 `C:\Users\zhao wei\.codex\visualizations\...` 中继续开发，也不要用旧 zip 反向覆盖当前工程。**

交接时工作区根目录和 Game 下均没有 `.git`；尚无提交号可作为交接基线。快照与文件 SHA-256 见 `D:\tiganGAME\deliverables\handoff\M0-HANDOFF-20261207.json`。版本控制建立作为后续管理事项，不在本次文档交接中自动执行。

### 2.2 新会话按这个顺序读

1. 本交接书。
2. [当前事实与验收记录](D:/tiganGAME/docs/04-implementation-status.zh-CN.md) 和 [机器可读验证结果](D:/tiganGAME/Game/VALIDATION.json)。
3. [工程运行说明](D:/tiganGAME/Game/README.zh-CN.md)。
4. [项目范围](D:/tiganGAME/PRODUCT.md)、[视觉约束](D:/tiganGAME/DESIGN.md)。
5. [协作分工与任务单](D:/tiganGAME/docs/06-project-coordination.zh-CN.md)。
6. 入口场景、下文列出的代码与测试。

`docs/01-project-definition.zh-CN.md` 是已确认方向；`docs/02-minimal-demo-technical-plan.zh-CN.md` 保留初始方案，旧 Unity 6000.3 选型不是当前安装要求。**实际实现与现有证据优先于初始方案中的未实现设想。** 若发现文档与代码矛盾，先记录并回报，不自行改变产品范围。

## 3. 用户已确认的产品决策

- 主题：奥特曼式巨人对抗怪兽。玩家本人是巨人，不是操纵屏幕里的第三人称角色。
- 玩法参考 SUPERHOT VR：观察、缓慢时间中的决策、动作推进时间、短战斗。
- 视角与场地：第一人称、微缩城市、固定战区，无大地图自由漫游。
- 三类攻击/防御：拳击、前臂格挡、姿势确认的光线。
- 最终小 demo：一个场景、一种怪兽外观、三轮战斗。
- 当前 M0：只实现单场战斗；三轮目标没有取消，也不能声称已实现。
- 当前全部美术用简单几何体与程序材质占位；后续希望由 GPT ASTRA 操控 Blender 制作资源，当前未执行该资产生产链路。
- 暂不做飞行、踢击、变身、城市大规模破坏、多人、全身追踪。
- 用户会编程，但没有游戏开发经验；按现有记录尚无头显，接收时确认环境是否发生变化。
- 后续 VR 设备、PCVR 还是一体机尚未确定；不要默认为 Quest Android，也不要把 Windows OpenXR 配置当作所有平台适配。

## 4. 实际交付与证据边界

本次交接仅核对已有文件和报告，**未因写交接书重新运行 Unity 全套测试**。以下是前一轮实施留下的实际通过结果：

| 项目 | 交接基线结果 | 证据 |
| --- | --- | --- |
| 独立 C# 核心规则 | 46/46 断言通过 | `D:\tiganGAME\deliverables\core-test-results.txt` |
| Unity 导入、包解析、完整编译 | 通过 | `deliverables\validation\import-2.log`、最终构建日志 |
| Unity EditMode | 1 个测试包含 46 条共用规则断言，通过 | `deliverables\validation\editmode.xml` |
| Unity PlayMode | 9/9 场景集成用例通过 | `deliverables\validation\playmode.xml` |
| Windows x64 Mono 开发构建 | 成功，退出码 0 | `deliverables\validation\build-windows.log` |
| 独立程序脚本化检查 | 12 项通过，退出码 0 | `deliverables\validation\player.log`、`player\smoke-result.json` |
| 实际渲染 | 5 张 1440×900 Unity 截图；已查看实际画面 | `deliverables\validation\player\*.png` |
| 结构检查 | 0 失败 | `deliverables\validation\structure.txt` |
| 真人键鼠完整通关 / 手感 | **未执行** | 接收后最高优先级验收缺口 |
| OpenXR 头显 / 控制器 / 舒适度 / 帧率 | **未执行** | 需要设备及平台决策 |

上表中相对证据路径均以 `D:\tiganGAME` 为根。

关键限制：

1. EditMode 的 46 条断言与独立 C# 检查是共用规则，不是两组独立的 46 条用例。
2. PlayMode 与独立程序 smoke 采用注入 `HeroFrame`，不是操作系统键鼠事件，也不是物理控制器。部分姿态标记和速度直接提供，不能证明真实输入采样、姿势识别链路与手感都正确。
3. smoke 为了快速跑流程，会使用明确标记的时间快进与直接摆放怪兽/手部。它不证明玩家能够靠正常输入完整通关。
4. 本机实际渲染检查使用 Direct3D 11 / RTX 4060 Ti；`targetFrameRate=90` 是目标设置，不是测得 VR 90 FPS。
5. 黑图问题：隐藏的 Windows 试玩窗口曾跳过绘制，逻辑通过但截图全黑；最终用可见窗口重新运行并通过非黑检查。不得使用旧黑图或仅检查文件存在来宣称画面通过。
6. 默认不启用 XR 启动。保留的 OpenXR 配置入口是实验功能，不是已验收能力。

## 5. 当前工程和技术架构

### 5.1 实际依赖（不要无任务升级）

| 依赖 | manifest 版本 |
| --- | --- |
| Input System | 1.20.1 |
| Universal RP | 17.6.0 |
| Test Framework | 1.8.0 |
| XR Interaction Toolkit | 3.6.1 |
| XR Management | 4.7.0 |
| OpenXR | 1.19.0 |

`Game\Packages\manifest.json` 和 `packages-lock.json` 均已存在。XRI 保留作后续交互基础，**当前没有使用其完整抓取模板，也没有导入/验收其官方模拟器样例**。桌面训练输入为自定义实现；真实 XR 为低层 `InputDevices` 适配器。

### 5.2 文件地图

下列目录统一位于 `D:\tiganGAME\Game\Assets\GiantMoment`：

| 文件/目录 | 职责与接手注意事项 |
| --- | --- |
| `Scenes\M0.unity` | 仅含入口对象与 DemoBootstrap。城市、灯光、手、怪兽在 Awake 程序生成。编辑模式看不到完整场景不是资源丢失。 |
| `Core\CombatRules.cs` | 不依赖 Unity。Vec3、扫掠球碰撞、MotionClock、StrokeGate、BattleSession、BeamPose。运行时与测试使用同一份。 |
| `Runtime\DemoBootstrap.cs` | 场景编排、怪兽状态机、弹道、伤害、反馈、重开、暂停和焦点丢失。后续可能成为拆分点，但不要求接手即重写。 |
| `Runtime\HeroInput.cs` | 桌面键鼠与 XR InputDevices → HeroFrame；头/手姿态采样、速度估计、桌面拳击动画、姿势判断。 |
| `Runtime\GeometryWorld.cs` | 程序生成城市、英雄手/臂、分件怪兽、材质、灯光、相机。最终资产替换要保留/明确迁移玩法挂点。 |
| `Runtime\DemoConfig.cs` | 原型可调参数。场景里序列化值存在时优先核对，不要只改类字段默认值。 |
| `Runtime\GameHud.cs` | 桌面 IMGUI 引导/诊断；XR 临时 TextMesh。英文游戏文本，中文说明在 README。 |
| `Runtime\PrototypeAudio.cs` | 程序生成音效，无外部音频资产。 |
| `Runtime\DevelopmentSmoke.cs` | 仅 Editor/Development Build；显式 `--smoke-test` 启动，注入姿态、截图、结果 JSON、自动退出。正常试玩不带该参数。 |
| `Editor\ProjectSetup.cs` | 首次导入准备 URP、场景入口菜单、Windows 构建、实验性 OpenXR 配置。 |
| `Tests\EditMode` | 共用核心检查 + NUnit 包装。 |
| `Tests\PlayMode\EncounterTests.cs` | 9 个真实 Unity 对象集成用例，通过注入帧而非实际设备驱动。 |

其他关键目录：

- `Game\Assets\GiantMoment\Generated\Settings`：实际 URP renderer/pipeline 资产，不是可以随意丢弃的无用文件。
- `Game\Assets\XR`、`Game\Assets\XRI`：Unity 包生成的设置。资产存在不代表 XR loader 已启用；模拟器自动实例化目前关闭。
- `Game\tools`：核心检查、结构检查、打开工程、Unity 批量测试/构建脚本。
- 5 个程序集：Core、Runtime、Editor、EditMode Tests、PlayMode Tests。Core 不依赖 Unity，Editor 不进入玩家构建。新增程序集时同步修订结构检查器，当前检查器固定数量为 5，并检查 XRI/URP 固定版本。

### 5.3 时钟与测试入口——必须保留的约束

```text
真实键鼠 / XR 设备
  → HeroInput.Sample(realDelta, playing)
  → HeroFrame（姿态 / 速度 / 意图 / 有效性 / 姿势结果）
  → DemoBootstrap.AdvanceFrame(frame, realDelta)
  → MotionClock → worldDelta
  → 怪兽状态 / 移动 / 弹道 / 伤害
  → GameHud / 几何体表现 / 音效
```

- 全局 `Time.timeScale` 保持 1；不靠修改它实现核心慢时间。
- 头手、输入、菜单走真实时间；怪兽移动、警告计时与弹道走自定义 worldDelta。
- 命中闪烁、短时声音等事件反馈故意走真实时间，以保证可读性。
- 没有依赖动态刚体、root motion 或复杂粒子驱动核心战斗。后续引入 Animator/物理/粒子时，必须明确其时间归属和暂停行为。
- `UsesExternalFrames` 默认 false；正常 Update 自己采样输入。测试/smoke 才接管。不要把注入模式当作正常输入修复手段。
- `AdvanceFrame` 保留为可测试边界；生产姿势/速度主要在 HeroInput 计算，绕过它的测试有明确覆盖缺口。
- 跟踪无效时冻结战斗，焦点丢失触发暂停；具体设备表现仍未验收。

### 5.4 战斗与参数基线

- 玩家 3 HP，怪兽 4 HP；拳击 1 伤害，光线 2 伤害，一轮光线 1 次。
- 拳击要求意图、速度阈值、向目标推进和扫掠接触；同一 Stroke 不能逐帧重复扣血。XR 握持释放后重新武装。
- 怪兽顺序：预警 → 两发远程（每发有间隔）→ 接近 → 近战预警/攻击/恢复循环。
- 弹道用线段扫掠判定，按最近接触决定先被格挡还是击中头/胸，避免高速穿透和先后错误。
- 光线需要近胸双手姿势 + 触发；桌面 F 模拟姿势，点击发射，预览线辅助瞄准；不是手势识别模型。
- 默认最慢世界倍率 0.025，满速动作阈值 0.85，响应 12，弹速 0.95，接近速度 0.65；均为原型参数，尚未正式平衡。
- 桌面默认视角向下 10°；待机手部已抬高，避免双拳被底部 HUD 遮住。
- `Space` 是明确标记的调试正常时间覆盖；不能要求玩家必须用它才能完成核心流程。

## 6. 启动、复验和证据保存

### 6.1 正常试玩

在资源管理器打开 `D:\tiganGAME`，双击 `Play-Demo.cmd`。按 Enter 开始。

| 输入 | 行为 |
| --- | --- |
| 鼠标 / WASD / C | 观察 / 有限位置调整 / 按住下蹲 |
| 左键 / Q | 右拳 / 左拳 |
| 按住右键 | 格挡远程弹；不是近战无敌盾 |
| 按住 F + 左键 | 准备并发射光线，一轮一次 |
| Esc / R / Enter | 暂停释放鼠标 / 重开 / 开始或恢复或结束后重试 |
| Tab / Space | 诊断 / 调试快进 |

### 6.2 核心与结构检查（不需要打开 Unity）

```powershell
Set-Location 'D:\tiganGAME\Game'
.\tools\Test-Core.ps1
& 'D:\anaconda3\python.exe' .\tools\validate_project.py
```

### 6.3 Unity 测试与构建

执行前确认 **这个 Game 工程没有被另一个 Unity 主进程打开**。可以让其他工程保持打开，不要杀掉用户未保存的编辑器。先保存/归档旧验证日志，因为脚本会覆盖固定名称输出。

```powershell
Set-Location 'D:\tiganGAME\Game'
.\tools\Validate-Unity.ps1 -Build
```

结果位于 `D:\tiganGAME\deliverables\validation`：`editmode.xml`、`playmode.xml`、相应 log、`build-windows.log`。脚本在非零退出码时抛错；不能忽略退出码、只凭看见 exe 就记为通过。只运行测试可去掉 `-Build`。

Unity 菜单：`Giant Moment → Prepare M0 Project`、`Play M0`、`Build Windows Desktop`。构建输出是完整的 `Game\Builds\Windows` 目录，不能只拷贝 exe。不要默认改成 IL2CPP 或 Android。

### 6.4 独立程序 smoke（需要可见试玩窗口）

```powershell
$exe = 'D:\tiganGAME\Game\Builds\Windows\GiantMoment.exe'
$args = '-force-d3d11 -screen-fullscreen 0 -screen-width 1440 -screen-height 900 --smoke-test D:\tiganGAME\deliverables\validation\player -logFile D:\tiganGAME\deliverables\validation\player.log'
$p = Start-Process -FilePath $exe -ArgumentList $args -WindowStyle Normal -PassThru
$p.WaitForExit()
$p.ExitCode
```

这是专门进行可见渲染检查的交互式试玩程序，不是普通后台助手。通过条件：退出码 0、`smoke-result.json` 为 passed、日志没有 SMOKE FAIL、5 张截图确实渲染且人工检查关键画面。截图名为 `01-ready`、`02-guard`、`03-defeat`、`04-victory`、`05-gameplay`。该流程自动退出，不是给用户正常游玩的启动命令。

新增迭代先使用归档或新的证据目录，再更新 `Game\VALIDATION.json`。未重测的项不能沿用旧 passed 充当本次结果；写明证据属于哪个代码基线。

## 7. 已踩过的坑，不要重新引入

| 问题 | 当前处理 |
| --- | --- |
| 原工程 6000.3，实际安装 6000.6 | 已迁移到 6000.6.12f1，并保留真实解析的 lock 文件。不要自动降级。 |
| OpenXRSettings 不提供旧代码里的 features 访问方式 | 使用 GetFeatures；XR Management 键使用 settingsKey。以本工程已编译实现为起点。 |
| 无键盘设备时头部落到世界原点 | HeroInput 保留中性头手姿态并把输入标为无效。 |
| 构建时内部 GUI/Text Shader 为 DontSave，导致写 unity_builtin_extra 失败 | 从强制 included shader 列表移除该内部 shader；不要为了 TextMesh 又把它强行加入。首轮失败日志已保留。 |
| URP 中设置 Camera.stereoTargetEye 报警告 | 已移除该无效设置。后续 XR 按 URP 相机路径正确配置。 |
| 隐藏窗口截图全黑 | 用可见独立程序重新检查，不以逻辑断言替代渲染证据。 |
| 场景看似只有一个对象 | 设计如此：世界在 Awake 程序生成。不要误判并重复造一套场景。 |
| 想用整体 timeScale 快速实现慢动作 | 与真实头手输入解耦约束冲突；必须先说明迁移理由并由项目管理/用户确认。 |

## 8. 接手第一轮任务：UNITY-001

状态：建议首个任务，尚未在新会话下达；以下步骤仅在用户或项目管理明确下达任务后执行。

**目标：确认能接续开发，补齐真实桌面输入验收缺口，形成可追踪问题单。**

1. 阅读文档、检查版本与工程位置，核对快照哈希；若有差异先记录，不能直接还原覆盖。
2. 回报接手理解：已完成、未验收、最大风险、拟检查顺序。只需确认新情况，不再重复询问已经确认的玩法方向。
3. 在不改变玩法/依赖的前提下复验编译、现有测试与构建，保留新的结果和退出码。需要激活/用户关闭工程时明确请求用户处理，不绕过。
4. 对接真实键鼠试玩。若无法安全或可靠控制真实输入，应请用户按任务单中的清单试玩，保留未完成状态；不要把注入帧当成已经手动通关。
5. 只修复已复现的启动、输入或战斗阻塞缺陷；每项变更尽量小，修复后回归。遇到核心机制或范围变化先交项目管理确认。
6. 提交统一格式回报及证据路径，等项目管理安排下一任务。不自行开始三轮内容或资产重构。

完整验收清单、回报模板、后续优先级见 [协作与任务单](D:/tiganGAME/docs/06-project-coordination.zh-CN.md)。

## 9. 修改权限与交付要求

Unity 会话主要维护 `Game` 工程、Unity 相关测试/工具、构建与验证证据，以及自己的开发回报。产品范围、里程碑、跨美术接口变更交项目管理会话统筹。

- 保留 `.meta`、稳定 GUID 和场景入口；移动资源要连同 meta 处理。
- 不手工修改 `Library`、`Temp`、包缓存源码来掩盖问题；不删除整个工作区或覆盖旧证据。
- 不在另一个会话同时写同一份 Unity 工程；共享文件冲突先停下协调。
- `README`、`VALIDATION.json` 与代码保持一致，明确哪些测试没有执行。
- 不把“没有报错”“可打开场景”“有截图文件”当作完整验收。
- 后续拆分代码、替换美术时，保留可测的时间/战斗规则和可运行的桌面回归通路。
- 交付至少包含：改动文件、行为变化、实际测试与未测项、证据、风险、下一步建议；不要只回复“已完成”。
