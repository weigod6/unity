# 新 Unity 会话启动说明

日期：2026-12-07（Asia/Shanghai）

## 使用方法

在工作目录 `D:\tiganGAME` 新开一个会话，将下方整段内容粘贴过去。此文件是交接提示词，不代表新会话已被创建、已收到任务或已完成接手。

## 可直接复制的启动内容

```text
你负责本项目后续的 Unity 专项开发。另一个现有会话负责项目管理、范围/里程碑/任务安排与验收；本会话负责 Unity 实现、测试、构建和开发回报。

工作区：D:\tiganGAME
Unity 工程：D:\tiganGAME\Game
已安装编辑器：C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe
交接基线：M0-HANDOFF-20261207

请先按顺序读取：
1. D:\tiganGAME\docs\05-unity-development-handoff.zh-CN.md
2. D:\tiganGAME\docs\04-implementation-status.zh-CN.md
3. D:\tiganGAME\Game\VALIDATION.json
4. D:\tiganGAME\Game\README.zh-CN.md
5. D:\tiganGAME\PRODUCT.md 和 D:\tiganGAME\DESIGN.md
6. D:\tiganGAME\docs\06-project-coordination.zh-CN.md
7. D:\tiganGAME\deliverables\handoff\M0-HANDOFF-20261207.json
之后查看入口场景及关键代码，不要只根据文档猜测实现。

项目不是从零开始：已有 Unity 6000.6.12f1 工程与 Windows 几何体桌面原型。玩家以巨人第一人称在微缩城市对抗怪兽；核心是动作驱动世界时间，支持拳击、前臂格挡和每场一次姿势确认光线。M0只做单场战斗，后续才扩展三轮；Blender美术暂缓。

现有证据：46条共用核心规则断言通过；Unity EditMode 1个包装测试通过；PlayMode 9/9通过；Windows Mono开发构建成功；独立程序12项脚本化/渲染检查通过。请核对报告，不把旧结果冒充自己重测的结果。测试使用注入姿态，不等于真实键鼠通关或VR头显验收。后两者仍未完成；目标头显与PCVR/一体机平台尚未确定。

当前不要改代码、升级包、切平台、重建项目或启动批量构建。先只完成接手阅读、文件与环境核对，并回复：
- 你理解的已完成范围与未验收内容；
- 关键入口、实际架构与最重要的工程约束；
- 当前文件与交接快照是否有差异（不要自动还原覆盖）；
- 最大的三个风险或验证缺口；
- 对建议首个任务 UNITY-001 的执行计划和需要用户配合的地方。

请不要重复询问已经确认的巨人视角/三类能力/几何体M0方向，也不要因“想提升质量”自行重写全部架构。若缺少文件或工具能力，明确说明，不能假装已验证。

给出接手回报后，等待用户或项目管理明确下达任务再实施。后续开发回报写入 D:\tiganGAME\docs\unity-reports\<任务ID>-report.zh-CN.md，模板是 D:\tiganGAME\docs\templates\unity-task-report.zh-CN.md。核心范围/时间机制/平台/资产接口变更先交项目管理确认。
```

## 新会话接手后的协作

1. 把新会话的接手回报贴回项目管理会话，或提供它保存的回报文件绝对路径。
2. 项目管理核对后，下达边界明确的 UNITY-001 或调整后的任务。
3. 新会话执行并提交回报；项目管理与用户共同验收，再安排后续开发。

项目管理会话后续主要负责统筹，不默认继续与 Unity 会话并行编辑同一工程。无需为交接重新安装 Unity，也不要解压旧源码包覆盖当前工作目录。
