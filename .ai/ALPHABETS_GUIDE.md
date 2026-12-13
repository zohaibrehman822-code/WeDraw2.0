# Mode4 Alphabets — Implementation Reference

Last verified: 2026-12-13. Scope: uppercase A–Z guided tracing in `SampleScene2`.

Read `STATE.md` and `TASK.md` first, then this file when changing alphabets. This is a current setup reference, not a changelog. Actual scripts, lesson assets and scene references take precedence if they differ. Update this guide after changing the system. For numbers, use [NUMBERS_GUIDE.md](NUMBERS_GUIDE.md).

## Scene and navigation

- Scene: `Assets/Scenes/SampleScene2.unity`; Unity `6000.5.2f1`; existing uGUI/TMP and DOTween.
- Main-menu Mode4 button is named `MainMenuPanel/CommingSoonMode`. It hides the menu and shows `Canvas Alphabet Selection/GuidedCategoryPanel`.
- Category `Content/AlphabetsButton` hides category and opens `Canvas Alphabet Selection/AlphabetSelectionPanel`.
- All 26 selection buttons load one board: `Canvas GuideMode Drawing Panel/Mode4DrawingPanel`.
- Drawing Back returns to alphabet selection. Selection Back returns to the main menu. The final lesson's Choose a letter also returns to alphabet selection.
- Use these full hierarchy paths. Inactive legacy objects can have the same names; avoid global first-name lookups.
- Drawing panels are saved inactive. Every UI object is authored in the scene; runtime code changes existing objects only.

## How a lesson runs

1. A saved selection Button invokes its `AlphabetLessonButton.OpenLesson()`; its Inspector holds Panel and Lesson references.
2. `AlphabetLessonPanel.OpenLesson()` cancels previous input/tutorial/reward/audio, applies the selected data, template, clip, ink material and Demo Speed, then opens the board.
3. The opening tutorial moves only the thumb through the full path. It does not color, celebrate, or play completion audio. Afterwards input starts at the first dot.
4. The child follows the ordered path. The hand guides current progress, ink follows smoothly, and each section fills through its own mask. Out-of-path movement pauses progress and can resume near the last valid point.
5. `liftBefore` determines whether the next section needs a new touch. A data section is not necessarily a separate finger stroke: A's two legs and B's two curves are joined.
6. Genuine completion triggers the existing reward: finished colored letter bounces/moves left; object pops on the right with stars; five saved balloons float upward on every completion.
7. Celebration audio plays first, then the lesson voice. Picture taps bounce/replay the voice. Early taps animate without interrupting the initial audio sequence.
8. Rewrite clears input, ink, reward, balloons and audio and returns to the start; it does not run the opening tutorial again. Opening another lesson runs its tutorial. Next follows the board's Lessons array.

## Data and Inspector assignments

Each letter is an `AlphabetLesson` ScriptableObject at `Assets/Mode4/Data/Letter_A.asset` through `Letter_Z.asset`.

| Inspector field | Purpose |
| --- | --- |
| Letter | Identifier used for content and tracing rules; preserve uppercase A–Z. |
| Reward Picture / Reward Word | Object sprite and title/tap wording. Supplied objects live in `Assets/Mode4/sprites/Objects`. |
| Completion Voice | Letter/word voice after celebration and on picture taps. |
| Object Tap Voice | Fallback for both completion and taps if Completion Voice is empty. |
| Success Sound | Fallback celebration when the board's shared Celebration Sound is unassigned. |
| Show Apple Face | Enables saved eyes/smile on the plain apple. Disable for other objects or artwork already containing a face. |
| Demo Speed | Opening thumb speed; higher is faster. |
| Letter Sprite / Clip Sprite | Visible outline/template and the stencil clip. They must use the same coordinates as paths/masks. |
| Stroke Masks / Ink Material / Use Progress Texture | Saved fill tiles and curved-progress shader settings. A retains its existing straight-mask setup; preserve it. |
| Ink Color | Per-lesson fill color; do not assume a fixed global color. |
| Strokes | Ordered normalized start/end/points, liftBefore and instruction for each section. |

Shared sound: select `Canvas GuideMode Drawing Panel/Mode4DrawingPanel`, component **Alphabet Completion Reward**, field **Celebration Sound**. It uses `Assets/Mode4/Audio/Well Done Celebration Medium Test 03.wav`.

Assign voices on the lesson asset, not on scene AudioSources. Saved `RewardVoice` and `RewardEffects` are children of the board, outside hidden reward artwork, so celebration can start immediately. Preserve all user-assigned audio; empty voice slots are supported.

## Approved writing flows and current rewards

“Lift” below means a new touch. Arrows without a lift remain continuous.

| Letter | Writing order | Reward Word |
| --- | --- | --- |
| A | Bottom-left up `/`, then down `\` continuously; lift; middle bar left-to-right. | Apple |
| B | Stem down; lift; upper then lower right curves continuously. | Ball |
| C | Upper-right around left to lower-right, continuous. | Empty currently; Cat picture assigned. |
| D | Stem down; lift; top around right curve to bottom. | Duck |
| E | Stem down; lift between top, middle and bottom bars, all left-to-right. | Egg |
| F | Stem down; separate top and middle bars left-to-right. | Fish |
| G | Upper-right around left/bottom, up right, then middle bar right-to-left; continuous. | Goat |
| H | Left stem down; lift; right stem down; lift; middle bar left-to-right. | House |
| I | Center stem down; lift; top bar left-to-right; lift; bottom bar left-to-right. | Igloo |
| J | Stem down into bottom hook; lift; top bar left-to-right. | Jam |
| K | Stem down; lift; upper-right to middle; lift; middle to lower-right. | Kite |
| L | Down then right, continuous. | Lion |
| M | Left stem down; lift; top-left to lower middle, top-right, then down right stem continuously. | Mushroom |
| N | Left stem down; lift; top-left to bottom-right to top-right continuously. | Nuts |
| O | Start top, full loop counterclockwise via left side. | Octopus |
| P | Stem down; lift; top around right curve to middle-left. | Parrot |
| Q | O loop; lift; short tail upper-left to lower-right. | Queen |
| R | P sequence; lift; middle to lower-right diagonal. | Robot |
| S | Upper-right through upper and lower curves to bottom-left, continuous. | Socks |
| T | Stem down; lift; top bar left-to-right. | Table |
| U | Left-top down, around bottom, up to right-top, continuous. | Umbrella |
| V | Top-left to bottom to top-right, continuous. | Vase |
| W | Continuous down/up/down/up zigzag. | Whale |
| X | Top-left to bottom-right; lift; top-right to bottom-left. | X-ray Fish |
| Y | Top-left to junction; lift; top-right to junction then bottom continuously. | Yoyo |
| Z | Top-left to top-right to bottom-left to bottom-right, continuous. | Zebra |

C's existing `rewardWord` is blank, so its Cat picture appears with fallback “You wrote C!” wording. To request “C for Cat”, set that asset's Reward Word to `Cat`; do not silently change existing data during other work.

## Important scripts and saved objects

All scripts below are in `Assets/Mode4/scripts/`.

| File | Change here for |
| --- | --- |
| `AlphabetLesson.cs` | Data schema, reward/voice/tutorial/path fields. Shared with numbers. |
| `AlphabetLessonButton.cs` | Selection-to-lesson binding. |
| `AlphabetLessonPanel.cs` | Loading, cancellation and ordered Next/final return. Shared with number board using a separate Lessons array. |
| `AlphabetTracingController.cs` | Pointer input, tolerance/resume, smoothing, thumb tutorial, lift/join transitions and genuine completion. |
| `AlphabetTraceGraphic.cs` | Path sampling/projection, ink geometry and mask/progress rendering. |
| `AlphabetCompletionReward.cs` | DOTween reward, content, voice sequence, picture tap, Rewrite/Next. Also supports numeric counting slots; retain both modes. |
| `AlphabetBalloonCelebration.cs` | Five saved balloon positions/timing/tints and replay/reset. |
| `AlphabetBoardLayout.cs` | Centered uniform fit and background coverage. |
| `Editor/Mode4SceneSetup.cs` | Original A authoring. |
| `Editor/Mode4AlphabetSetup.cs` | Letter paths and mask generation; original B/C authoring. |
| `Editor/Mode4ExtendedAlphabetSetup.cs` | Missing D–Z asset authoring in groups. |
| `Editor/Mode4SharedPanelSetup.cs` | Shared alphabet board wiring, lesson order, selection bindings and saved guidance/reward objects. |
| `Editor/Mode4GuideCanvasSetup.cs` | Guide Canvas lookup/layout/migration. |

Board objects: `Content/LetterTemplate`, `Content/LetterClip/TracingSurface`, `Content/GuideHand`, `Content/Instruction`, `Content/Stroke1...`, `Content/CompletionReward/RewardObject`, Back/Reset buttons, root audio sources and `CelebrationBalloons`. The data loader applies sprites/materials to these existing references.

## Artwork, masks and special cases

- Source letters and derived assets: `Assets/Mode4/sprites/Alphabets`.
- Most generated letters use a centered square crop and normalized paths (origin bottom-left). Visible template, clip and paths must share this coordinate system.
- Curved lessons use vertically stacked 768-square tiles: one per path section plus a full-union tile. Alpha restricts each region; red stores progress along that section. Black outlines/dashes remain visible. Exclude enclosed white counters from ink masks.
- A retains its original straight-stroke setup. Changing only a sprite cannot update tracing geometry.
- Exclusive ownership masks prevent filling a neighboring, untraced stroke. The complete union avoids seams at completion.
- Closed O/Q loops reject touching near the end/start to skip the loop. Keep the controller's closed-path guard when changing input.
- W is wider than the ordinary crop: `W_Template.png` is padded to 2048 square; its artwork, masks and paths use matching coordinates.
- Preserve supplied filenames, including `M (Uppercase) (1).jpeg`, `y (Uppercase).jpeg`, and `Z  (Uppercase).jpeg` (two spaces before the bracket).
- `Objects/Whale_Reward.asset` uses the full Whale texture. The source's first automatic slice is a tiny stray fragment; do not switch back to that slice or change original slice IDs.

## Layout constraints

- Target: landscape phones. Both dedicated Canvases use 2560×1440 reference sizing; alphabet selection uses Expand.
- `AlphabetBoardLayout` uniformly fits centered 1600×900 board content to its parent; background covers separately at its own aspect. Keep image Preserve Aspect and existing anchors/scales.
- Canonical alphabet selection currently uses glossy mint-rim/cream board art and tiles from `sprites/SelectAlphabet`, with 7 columns × 4 rows and the final five centered.
- Back art: `Assets/NewUI/GameMainMenu/Back-Button-1.png`; Reset: `Assets/Refresh-Button.png`; background art: `Assets/NewUI/GameStartPanel`.
- Do not rerun broad authoring utilities for a small visual change: inspect their target lookup and layout writes first. Some older notes/utilities describe earlier selection layouts or global name lookups; the saved canonical scene is authoritative.

## Starting points for future changes

- **Picture, word, sound, demo speed or color:** edit the relevant Letter asset. No board duplication or UI construction is needed.
- **Stroke direction/order:** confirm the intended gesture/lifts, update authoring paths and matching lesson data. Regenerate matching masks/progress if geometry/ownership changes. Existing builders skip existing assets; changing their code alone does not update an existing lesson. Preserve GUIDs and reward/audio settings when updating tracing fields in place.
- **Add another lesson:** author its complete data/art/masks, create a saved selection button with one binding, and include it in the correct board's ordered Lessons array. Existing uppercase builders cap A–Z; extend intentionally if scope changes.
- **Guidance/input behavior:** modify controller/graphic narrowly and check both alphabets and numbers because they share code.
- **Reward behavior/layout:** change the saved board and reward component, preserving counted-number mode and audio cancellation.

After a change: compile; test the affected tutorial/partial input/lifts/completion and reward; verify Rewrite, Next, Back and audio cancellation. For geometry changes check mask exclusivity/union and closed-loop shortcuts. For UI changes inspect 1280×720 and 2340×1080 native Canvas renders, text bounds and control-center hits. Save in Edit Mode, restore preview preferences, and update this guide plus STATE/TASK. Physical-device/notch/build checks have not been performed. Historical group notes in `.ai` are optional deeper evidence, not the primary current reference.
