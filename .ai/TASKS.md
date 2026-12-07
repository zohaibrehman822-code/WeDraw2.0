# WeDraw — AI Task Log

> Append-only work log. Newest entries at the bottom of each date.
> Companion: `ai/MEMORY.md` (architecture / project knowledge).

---

## 2026-10-07 — Session 1: MCP setup + full project analysis

### 1. opencode MCP servers (goal: Unity MCP + Context7 + Playwright)

- **Context7**: created project `opencode.json` with `npx -y @upstash/context7-mcp` → live-verified (handshake OK, v4.2.0).
- **Playwright**: added `npx -y @playwright/mcp@latest` → 25 tools; installed matching browser
  `npx -y playwright@1.64.0-alpha-1790635538000 install chromium` (Chromium 155, required by `@playwright/mcp@0.0.83`).
- **Unity MCP**:
  - Discovered the Unity plugin writes its own entry into the **global** config `C:\Users\Zohaib\.config\opencode\opencode.json` as `unityMCP` (remote `http://127.0.0.1:8080/mcp`, spawned by the Unity Editor itself with `--unity-instance-token`).
  - Initially also created a project-level `unity` stdio entry → caused a **duplicate**: idle process tree (~5 extra `UnityMCP`/cmd processes, 0 instances) while the remote was the only live bridge.
  - **Fix**: removed the redundant `unity` entry from `opencode.json`; kept `unityMCP` remote only. Verified live instance `WeDraw@09310d767b9a1157` (Unity 6000.5.2f1) via `mcpforunity://instances` + scene query (`SampleScene`, 15 roots).
  - Note: opencode loads config at startup — the `unity` stdio entry disappears fully after next opencode restart.
- Installed the editor-side package: added `"com.coplaydev.unity-mcp": "https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#v10.3.0"` to `Packages/manifest.json` (tag verified with `git ls-remote`), resolved by the editor into `Library/PackageCache`.
- All three servers confirmed working with real round-trips (JSON-RPC handshake, resource reads, tool calls).

### 2. Full project analysis

Read across the repo (36 C# scripts, manifest, settings, scenes, git history) — conclusions captured in **`ai/MEMORY.md`**. Highlights:
- Single-scene kids coloring app; 3 independent drawing systems (Drawing / Mode3 free-draw / Image-Fill) sharing a hard-coded 40-image catalog and PlayerPrefs keys (`DrawingImage`, `Mode3Image`, `FillImage`, `SelectedLevel`).
- CPU-pixel rendering with baked boundary masks, baked fill regions, stroke-level undo, binary saves incl. full undo stack.
- No networking/ads/backend code (AdsManager note in AGENTS.md is stale).

### 3. Deliverables created

| File | Purpose |
|---|---|
| `opencode.json` (project) | MCP: context7 + playwright |
| `ai/MEMORY.md` | Project architecture & AI context memory |
| `ai/TASKS.md` | This task log |
| `Packages/manifest.json` (+lock) | Added `com.coplaydev.unity-mcp` v10.3.0 |

### 4. Observations left for the user (not acted on)

- ⚠️ `SampleScene` is **disabled** in EditorBuildSettings → builds would contain no scenes.
- Dirty, uncommitted: `ProjectSettings/EditorBuildSettings.asset`, `EditorSettings.asset` (Unity 6.5 auto-upgrade: serializedVersion 14→16, EnterPlayModeOptions 0→1) — **ask user before committing**.
- Stale `AGENTS.md` (editor version 6000.1.7f1; "AdsManager" doesn't exist).
- `LevelSelection` writes `SelectedLevel` but no script reads it.

---

*How to use: when finishing a task, append a dated section here with: what was done, files touched, verification result, open questions.*

## 2026-12-06 - Codex session

- Verified that CoplayDev Unity MCP v10.3.0 was already installed and connected to the WeDraw2.0 editor.
- Added Assets/Scripts/Mode4/TestManager.cs with public LogTestMessage() and a Debug.Log message. Unity generated TestManager.cs.meta and completed compilation.
- Read ai/MEMORY.md and ai/TASKS.md at the user's request and adopted their project context for this chat.
- Appended current verified facts to ai/MEMORY.md. Historical architecture and issue notes have not received a fresh full-project audit.
- Files added for the script task: TestManager.cs and TestManager.cs.meta. Files updated for the memory request: ai/MEMORY.md and ai/TASKS.md.

## 2026-12-06 - Discard old Mode4

- User requested removal of all existing Mode4-related setup before a fresh implementation.
- Removed old Mode4 scene objects from SampleScene.unity and SampleScene2.unity and cleared their external callbacks/references using the editor.
- Deleted dedicated Mode4 script, image, and sound folders with their .meta files, including the earlier TestManager test script.
- Updated ai/MEMORY.md to mark the old Mode4 implementation as removed.

## 2026-12-06 - New A tracing implementation

- Built the user-approved A tracing screen in SampleScene2 with /, backslash, and - strokes in order, a hand that guides during tracing, and Debug.Log on completion.
- Created scene-authored uGUI with cream/teal/mint styling, generated hand sprite, reset/back controls and A selection entry.
- Saved all new scripts under Assets/Mode4/scripts and sprites under Assets/Mode4/sprites. Runtime scripts create no UI objects.
- Verified tracing rules and navigation in Play mode, checked multiple aspect ratios and reviewed initial/partial/complete captures. Compilation succeeded. The old Image Fill missing-manager error was observed during Play mode.
- Updated ai/MEMORY.md. Restore copy of the scene before this implementation is in Temp/restore/Mode4A.

## 2026-12-06 - Board appearance update

- Applied the user's board layout reference in SampleScene2 with the supplied blue background, Back and Refresh icons, and A alphabet image.
- Generated WoodenBoard.png and authored A_Centered.asset/A_TraceMask.png in Assets/Mode4/sprites. Updated the tracing graphic and edit-mode scene utility under Assets/Mode4/scripts.
- Saved the scene with centered A and top-corner icon buttons. All UI remains scene-authored.
- Checked partial/complete tracing, icon raycasting/navigation, and wide/tablet alignment. Final screenshot is Temp/Mode4BoardReview/board-final.png.
- Image Fill's missing-manager error remains outside this change. Intermediate Unity/MCP capture/import errors were also observed and recorded in MEMORY.md.

## 2026-12-06 - Fix colour bleed between A strokes

- Replaced the wide capsule fill with independent per-stroke mask regions and a progress-clipped reveal.
- Updated AlphabetTraceGraphic.cs, Editor/Mode4SceneSetup.cs, SampleScene2.unity and generated sprites/Alphabets/A_StrokeMasks.png.
- Verified the circled crossbar location remains unfilled during the left diagonal. Mask checks reported zero overlapping or missing pixels. Partial/full tracing, completion logging and reset passed in Play mode.
- Saved review images in Temp/Mode4StrokeReview and updated MEMORY.md. The existing Image Fill error remains.

## 2026-12-06 - Smooth, forgiving child-friendly tracing

- Updated AlphabetTracingController.cs, Editor/Mode4SceneSetup.cs and SampleScene2.unity. Added sprites/DirectionArrow.png.
- Added smooth ink/hand movement, a pulsing start/resume halo, direction arrow, softer hand transitions and clearer prompts.
- Relaxed touch tolerance, supported fast continuous swipes and recoverable off-path input, and added focus/pause recovery. Per-stroke mask isolation and completion Debug.Log remain in place.
- Verified the input rules, 50 monotonic animation frames, all stroke transitions, completion, reset cancellation and navigation. Captures are in Temp/Mode4FriendlyReview.
- Saved all scene references and restored temporary runtime background settings. Existing Image Fill and JSON errors were observed in the Console.

## 2026-12-06 - Continuous A without lifting

- Implemented the user-approved one-finger route with a no-ink return up the right diagonal and right-to-left crossbar.
- Updated AlphabetTracingController.cs, AlphabetTraceGraphic.cs defaults, Editor/Mode4SceneSetup.cs and SampleScene2.unity.
- Retained pointer ownership and queued drag samples through smooth transitions. Reset clears the queued route.
- Verified one-touch completion, rapid gesture followed by release, guided return without crossbar fill, right-to-left fill and second-finger rejection. Captures are in Temp/Mode4ContinuousReview.

## 2026-12-06 - Correct gesture grouping

- Applied the clarified flow: continuous / plus backslash, then lift and draw a separate left-to-right crossbar.
- Removed the return route and added a lift gate before the crossbar. Updated controller, graphic defaults, editor setup and SampleScene2.
- Verified continuous diagonals, blocked crossbar without lifting, separate left-to-right touch, one completion log and reset. Review images are in Temp/Mode4TwoStrokeReview.

## 2026-12-06 - Adjustable opening demonstration

- Added a one-pass opening hand demo in AlphabetTracingController.cs and saved Demo Speed 850 in SampleScene2.
- The demo draws the full approved route, then clears for the child. Reset/Close cancel it. Drawing input is blocked during the demo, and the demo produces no completion log.
- Verified hand/path alignment, all stages, reset, cancellation, reopening, adjustable speed, and normal child completion afterward. Speed timing measured about 1.78 seconds at default and 1.08 seconds at double speed.
- Updated MEMORY.md with the Inspector object path and behaviour.

## 2026-12-06 - Remove tutorial colouring

- Updated AlphabetTracingController.cs so the opening tutorial moves the thumb without colouring A.
- Verified zero ink during all three tutorial stages and normal colour rendering during child tracing afterward. Inspector Demo Speed is still available.

## 2026-12-06 - Add B/C lessons and alphabet buttons

- Added large A/B/C selection cards, the C button, a corrected selection title and opaque panel background.
- Authored B/C tracing screens, masks and sprite assets from the supplied alphabet images, plus an edit-mode setup utility and curved UI progress shader/material.
- Implemented the approved B stem/lift/joined-curves flow and continuous C flow. Retained thumb-only opening tutorials, Inspector speed control, child-friendly tracing and scene-authored UI.
- Verified B/C paths, shortcut rejection, tutorial no-ink behaviour, completion labels, navigation, Reset and A regression. B/C fill regions have no overlap or missing pixels.
- Saved SampleScene2 and recorded review captures in Temp/Mode4BCReview. Existing Image Fill missing-manager error remains.
