# Giant Moment M0

## Product
A first-person giant-versus-kaiju VR prototype, themed around the user's Ultraman concept. The user personally becomes the giant. Core reference: SUPERHOT VR-style movement-driven world time, observation and short tactical encounters.

## Confirmed scope
- Giant viewpoint, miniature city, fixed combat area.
- Punch, forearm guard, pose-confirmed light beam.
- Final small demo: one scene, one kaiju appearance, three waves.
- Current implementation M0: one kaiju encounter, procedural geometry; Blender assets explicitly deferred.
- No flight, kicks, transformation, large destruction, multiplayer or full-body tracking.

## Users and workflow
Owner can program, has no game-development experience, does not own a headset, and asks AI to assist development. Begin with desktop training input, then integrate/test actual XR.

## Platform
Native Unity Windows Editor/desktop training; XR target device and standalone-vs-PC choice unresolved. Not a web game.

## Stack
Technical proposal delegated to the assistant by the user. Unity 6000.6.12f1, C#, URP, OpenXR; XRI retained as a future interaction foundation. M0 uses a deliberately small custom desktop-training/low-level tracked-input adapter rather than claiming imported XRI simulation samples.

## Current constraints
Unity is installed at the user-provided path and the working project lives at D:/tiganGAME/Game. Blender exists at D:/Blender but is not needed for geometry M0. See Game/VALIDATION.json for actual desktop validation evidence. Actual XR tracking, controller input, comfort and device performance remain unverified.

## Evidence
See docs/01-project-definition.zh-CN.md for confirmed direction and docs/02-minimal-demo-technical-plan.zh-CN.md for the proposal. Gameplay tuning and final visual style remain adjustable.


## Development ownership (handoff: 2026-12-07)
The existing chat now primarily manages scope, milestones, task priority, cross-discipline dependencies and acceptance. A new dedicated Unity chat is intended to own Unity implementation, tests and builds; its acknowledgement is still pending. Avoid simultaneous edits to the same Unity project. Shared task reports are the coordination record.

Read docs/05-unity-development-handoff.zh-CN.md and docs/06-project-coordination.zh-CN.md. The suggested first task is UNITY-001: receive the baseline, reproduce engineering checks and close the real desktop-input acceptance gap. It has not yet been dispatched to the new chat. Three-wave content, Blender production and XR hardware integration are not automatically authorized by this handoff.
