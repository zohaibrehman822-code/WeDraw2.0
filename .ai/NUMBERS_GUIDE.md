# Mode4 Numbers — Implementation Reference

Last verified: 2026-12-13. Scope: guided numbers 1–10 in `SampleScene2`.

Read `STATE.md` and `TASK.md` first, then this file when changing numbers. Actual scripts, assets and saved scene references are authoritative. Update this guide after changing the system. Alphabet-specific flows and artwork are in [ALPHABETS_GUIDE.md](ALPHABETS_GUIDE.md).

## Architecture and navigation

- Scene: `Assets/Scenes/SampleScene2.unity`; Unity `6000.5.2f1`; uGUI/TMP and DOTween.
- Mode4 entry is `MainMenuPanel/CommingSoonMode` → `Canvas Alphabet Selection/GuidedCategoryPanel`.
- Category `Content/NumbersButton` → `Canvas Alphabet Selection/NumberSelectionPanel`.
- Ten saved selection buttons `Content/Number1Button` through `Number10Button` load **one** saved board: `Canvas GuideMode Drawing Panel/NumberDrawingPanel`.
- Drawing Back and final Choose a number return to number selection. Number selection Back returns to category. Category Alphabets still opens the separate existing alphabet selection/board.
- Number board was cloned from the established alphabet board **in Edit Mode**, then given its own internal references, lesson list and number-selection return target. It does not share active scene controllers/reward objects with the alphabet board.
- There is no separate NumberLesson runtime class: numbers reuse `AlphabetLesson`, `AlphabetLessonButton`, `AlphabetLessonPanel`, tracing, reward, balloon and layout components. Names containing “Alphabet” in this system can therefore apply to numbers too.
- All UI, ten counting picture slots and five balloons are saved in the scene. No UI GameObjects are created at runtime.

## Lesson and Inspector setup

Data: `Assets/Mode4/Data/Number_1.asset` through `Number_10.asset`.

| Inspector field | Purpose |
| --- | --- |
| Letter | Numeric string `1`…`10`; numeric parsing drives count/title behavior. |
| Reward Picture | One object sprite, repeated in the saved counting slots. Sources are in `Assets/Mode4/sprites/Objects`. |
| Reward Word | Display wording: singular Apple for 1; plural/appropriate count word for other numbers. No automatic pluralization. |
| Completion Voice | Number/counting voice after shared celebration and replayed on reward taps. |
| Object Tap Voice | Fallback for completion/taps when Completion Voice is empty. |
| Success Sound | Optional fallback only if the board's shared Celebration Sound is absent. |
| Show Apple Face | Saved plain-apple face for 1; false for the other number objects. |
| Demo Speed | Opening thumb speed; higher is faster. |
| Letter Sprite / Clip Sprite / Stroke Masks | Matching saved template, stencil and progress atlas. |
| Ink Material / Use Progress Texture / Ink Color | Fill shader mode and color; preserve per-lesson values. |
| Strokes | Ordered normalized points/start/end, instructions and liftBefore flags. |

New number voices/success clips were left empty as requested. Preserve any later user assignments. Do not put lesson voices directly on scene AudioSources.

Shared celebration: `Canvas GuideMode Drawing Panel/NumberDrawingPanel` → **Alphabet Completion Reward** → **Celebration Sound**, using `Assets/Mode4/Audio/Well Done Celebration Medium Test 03.wav`. `RewardVoice`/`RewardEffects` are saved under the board root, outside hidden reward artwork.

## Approved flows and rewards

“Section” means a stored path; “lift” means the child needs a new touch. Joined sections retain the same pointer, so section count does not equal finger-stroke count.

| Number | Child's writing flow | Stored sections / lifts | Reward |
| --- | --- | --- | --- |
| 1 | Straight top-to-bottom only. | 1; no lift. | 1 Apple — `Apple.png` |
| 2 | Upper-left around top curve, down-left, bottom line right; continuous. | 1; no lift. | 2 Ducks — `Duck.png` |
| 3 | Upper-left around upper curve to middle-left, lower curve to bottom-left; continuous. | 1; no lift. | 3 Balls — `Ball.png` |
| 4 | Top down-left, then right; lift; vertical stem down. | 2; lift before second. | 4 Fish — `Fish.png` |
| 5 | Top-left down and around lower curve to bottom-left; lift; top bar left-to-right. | 2; lift before second. | 5 Kites — `Kite.png` |
| 6 | Upper-right around left/down, then full lower loop; continuous. | Stem/approach then closed lower loop; no lift. | 6 Cats — `Cat.png` |
| 7 | Across top left-to-right, then down diagonal/curve; continuous. | 1; no lift. | 7 Mushrooms — `Mushroom.png` |
| 8 | Top around upper-left arc to crossing, full lower loop, upper-right arc back to top; one figure-eight touch. | 3 joined sections; no lifts. | 8 Parrots — `Parrot.png` |
| 9 | Upper loop counterclockwise, then down right side to bottom-left hook; continuous. | Closed upper loop then tail; no lift. | 9 Yoyos — `Yoyo.png` |
| 10 | Supplied 1's diagonal tip upward, then stem down; lift; 0 from top around left side counterclockwise. | 2; lift before closed 0. | 10 Eggs — `Egg.jpeg` |

The diagonal tip in 10 is intentional and user-approved; standalone 1 remains a plain straight line.

## Tutorial, input, completion and audio

1. `AlphabetLessonButton.OpenLesson()` asks the number board's `AlphabetLessonPanel` to load its asset.
2. Loading resets old input/tutorial/tweens/audio, applies template/clip/masks/material/speed/content, and opens the board.
3. Opening thumb demonstrates the complete path once, with no ink, balloons, reward or completion audio. The child then starts at the first dot.
4. Pointer tracing uses the existing tolerance/resume and smooth ink/hand movement. Mask ownership confines color to the current section. Required lifts are enforced; joined sections keep the pointer and can process queued movement.
5. Closed-loop start/end shortcut protection applies to the loops in 6, 8, 9 and 10. Keep this guard when changing paths or input.
6. Actual completion moves the finished number left, pops the counted reward right, and runs five balloons every time. Numeric title is e.g. `10 Eggs`; Next number appears for 1–9, Choose a number for 10.
7. Shared celebration plays first, then Completion Voice (Object Tap Voice fallback). Tapping any saved object repeats that voice and animates the reward group; early taps do not interrupt the initial audio sequence.
8. Rewrite resets input/ink/reward/balloons/audio without replaying the opening tutorial. Back, Next, closing and lesson changes cancel active/pending audio and animations.

The reused completion Debug.Log currently says `Alphabet <identifier> tracing complete.` even for numeric identifiers; this is not a separate number controller.

## Saved counted-picture implementation

- Location: `NumberDrawingPanel/Content/CompletionReward/RewardObject/CountingPicture1` through `CountingPicture10`.
- `AlphabetCompletionReward.countingPictures` references these ten existing Image/Button objects. Their Buttons call the same reward `TapApple()` method (legacy method name).
- For 1: the original parent Image/optional apple face is enabled; every count slot is hidden.
- For 2–10: the parent single Image/face is disabled; exactly N slots show the lesson's sprite with Preserve Aspect. Returning to 1 restores its original single-object mode.
- Layout uses two columns for 2–4, three for 5–6, four for 7–8, five for 9–10. Partial rows center independently. Slot widths derive from the reward rectangle; vertical pitch is 160 board units. Only existing RectTransform positions/sizes change.
- All pictures move/bounce with the saved reward group. Existing balloon objects remain separate and non-interactive.
- No count slots are added to the alphabet board, so its single-object rewards retain their original behavior.

## Artwork and mask generation

- Originals: `Assets/Mode4/sprites/Numbers/1.jpeg` through `10.jpeg`; supplied dimensions 2752×1536.
- Derived per number: `<n>_Template.png`, `<n>_TraceMask.png`, `<n>_StrokeProgress.png` in the same folder. Do not alter original importers, GUIDs or source files for routine regeneration.
- 1–9 use a centered 1536-square crop (source X offset 608). Paths normalize to this square with bottom-left origin.
- 10's full width exceeds that crop: use a 2048-square crop (X offset 352), white vertical padding 256 above/below, and matching padded path coordinates. It is uniformly fitted, not stretched or clipped.
- Flood-fill excludes outside white and enclosed counters in 4, 6, 8, 9 and 10. Black outline/dashes stay in the template and are excluded from fill.
- Progress atlas has vertically stacked 768-square tiles: one per path section plus one complete-union tile. Alpha defines ownership; red encodes progress. Full union gives seamless completion.
- 4's vertical stem and 5's top bar have explicit ownership boundaries. 6/8/9 assign pixels to the nearest joined path section; 10 separates its two digits. Every fill pixel must have one owner, never two.
- Joined sections in 6/8/9 avoid ambiguous progress where a loop returns to a junction or crosses another section. The child still uses one continuous touch.

## Scripts and authoring commands

All below are in `Assets/Mode4/scripts/`.

| File | Responsibility |
| --- | --- |
| `Editor/Mode4NumberSetup.cs` | Original 1 artwork/data authoring; creates/reuses the number board, loads contiguous number assets 1–10, wires buttons and ten saved picture slots, saves the scene. |
| `Editor/Mode4ExtendedNumberSetup.cs` | `Build()` creates missing 2–5; `BuildSixToTen()` creates missing 6–10. Defines paths, normalized coordinates, masks, reward defaults, lift rules and instructions, then calls the shared number-board setup. |
| `AlphabetLesson.cs` / `AlphabetLessonButton.cs` | Shared data schema and saved selection binding. |
| `AlphabetLessonPanel.cs` | Apply lesson and ordered Next/final return. |
| `AlphabetTracingController.cs` | Shared tutorial/input/lift/join/reset/completion logic. |
| `AlphabetTraceGraphic.cs` | Path projection and stencil/progress rendering. |
| `AlphabetCompletionReward.cs` | Numeric title/count layout, shared DOTween/audio/tap/Rewrite/Next behavior. |
| `AlphabetBalloonCelebration.cs` | Existing five-balloon celebration. |
| `AlphabetBoardLayout.cs` | Uniform responsive board fit and background coverage. |

Editor menus under `WeDraw/Mode4`: **Create Number One Lesson**, **Create or Update Numbers 2 through 5**, **Create or Update Numbers 6 through 10**. Despite the first menu's original name, its Build configures all contiguous existing number lessons up to 10.

Existing lesson assets are deliberately skipped/preserved on rerun, including their GUIDs and Inspector assignments. Modifying generator paths alone will not regenerate an existing lesson. When revising tracing, update its tracing fields/derived textures in place and preserve picture/word/audio/speed assignments. Keep source dimension assumptions in mind if future artwork differs.

## Responsive layout and future changes

- Target: landscape phones. Keep existing 2560×1440 Canvas settings, anchors and Preserve Aspect. `AlphabetBoardLayout` uniformly fits centered 1600×900 content; background covers separately.
- Number selection uses 5 columns × 2 rows, buttons 220×180, horizontal pitch 260, vertical pitch 210; row centers 65 and -145 in the centered Content group. Title and Back remain above.
- **Picture/word/voice/speed/color:** edit `Number_<n>.asset` in Inspector. Keep numeric identifier and suitable plural wording; picture count comes from the numeric string.
- **Path/lift changes:** first confirm writing flow, edit the appropriate generator path/lift settings, and update matching lesson/masks without replacing the asset GUID. Verify its neighboring joined sections.
- **Counted-picture sizing:** change shared reward layout carefully; regression-check 1, 2/5 and 10 plus the alphabet board.
- **Beyond 10:** explicitly extend the editor's discovery cap, scene-authored slot count, grid/selection layout, data/artwork/paths and Next order. Current limits are intentional; changing only the selection label is insufficient.
- **Gameplay fixes:** shared classes also affect A–Z. Keep changes narrow and check one representative alphabet afterwards.

## Verification and resume checklist

Last checks passed actual Play pointer tracing for 6–10, tutorials without ink/reward/audio, continuous sections, 10's lift, closed-loop shortcuts, exact picture counts/taps/celebration, sequential Next and final return. All ten button bindings/count resets, restoring 1's single apple, original A entry/title, 10 Rewrite/audio cancellation, and eleven native selection center raycasts passed.

Native Canvas/camera renders at 1280×720 and 2340×1080 passed selection/reward text and control bounds; 8 partial fill, full 10 reward and selection previews were inspected. A–Z and Number1–5 asset hashes stayed unchanged; rerunning authoring preserved all ten lesson assets and unique callbacks. No Mode4 source compilation errors; physical-device/notch/build tests were not performed.

Latest backup/evidence: `Temp/restore/Numbers6to10`, `Temp/Numbers6to10`; earlier 1 and 2–5 evidence may be in their corresponding Temp folders. Temp is disposable, so do not depend on it for architecture knowledge.

For future work: compile, test the affected partial and complete path plus lift/loop cases, picture count, Rewrite/Next/Back/audio cancellation; check native landscape layout if UI changes; verify one alphabet after shared-code changes. Save through Unity in Edit Mode, stop Play, remove preview cameras, restore editor preferences, then update this guide and STATE/TASK. Preserve earlier uncommitted work and all user audio/art assignments.
