# Project Overview

- WeDraw2.0 is a children's drawing, colouring and alphabet-writing Unity project.
- Workspace: M:/FunsolUnity/WeDraw2.0.
- Unity 6000.5.2f1, verified in ProjectSettings/ProjectVersion.txt.
- Packages include URP 17.5.0, Input System 1.19.0, uGUI 2.5.0 and Coplay Unity MCP v10.3.0.

## Architecture
- Existing drawing, image-fill and free-draw systems use UI panels and MonoBehaviour managers.
- Current alphabet work lives in Assets/Scenes/SampleScene2.unity and Assets/Mode4/.
- Mode4 uses one saved Canvas GuideMode Drawing Panel/Mode4DrawingPanel. A-Z selection buttons load AlphabetLesson ScriptableObjects from Assets/Mode4/Data. Paths, artwork, masks, tutorial speed and reward/audio settings belong to those assets.
- Editor utilities author assets and scene objects; runtime scripts update existing UI and tracing graphics.
- Completion moves the actual filled letter left and displays its reward on the right. AlphabetBoardLayout keeps the board centered and fitted under the GuideMode Canvas without stretching its fixed-size content.
- Each completed attempt also plays five scene-authored floating balloons, including after Rewrite. AlphabetBalloonCelebration controls flight duration/spacing/sway and cancels on navigation/reset.

## Important Constraints
- Author all Mode4 UI in the scene/editor. Do not create UI objects at runtime.
- Keep Mode4 scripts in Assets/Mode4/scripts and sprites in Assets/Mode4/sprites.
- Preserve aspect ratio, letter geometry and relative alignment across screen sizes.
- The user targets landscape phones. The last selection/tracing/reward visual redesign was reverted; do not assume its uniform selection layout is present. The earlier tracing-board fitting and existing LandscapeLeft orientation remain.
- Keep lessons simple and forgiving for children. Ask about unspecified writing flows.
- A completion shows the approved apple reward and keeps its Debug.Log. All letters share the reward layout; B has an assigned Ball reward and C an assigned cat image (reward word still empty); preserve user assignments. Optional audio clips are assigned on the letter assets.
- Preserve asset GUIDs and existing user changes.

## Run / Verify
- Open the project with the recorded Unity version and use SampleScene2 for Mode4 checks.
- Verify only the changed lesson, selection/reset/back flow and relevant regressions.
- Documentation-only work does not require Play mode or a build.
- No project-specific command-line test/build workflow was verified during this initialization.

## Environment
- Unity MCP endpoint: http://127.0.0.1:8080/mcp. Unity and its local server must be running.
- Endpoint health/configuration does not guarantee tools are loaded in the current AI session.
- Historical architecture details remain in MEMORY.md; recheck older claims before acting on them.






