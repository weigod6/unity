# 巨人时刻 M0：Unity 几何体战斗原型

## 先看当前状态

- 已提供工程、入口场景、程序生成的城市/英雄双手/怪兽、时间规则、拳击/格挡/光线、胜负重试与测试。
- 纯 C# 共用核心规则已在本机编译并通过 46 项检查。
- **已使用 Unity 6000.6.12f1 完成导入、完整编译、EditMode/PlayMode 测试、Windows 构建及独立程序渲染检查。**
- EditMode：1 个测试运行 46 条规则断言；PlayMode：9/9 通过；独立桌面程序：12 个脚本化检查通过，退出码 0。
- 自动化使用注入姿态，尚不等于真人键鼠手感测试，更不等于 VR 头显验收。
- Blender 路径 D:/Blender 已确认；本轮不用 Blender，不需要美术文件。

## 1. 打开或直接试玩

当前使用的编辑器：**Unity 6000.6.12f1**，安装路径：
`C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe`。

工程已迁移到 `D:\tiganGAME\Game`。旧的可视化临时目录不是后续维护入口。

- 直接试玩：外层目录双击 **Play-Demo.cmd**，或运行 `Builds/Windows/GiantMoment.exe`。可执行文件需要与同目录的 Data、MonoBleedingEdge 和 DLL 一起保留。
- 编辑工程：双击外层 **Open-Unity.cmd**，或者在 Hub 中 Add project from disk，选择 **Game** 文件夹。
- 在 Unity 中执行 **Giant Moment → Play M0**。它会准备渲染设置、打开入口场景并进入 Play。
- 点击 Game 视图，按 Enter 或界面按钮开始；Esc 释放鼠标并暂停。
- 首次在另一台机器打开仍需联网解析包，并使用适用的 Unity 许可证。已提交 `Packages/packages-lock.json`。

主要依赖由安装的编辑器迁移并经过实际编译：URP 17.6.0、Input System 1.20.1、Test Framework 1.8.0、XRI 3.6.1、XR Management 4.7.0、OpenXR 1.19.0。

## 2. 键鼠训练模式

| 输入 | 行为 |
| --- | --- |
| Enter | 开始、从暂停恢复、结束后重试 |
| 鼠标移动 | 转头观察，开始后捕获鼠标 |
| WASD | 在有限区域内调整头部/身体位置，不是大地图行走 |
| C（按住） | 下蹲 |
| 鼠标左键 | 右拳 |
| Q | 左拳 |
| 鼠标右键（按住） | 左前臂格挡远程能量弹 |
| F（按住）＋鼠标左键 | 双手进入光线准备姿势后施放，一轮一次 |
| Space（按住） | **调试用正常时间覆盖**，方便检查流程；不是核心机制 |
| Esc | 暂停/恢复，暂停释放鼠标 |
| R | 重置战斗和资源 |
| Tab | 显示动作速度、世界时间、弹道数量等诊断 |

建议先尝试：开始后移动几下，观察时间倍率变化；让能量弹接近，抬臂格挡；怪兽走近后出拳；按住 F 观察瞄准线，再点击发光线。若只想快速检查怪兽流程，可以暂时按住 Space，但它不是玩家动作驱动时间的验收证据。

失败后重试；怪兽生命值为 4、拳击伤害为 1、光线伤害为 2；玩家有 3 次受击机会。以上均为原型可调参数，不是最终平衡结论。

可以在场景根对象的 DemoBootstrap → Settings 中调整最小时间倍率、动作满速阈值、响应速度、弹速和怪兽接近速度。调整前记录原值；这些参数还未经实际手感测试。

## 3. 架构与实现取舍

- CombatRules.cs：不依赖 Unity 的真实时间/战斗/扫掠碰撞/姿势规则；运行时代码直接使用同一份规则。
- HeroInput.cs：桌面训练输入与 Unity XR InputDevices 适配器。
- GeometryWorld.cs：全部几何体与材质，之后可替换为 Blender 视觉资源。
- DemoBootstrap.cs：小场景战斗协调、怪兽状态、弹道、反馈与重试。
- GameHud.cs：操作引导与诊断；XR 暂时使用 TextMesh。
- ProjectSetup.cs：URP 初始化、桌面构建、可选 OpenXR 配置。

**相对前期方案的明确取舍：**为减少无头显起步时的依赖配置，M0 没有自动导入/冒充 XRI 官方模拟器样例，而是写了明确标注的键鼠训练输入。真实 XR 入口读取设备姿态与按钮；XRI 包保留作为后续扩展基础，尚未使用其抓取和完整交互模板。

全局 Time.timeScale 保持 1。怪兽与弹道用 MotionClock.WorldDelta。输入/菜单和命中事件的短时声音/闪烁使用真实时间。没有让未受控 Rigidbody/Animator/粒子暗中按正常速度运行的战斗依赖。

## 4. 测试

不需要 Unity 的共用规则测试（Windows）：

~~~powershell
.\tools\Test-Core.ps1
~~~

使用 Windows 自带 .NET Framework C# 编译器编译 **实际游戏使用的**核心源码，运行 46 项断言。不编译 Unity 运行时，不能证明图形、软件包或 XR 正确。

项目结构检查：

~~~powershell
python .\tools\validate_project.py
~~~

Unity 内：Window → General → Test Runner。EditMode 复用 46 条共用断言；PlayMode 有 9 个集成用例，创建实际 Unity 场景对象，通过注入姿态验证战斗路径。

命令行复验（先关闭本工程的编辑器，其他工程可保持打开）：

~~~powershell
.\tools\Validate-Unity.ps1 -Build
~~~

日志和 NUnit XML 输出到外层 `deliverables/validation`。测试注入不等于真人键鼠手感或 VR 硬件输入验证。

## 5. 桌面构建

菜单 **Giant Moment → Build Windows Desktop**，输出到 Builds/Windows/GiantMoment.exe。它是键鼠训练版，不是已经验证的 VR 发布版。构建与运行结果以 `VALIDATION.json` 为准。

## 6. 后续 XR 验证（现在不要当作已完成）

默认不启用 XR loader，避免没有头显时启动失败。有设备后：

1. 安装并配置相应 OpenXR runtime。
2. 使用菜单 **Giant Moment → Experimental → Enable OpenXR Windows**。目前只提供 Windows 配置入口，不宣称已经适配 Android 一体机。
3. 在 XR Project Validation 中处理实际设备要求。
4. 测试头手跟踪、追踪失效、空间尺度、所有按钮与姿势；按真机结果修正。

当前预设：左手主按钮开始/暂停，右手主按钮重试；握持键＋实际出拳；左扳机＋前臂姿态格挡；双手靠近胸前＋右扳机光线。设备键位和姿势未经真机确认，不作为通用保证。

## 7. 已知限制

- 本机导入、编译、测试、构建及渲染证据见 `VALIDATION.json` 和外层 `deliverables/validation`；XR 真机仍未验证。
- 桌面手部动作是动画化输入近似，不等于自然 VR 拳击已验证。
- 几何体与程序音效仅为占位，不是最终角色还原或最终音频。
- 仅一场战斗，后续才扩展到已确认的三轮内容。


## 8. 独立程序渲染/流程复验

开发构建保留显式选择的 `--smoke-test` 模式，不影响正常启动。先关闭正在运行的试玩程序，然后在 Game 目录执行：

~~~powershell
.\Builds\Windows\GiantMoment.exe -force-d3d11 -screen-fullscreen 0 -screen-width 1440 -screen-height 900 --smoke-test D:\tiganGAME\deliverables\validation\player -logFile D:\tiganGAME\deliverables\validation\player.log
~~~

此命令打开可见的试玩窗口、用注入姿态驱动真实战斗代码、保存 5 张 Unity 帧截图，并自动退出。它不是 OS 键鼠事件或 VR 设备测试。Windows 隐藏窗口可能跳过绘制；本机后台隐藏启动曾得到全黑截图，因此最终渲染检查明确使用了可见窗口，并检查截图非黑及查看实际画面。
