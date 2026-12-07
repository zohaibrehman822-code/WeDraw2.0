# WeDraw — Project Memory (AI Context)

> Historical reference. Start with `.ai/STATE.md` and `.ai/TASK.md`.
> Companion archive: `.ai/TASKS.md`. Older entries and `ai/` paths may be superseded; use current source and `.ai/DECISIONS.md`.

## What this project is

**WeDraw** — a kids' coloring/drawing mobile game (single-scene, panel-based UI).
- Company: **wikikreative** · Product: **WeDraw** · Version **1.0.3** (Android versionCode 4)
- Android bundle id: **`com.wecolors.kids.coloring.games`**
- No networking, no backend, no analytics, no runtime ads code (offline single-player app)

## Engine & environment

| Item | Value |
|---|---|
| Editor running | Unity **6000.5.2f1** (title bar), Android build target |
| AGENTS.md claims | 6000.1.7f1 — **stale**, actual editor is 6000.5.2f1 |
| Pipeline | URP 17.5.0 (`UniversalRenderPipelineGlobalSettings`) |
| Input | `activeInputHandler: 2` (**Both**) — drawing code uses **legacy** `Input.*`; `com.unity.inputsystem` 1.19 + `InputSystem_Actions.inputactions` also present |
| Scenes | `Assets/Scenes/SampleScene.unity` (the whole game) + `TestScene.unity` |
| Build settings | ⚠️ **SampleScene is DISABLED in EditorBuildSettings** (only scene in list) — a build right now has zero enabled scenes |
| Git repo | Yes. Latest: `7ad6a6a "Done with Almost all Setting also Version 9"` |

## Architecture: three drawing modes in one scene

Everything lives in **SampleScene**; modes are UI panels toggled at runtime (no scene loading).

### 1. Drawing Mode (trace-the-outline)
- Core: `Assets/DrawingManager.cs` (985 lines)
- Flow: `DrawingButtonManager.OnDrawingButtonClicked(i)` → `PlayerPrefs["DrawingImage"]=i` → `ReferenceImageManager.UpdateImageFromPrefs()` activates GameObject i → `DrawingManager` finds it via `GameObject.Find(name)`, draws on its `RawImage`
- **Boundary mask**: `PolygonCollider2D` baked once into `bool[]` (`CreateBoundaryMask`) — pixels outside outline can't be painted
- **5 brushes**: Solid, Crayon, Marker, Spray, Pencil (`BrushType` enum); eraser = white Solid
- **Undo**: stroke-level `Stack<List<PixelChange>>`, pixels snapshotted before first write; strokes <5 pixels ignored
- **Save**: binary `persistentDataPath/drawing_save_{index}.dat` (SAVE_VERSION 1) = full canvas pixels + entire undo stack; auto-saved after every committed stroke, on pause, on quit
- **Pixelation fix**: original source textures deep-cached in `static Dictionary<int,Texture2D> originalSourceTextures` so re-entry never re-downscales; mobile `textureScale = 2`
- **Input**: touch first, mouse only if no touch that frame (FIX #8); draw throttle 16ms

### 2. Mode 3 (free draw)
- Core: `Assets/Scripts/Mode3/Mode3Manager.cs` (904 lines) — near copy of DrawingManager but:
  - Pref key **`Mode3Image`**, save file **`mode3_save_{index}.dat`**, no boundary mask (free canvas), mouse-only input
  - Deferred first point (no phantom dot at stroke start), inspector-tunable brush multipliers
  - Object lookup via `switch` (same 40-name catalog, hard-coded twice)

### 3. Image Fill (tap-region coloring)
- Core: `Assets/Scripts/ImageFill/ImageFillManager.cs` (871 lines)
- Pref key **`FillImage`**, SAVE_VERSION **2**, markers: Solid, Glitter, Marker, Spray, Pencil, Eraser
- **Baked regions**: each `PolygonCollider2D` region's pixel indices baked once to `int[]` (`regionPixelIndices`) — tap fill is O(region) with zero physics calls at runtime (perf fix: was 360k OverlapPoint calls/tap)
- Extra: glitter sparkle system (grid-accelerated), base-coat alpha 0.28, `filledColliders` HashSet

### Shared image catalog (IMPORTANT gotcha)
- **40 images** (fruits → vegetables → sea creatures → animals) selected by **1-based index**
- Index → GameObject **name** mapping is **hard-coded in two places**:
  - `DrawingManager.GetObjectNameFromIndex()` (string[] of 40)
  - `Mode3Manager.GetObjectNameFromIndex()` (switch of 40)
- Names contain typos that MUST match scene GameObjects exactly: `Grappes`, `Gauva`, `Brocolli`/`brocolli` (casing differs between the two lists!), `Octupus`, `SmallFIsh`, `graph`, `EggPlant`
- Activation: `GameObject.Find(name)` → child `RawImage` (canvas) + `PolygonCollider2D` (boundary)
- `Level` folder also has `ReferenceImageManager` (class) in file `RefereneImageManager.cs` (file/class name mismatch — don't rename casually, scene refs are GUID-based)

## State & persistence

| Key | Where | Meaning |
|---|---|---|
| `DrawingImage` | PlayerPrefs | 1–40 selected image, Drawing Mode |
| `Mode3Image` | PlayerPrefs | 1–40 selected image, Mode 3 |
| `FillImage` | PlayerPrefs | 1–40 selected image, Fill Mode |
| `SelectedLevel` | PlayerPrefs | 1–5 (set by `LevelSelection`, currently no consumer logic found) |

- Canvas state: binary `.dat` files in `Application.persistentDataPath` (format: version, w, h, count, RGBA floats, then undo entries) — both mode managers serialize the **full undo stack**
- Bump `SAVE_VERSION` when the binary layout changes (mismatched saves are deleted on load)

## Script map (36 scripts)

```
Assets/
├─ DrawingManager.cs, ColorButton.cs, DrawingTarget.cs   ← Drawing Mode core (root-level)
├─ Scripts/
│  ├─ UI/         GameManager (loading→menu panel switch), DrawingButtonManager,
│  │              ObjectSwitcher (cyclic panel activator), LoadingBarManager,
│  │              RandomAnimatorActivator (class: RandomSequentialAnimator)
│  ├─ Mode3/      Mode3Manager, Mode3ButtonManager, Mode3ColorButton,
│  │              Mode3DrawingTarget, RefernceMode3ImageManager
│  ├─ ImageFill/  ImageFillManager, FillButtonManager, ColorButtonFillMode,
│  │              DrawingTargetFillMOde, ReferenceFillImageManager
│  ├─ Level/      LevelSelection, RefereneImageManager (class ReferenceImageManager)
│  ├─ Sounds/     DrawingPanelSOundManager, Mode3SoundManager, FillModeSoundManager,
│  │              BackgroundSoundManager, PanelFillSound  (per-mode audio)
│  └─ DrawingMode/ First-time tutorials: FirstTimeDrawingChecker/ UI classes,
│                 TutorialPanelController (IPointerClickHandler)
├─ ScreenshotCamera.cs, QuitManager.cs, ScrollViewAutoResize.cs, LoopingScrollView.cs
└─ UGUI Anchor Automatically/Editor/uGUITools.cs (editor tool)
```

## Packages (Packages/manifest.json)

URP 17.5, InputSystem 1.19, 2D suite (animation/sprite/tilemap/psd/aseprite/spriteshape), ugui 2.5, visualscripting, test-framework, timeline, collab-proxy, device-simulator, **`com.coplaydev.unity-mcp` v10.3.0** (added 2026-10-07, git URL), EDM4U (`ExternalDependencyManager`), Google-Mobile-Ads **plugin remnants only** (iOS headers `Assets/Plugins/iOS/GADU*`, stale `GoogleMobileAds.Editor.csproj`) — no runtime ads code anywhere.

## AI tooling (set up 2026-10-07)

- `opencode.json` (project): MCP servers **context7** (docs) + **playwright** (browser; Chromium 155 installed)
- Global `~/.config/opencode/opencode.json`: **unityMCP** (remote `http://127.0.0.1:8080/mcp`) — written/managed by the Unity plugin; **the Unity Editor itself spawns the HTTP server** (port 8080, `--unity-instance-token`), so it only works while Unity is open with this project
- A duplicate project-level `unity` stdio entry was **removed** (idle, spawned extra processes)
- MCP for Unity package: `Window → MCP for Unity` for bridge status; tools available to AI when connected
- `ai/MEMORY.md` = this file · `ai/TASKS.md` = work log — **append new findings/tasks there**

## Known issues / tech debt (as of 2026-10-07)

1. ⚠️ SampleScene disabled in build settings → empty build
2. AGENTS.md stale (editor version, active GameObject "AdsManager" **does not exist** in any scene — grep found nothing)
3. Dirty ProjectSettings not committed: `EditorSettings.asset` (serializedVersion 14→16, EnterPlayModeOptions 0→1, new Unity 6.5 fields) + `EditorBuildSettings.asset` (scene disabled) — clarify with user before committing
4. Duplicate hard-coded 40-image catalogs (drift risk — `brocolli` vs `Brocolli` already differs)
5. File/class name mismatches (`RefereneImageManager.cs`, `RefernceMode3ImageManager`, `DrawingTargetFillMOde`, `DrawingPanelSOundManager`) — renames must keep GUIDs intact
6. `LevelSelection` sets `SelectedLevel` but nothing reads it
7. Mode3Manager duplicates DrawingManager wholesale (~900 lines) — refactor candidate if touching brush logic
8. 2 solutions on disk: `WeDraw.sln`/`WeDraw.slnx` + stale `DrawingBook.sln`
9. Heavy `Debug.Log` logging in hot paths (per-stroke save/load) — noisy in release builds

## Conventions observed in this codebase

- Comments use `FIX #N` markers and `=== SECTION ===` banners; methods are grouped by section
- Public methods are UnityEvent-friendly (e.g. `SetBrushToSolid()`, `OnBrushSizeDragStart()`) — wired via UGUI buttons
- Managers are plain MonoBehaviours, no singletons/events — cross-object calls via inspector refs + `FindObjectOfType` fallbacks
- Sound managers per mode, gated by `allowBrushingSound` flag
- Screenshots: desktop → Desktop folder, Android → `persistentDataPath` + MediaScanner

## 2026-12-06 - Current session update

- Unity MCP v10.3.0 is already installed and was verified responding for M:/FunsolUnity/WeDraw2.0 in this Codex chat.
- Unity version is 6000.5.2f1. Current supplied AGENTS.md context identifies Mode4DrawingPanel as the active GameObject, with tag Untagged and layer UI.
- The editor reported Assets/Scenes/SampleScene2.unity as its active scene during this session.
- Assets/Scripts/Mode4 contains DrawingReward, GuidedDrawing, GuidedDrawingManager, GuidedPathBuilder, MoveOnComplete, RewardPresenter, and the newly added TestManager.
- TestManager.cs is a MonoBehaviour with public void LogTestMessage(), which calls Debug.Log("TestManager test function called.").
- Unity completed compilation after adding TestManager and generated its .meta file. No C# compiler errors were observed. The Console did contain an ArgumentException reporting an empty JSON document.
- Earlier architecture and known-issue notes above were analyzed on 2026-10-07. Recheck their current state before relying on them for changes, especially scene/build settings and the older AGENTS.md observations.

## 2026-12-06 - Existing Mode4 discarded

- At the user's request, removed the old Mode4 implementation, including TestManager, from Assets/Scripts/Mode4 and removed its dedicated Assets/UI/Mode4 and Assets/Sounds/MOde4 assets.
- Removed Mode4DrawingPanel, Mode4Manager, and GuidedDrawingManager objects where present from SampleScene and SampleScene2. Removed references to these objects and old guided drawing components before deleting scripts.
- Mode4 is now awaiting a fresh implementation. Earlier notes describing its scripts and TestManager are historical.

## 2026-12-06 - Fresh Mode4 A tracing

- Added a fresh A tracing screen in Assets/Scenes/SampleScene2.unity under the scene-root Mode4DrawingPanel. The existing AlphabetSelectionPanel A-Button opens it. Back returns to alphabet selection. Try again resets all ink.
- Stroke order: bottom-left to apex (/), apex to bottom-right (backslash), then middle left to right (-). Each stroke requires a new touch. The hand moves with accepted tracing, without an automatic demonstration.
- Completion logs "Alphabet A tracing complete." once per attempt. No reward or sound added.
- Runtime scripts live in Assets/Mode4/scripts: AlphabetTraceGraphic and AlphabetTracingController. Scene authoring utility is in scripts/Editor/Mode4SceneSetup.cs and is guarded against running in Play mode.
- GuideHand.png was generated with ImageGen and copied into Assets/Mode4/sprites. Circle.png and RoundedPanel.png were authored as simple UI shapes there.
- All UI objects and references are serialized in the scene. Runtime code updates existing UI and its mesh only.
- A dedicated CanvasScaler uses a 1600x900 reference and Expand scaling. Fixed centered content and a 600x600 tracing surface scale uniformly. Extra space is retained at different aspect ratios to preserve relative positions and avoid stretching.
- Play-mode checks passed for A-button entry, UI raycasting, wrong-start/off-path/skip rejection, lift/resume, second-finger isolation, stroke order, completion logging, reset and back.
- Reviewed Game view captures at 1920x1080, 2400x1080, 1600x1200, and 1080x1920. The portrait check passed after allowing the CanvasScaler a frame to settle. Review captures are in Temp/Mode4Review; the original Game view size was restored and temporary presets removed.
- An existing Image Fill error appeared during Play mode: [ReferenceFillImageManager] ImageFillManager not found in scene! It is outside the new Mode4 implementation.

## 2026-12-06 - Mode4 wooden-board layout

- Updated SampleScene2 Mode4 to the user's board reference with supplied Assets/NewUI/GameStartPanel/Background.png, Blue-Splash-1.png and Leftt-splash-1.png.
- Back uses Assets/NewUI/GameMainMenu/Back-Button-1.png at the top-left board corner. Refresh uses Assets/Refresh-Button.png at the top-right.
- Generated the wooden board asset at Assets/Mode4/sprites/WoodenBoard.png. Final texture is opaque with a clean white writing surface.
- The displayed A now uses the supplied Assets/Mode4/sprites/Alphabets/A (Uppercase).jpeg. A_Centered.asset crops unused side margins through sprite metadata. A_TraceMask.png restricts ink to the letter interior and preserves its black outline/dashed guide.
- Updated AlphabetTraceGraphic to draw ink only and matched its three stroke endpoints to the supplied letter. Order remains /, backslash, then - with completion Debug.Log.
- Updated the edit-mode authoring utility Mode4SceneSetup to update the existing screen in place. All UI, sprites and references remain saved in the project.
- Verified the A selection entry, trace raycast, partial and complete masked fill, Refresh and Back. Wide 2400x1080 and tablet 1600x1200 checks retained centered square tracing geometry and hand alignment. Restored the original Game view size and removed temporary presets.
- Final visual capture is Temp/Mode4BoardReview/board-final.png. Restore copy from before this layout change is Temp/restore/Mode4Board.
- During verification the existing ReferenceFillImageManager missing-manager error appeared again. Transient Unity/MCP errors also appeared during intermediate editor captures/imports, including JSON parsing, URP settings load and recursive PlayerLoop messages. Final Play-mode console check showed only the Image Fill missing-manager error, with no C# compiler errors.

## 2026-12-06 - Isolated stroke fill

- Fixed the reported bleed from the left diagonal into the A crossbar. Each stroke now has an exclusive fill region in the authored A_StrokeMasks.png atlas under Assets/Mode4/sprites/Alphabets.
- The left and right regions continue the triangle's inner sloping edges through the crossbar. The middle region remains empty until the third stroke. The apex is shared spatially by splitting its pixels between the two diagonal regions.
- AlphabetTraceGraphic now reveals a masked rectangle clipped to pointer progress. The previous wide capsule geometry was removed. A final combined letter tile renders completion without seams between the stroke masks.
- Mode4SceneSetup generates and assigns the atlas in edit mode and saves it in SampleScene2. Runtime UI creation is still absent.
- Pixel checks found zero overlap between the three stroke masks and zero missing pixels compared with the combined finished mask. The reported crossbar sample belongs only to the third stroke.
- Play-mode checks passed for partial tracing, stroke transitions, completion and Refresh. Reviewed captures in Temp/Mode4StrokeReview, including left-stroke-fixed.png and complete-fixed.png.
- During checks, the previously observed URP settings load error appeared around compilation. Final Play-mode Console showed the existing ReferenceFillImageManager missing-manager error, with no C# compiler errors.

## 2026-12-06 - Child-friendly tracing motion and input

- Improved AlphabetTracingController with frame-independent SmoothDamp for ink and hand movement. Stroke transitions wait for the ink reveal to finish and the next hand fades in gently.
- Increased path tolerance to 60, resume radius to 76 and endpoint assistance to 36 board units. Valid fast swipes are accepted. Small backwards movement preserves ink.
- Leaving the path freezes progress. Returning near the last valid dot resumes without lifting. Re-entering farther ahead cannot skip an unfinished section. Lift/resume, second-finger isolation and focus/pause recovery preserve progress.
- Added scene-authored StartHalo and DirectionArrow images, a larger blue touch marker and clearer short instructions. DirectionArrow.png is generated in edit mode in Assets/Mode4/sprites.
- All UI remains saved in SampleScene2. Optional guide references are guarded for older scene data. Completion still produces only the existing Debug.Log.
- Verified wrong-start rejection, gentle wobble, off-path recovery, skip prevention, lift/resume, second-finger isolation, fast swipe and endpoint assistance.
- A frame sampler observed 50 intermediate monotonic ink frames before the next stroke. Initial sampling was blocked by the editor's background pause. Game view was focused and Application.runInBackground was enabled temporarily for verification, then restored. Project settings were preserved.
- Verified all three strokes, one completion log, hand/halo/arrow hiding on completion, hand fade-in, reset during a pending smooth finish, Back and A entry.
- Initial null-reference errors from entering Play before authoring the new references were corrected by guarding optional visuals and assigning all references in the saved scene.
- Final captures are Temp/Mode4FriendlyReview/friendly-final.png and friendly-partial.png. Final checks showed no C# compiler errors. Previously observed Image Fill missing-manager and empty JSON errors appeared during Play checks.

## 2026-12-06 - Continuous one-finger A route

- User approved a continuous crossbar drawn right-to-left.
- Route is now left diagonal up, right diagonal down, retrace the filled right diagonal up to the crossbar junction, then crossbar right-to-left. The return segment adds no ink.
- AlphabetTracingController retains pointer ownership across every phase. Drag positions received while smooth ink finishes are queued and validated on the next phase, including a fast gesture released before the reveal finishes.
- Updated both the graphic defaults and the scene authoring data to use a right-to-left crossbar. Hand and arrow guide the return with the prompt "Follow the line back up".
- Verified a complete route with one pointer-down and zero pointer-ups between strokes. Also verified an entire rapid route with immediate final release, live return-stage guidance, an unfilled crossbar during return, right-to-left reveal, one completion log per attempt, second-finger isolation and reset cancellation of pending input.
- Existing per-stroke fill masks and scene-authored UI remain in use. SampleScene2 is saved. Review captures are in Temp/Mode4ContinuousReview.
- Original runtime background setting was restored after testing. Previously observed Image Fill/JSON/URP errors remain outside the tracing change.

## 2026-12-06 - Final approved A gesture grouping

- User corrected the full continuous route. The approved flow is now / and backslash together in one continuous touch, followed by lifting the finger and drawing the crossbar left-to-right with a new touch.
- Removed the no-ink return route and right-to-left crossbar. Restored crossbar direction in AlphabetTraceGraphic defaults and Mode4SceneSetup scene data.
- AlphabetTracingController retains pointer ownership only through the apex into the right diagonal. At the end of the diagonals it clears queued movement and waits for that pointer to lift before accepting the separate crossbar touch.
- The prompt at this boundary is "Lift your finger for the middle line". The hand/arrow show the left end of the crossbar.
- Verified both diagonals with one pointer-down and no intermediate pointer-up, rejection of held-finger crossbar movement and second-finger bypass, then a new touch filling the middle line left-to-right. Completion logged once and reset passed.
- SampleScene2 is saved. Captures are in Temp/Mode4TwoStrokeReview. Temporary runtime background setting was restored.
- This entry supersedes the previous full-continuous/right-to-left route notes.

## 2026-12-06 - Opening hand demonstration

- Mode4 now plays one automatic hand demonstration whenever the tracing screen opens. It draws / and backslash continuously, briefly lifts for the separate left-to-right middle line, shows the finished preview, then clears the ink and returns to child tracing.
- Added the serialized Opening demonstration / Demo Speed field to AlphabetTracingController on Mode4DrawingPanel/Content/LetterClip/TracingSurface. Default speed is 850 board units per second; larger values are faster. The field remains editable in the Inspector.
- The first demo frame shows the starting point before animation advances. The demo uses unscaled time, blocks drawing input, and never fires the child completion log.
- Reset cancels the demo and enables child tracing immediately. Close cancels it, and reopening starts a fresh single pass. Runtime UI creation is still absent.
- Verified all three demo stages, hand alignment, input blocking, clear/reset after one pass, cancellation and reopening. Controlled editor-frame timing measured about 1.78 seconds at speed 850 and 1.08 seconds at double speed.
- Verified child tracing afterward retains joined diagonals, a separate left-to-right middle stroke, and one completion Debug.Log.
- Restored the scene's saved inactive Mode4/selection panel state after testing and restored the temporary runtime background setting.

## 2026-12-06 - Thumb-only opening tutorial

- Per the user's correction, the opening tutorial now moves only the thumb along the approved route. It never writes letter ink. Progress indicators stay neutral during the tutorial.
- Removed preview fill updates from DemonstrateOpening. Demo Speed remains adjustable in the Inspector.
- Verified all three tutorial stages over 351 sampled frames with zero letter ink while the hand moved. Verified that normal child tracing still produces colour afterward.
- Restored temporary runtime background settings after testing.

## 2026-12-06 - B and C writing lessons

- Added C to AlphabetSelectionPanel and connected the existing B button. A/B/C are large centered selection cards under "Choose a letter", with an opaque background.
- Added saved Mode4DrawingPanelB and Mode4DrawingPanelC screens in SampleScene2, using the supplied B (Uppercase).jpeg and C (Uppercase).jpeg images.
- User-approved B flow is a top-to-bottom stem, lift, then upper and lower curves in one continuous touch. C starts upper-right, travels around the left side and ends lower-right in one touch.
- Extended AlphabetTraceGraphic with authored polyline paths, arc-length point lookup/projection and per-letter lift/instruction data. Legacy A data retains its two-point paths and existing lift rules.
- Added curved progress masks and the UI-compatible AlphabetStrokeProgress shader/material so the fill follows a curve inside the letter shape. The movement check rejects shortcuts across the curve's empty interior.
- Added the edit-mode Mode4AlphabetSetup utility. Generated B/C centered sprite assets, trace masks and progress textures in Assets/Mode4/sprites/Alphabets. Shader/material assets live under Assets/Mode4/shaders and Assets/Mode4/materials.
- All UI and references are authored and saved in the scene. No runtime UI creation was introduced.
- Verified B stem input and lift gate, joined upper/lower curve completion, C shortcut rejection and continuous completion, Reset/Back, and A's continuous diagonals plus separate left-to-right middle line.
- Sampled B's three tutorial stages over 444 frames and C's one stage over 305 frames with no letter ink. Demo Speed is adjustable on each letter's controller.
- Mask checks found zero overlapping or missing pixels for B/C regions. Completion logs were correctly labelled A, B and C. Screenshots are in Temp/Mode4BCReview.
- Play checks were initially interrupted by user stopping Play mode. After confirming coordination, all live checks passed. A forced full refresh also cleared pending script imports.
- Existing ReferenceFillImageManager missing-manager error remains in the Console. No new C# or shader compilation errors were observed.
