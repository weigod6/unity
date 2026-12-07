# 巨人时刻 M0：本机验证记录

日期：2026-12-07（Asia/Shanghai）
工程：D:/tiganGAME/Game
编辑器：Unity 6000.6.12f1（ab2f669eaf9f）

## 结论

已得到能够独立启动并渲染的 Windows x64 几何体桌面原型，不再仅是未经 Unity 编译的源码。它不是已经验收的 VR 发布版；真人键鼠完整通关、头显输入、舒适度和目标设备帧率仍待验证。

## 实际执行结果

| 检查 | 结果 | 证据（相对外层工作目录） |
| --- | --- | --- |
| 独立 C# 核心检查 | 46/46 | deliverables/core-test-results.txt |
| Unity 包解析、完整编译、URP 准备 | 通过 | deliverables/validation/import-2.log、最终构建日志 |
| Unity EditMode | 1 个测试，内含 46 条共用断言，通过 | deliverables/validation/editmode.xml |
| Unity PlayMode | 9/9 通过 | deliverables/validation/playmode.xml |
| Windows x64 Mono 开发构建 | 成功，编辑器退出码 0 | deliverables/validation/build-windows.log |
| 独立程序脚本化流程/截图检查 | 12 项通过，程序退出码 0 | deliverables/validation/player.log、player/smoke-result.json |
| 实际画面 | 5 张 1440×900 Unity 截图；已查看战斗、格挡、开始和胜利画面 | deliverables/validation/player/*.png |
| 工程结构 | 0 失败 | deliverables/validation/structure.txt |
| 真人键鼠完整通关 | 未执行 | 由用户试玩并反馈手感 |
| OpenXR 真机 | 未执行 | 无头显，默认不启用 XR 启动 |

PlayMode 创建真实 Unity 对象并用显式 AdvanceFrame 注入姿态，覆盖慢时间/动作加速、暂停/追踪失效、双发格挡、受击失败、拳击单次判定、光线命中/落空/次数、胜利与重置。这不是物理控制器或操作系统按键模拟。

独立程序在 Direct3D 11 / RTX 4060 Ti 上运行。ScreenCapture 截图由游戏自身输出，不是 Blender 或网页替代渲染；未据此声明 VR 帧率达标。

## 本轮发现并修复

- 编辑器从 6000.3.30f1 迁移到用户安装的 6000.6.12f1；保留实际解析的 manifest 与 packages-lock。
- 主要版本：URP 17.6.0、Input System 1.20.1、Test Framework 1.8.0、XRI 3.6.1、XR Management 4.7.0、OpenXR 1.19.0。
- OpenXR 设置改用 GetFeatures，XR Management 设置键改用当前接口。
- 无键盘设备时保持中性头手姿态，并标记输入无效，避免默认视点落在原点。
- 不再将内部 DontSave 的 GUI/Text Shader 强制加入构建；首轮构建因此失败，修复后重建成功。失败日志单独保留，不冒充首轮成功。
- 去掉 URP 中无效的 Camera.stereoTargetEye 设置。
- 默认桌面视角向下 10°，抬高待机手部，避免城市/怪兽偏低、双手被 HUD 遮住。
- 隐藏窗口第一次截图全黑。最终以可见窗口重新运行并检查非黑截图，通过；不能把仅逻辑通过当作渲染通过。

## 实现边界

M0 是单场战斗。后续三轮、Blender 美术、正式怪兽资产、破坏系统、完整 XRI 交互与设备适配不在本次完成范围内。保留自定义桌面训练 + 低层 XR InputDevices 适配器；不宣称已导入并验收 XRI 官方模拟器。XR 临时 TextMesh UI 仍需空间舒适度重做和真机确认。

## 用户试玩

双击外层 Play-Demo.cmd。Enter 开始，鼠标看向怪兽，左右键分别出拳/格挡；怪兽靠近后出拳；F + 左键施放本轮唯一光线。Esc 暂停并释放鼠标，R 重开。Space 是明确标注的调试快进，不是动作驱动时间的替代验收。
