# 巨人时刻 M0

以巨人第一人称在微缩城市中对抗怪兽的 SUPERHOT VR 风格玩法原型。当前只做一场战斗，全部美术为 Unity 几何体，不需要 Blender。

## 直接试玩

双击 **Play-Demo.cmd**，按 Enter 开始。鼠标左键右拳，Q 左拳，右键格挡，F + 左键光线；WASD 调整位置，C 下蹲，Esc 暂停，R 重开。Space 为调试快进。

## 编辑

双击 **Open-Unity.cmd**。在 Unity 中选择 **Giant Moment → Play M0**。

- 工作工程：`D:\tiganGAME\Game`
- 实际编辑器：Unity 6000.6.12f1
- 详细说明：`Game/README.zh-CN.md`
- 验证记录：`docs/04-implementation-status.zh-CN.md`、`Game/VALIDATION.json`
- Unity 实际截图：`deliverables/validation/player`
- 源码包：`deliverables/GiantMoment-M0-source.zip`
- 可运行包：`deliverables/GiantMoment-M0-Windows.zip`（完整解压，不要只复制 exe）

已通过规则测试、9 个 Unity 场景集成测试、Windows 构建和独立程序脚本化流程/渲染检查。自动化使用注入姿态；真人操作手感和 VR 头显尚未验收。


## Unity 开发交接与项目协作

- 交接基线：`M0-HANDOFF-20261207`。交接准备已完成，等待新 Unity 会话确认接手；不是新一轮代码交付。
- [Unity 开发交接书](D:/tiganGAME/docs/05-unity-development-handoff.zh-CN.md)：环境、代码地图、验证证据、复验命令与已知限制。
- [项目协作与任务单](D:/tiganGAME/docs/06-project-coordination.zh-CN.md)：管理/Unity 分工、里程碑、首轮任务与真实输入验收清单。
- [新会话启动内容](D:/tiganGAME/docs/07-unity-chat-start.zh-CN.md)：直接复制到新 Unity 会话，先接手核对，等任务下达再改代码。
- [Unity 开发回报模板](D:/tiganGAME/docs/templates/unity-task-report.zh-CN.md)。
- 源码与证据哈希快照：`D:\tiganGAME\deliverables\handoff\M0-HANDOFF-20261207.json`。

当前管理会话负责范围、优先级、跨环节协调与验收；新 Unity 会话负责实现与测试。先补齐真实键鼠体验验收，再决定三轮、Blender 资源和 XR 实机的推进顺序。
