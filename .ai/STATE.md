# Current Project State

Memory initialized: YES
Last updated: 2026-12-13

## Current Goal
- COMPLETE: added ALPHABETS_GUIDE.md and NUMBERS_GUIDE.md as current implementation references. Alphabets A-Z and numbers 1-10 remain implemented; this documentation task changed no gameplay.

## Focused References
- For alphabet changes read .ai/ALPHABETS_GUIDE.md: canonical panels, approved flows/rewards, scripts, Inspector slots, artwork exceptions and change workflow.
- For number changes read .ai/NUMBERS_GUIDE.md: 1-10 paths/counts, shared class reuse, saved slots, padded 10, authoring caps and extension steps.
- These are primary current references; older group notes are historical detail. Scripts/assets/scene remain authoritative. MAP links both guides.

## Guided Navigation
- Scene: Assets/Scenes/SampleScene2.unity (Unity 6000.5.2f1).
- MainMenuPanel/CommingSoonMode is Mode4 entry: closes menu and opens Canvas Alphabet Selection/GuidedCategoryPanel.
- Category Alphabets opens canonical AlphabetSelectionPanel; Numbers opens NumberSelectionPanel. Number selection Back returns to category. Alphabet selection Back retains main-menu route.
- Alphabet board: Canvas GuideMode Drawing Panel/Mode4DrawingPanel. Number board: same Canvas/NumberDrawingPanel. Both saved inactive; all UI scene-authored, never built at runtime.

## Numbers 1-10
- Assets/Mode4/Data/Number_1.asset through Number_10.asset reuse AlphabetLesson, AlphabetLessonPanel, AlphabetLessonButton, tracing/reward/layout components.
- Selection: ten centered 220x180 buttons in 5 columns x 2 rows, pitch260/210, with existing title/Back. Each has one lesson callback.
- 1: straight down, Apple. Existing lesson asset unchanged.
- 2: upper-left around top curve, down-left, bottom bar right; continuous. Reward 2 Ducks (Duck.png).
- 3: upper-left around upper curve to middle-left, then lower curve to bottom-left; continuous. Reward 3 Balls (Ball.png).
- 4: top down-left then right continuously; lift; vertical stem down. Reward 4 Fish (Fish.png).
- 5: top-left down and around lower curve to bottom-left continuously; lift; top bar left-to-right. Reward 5 Kites (Kite.png).
- 6: upper-right around left, down and around lower loop, continuous; 6 Cats (Cat.png).
- 7: top bar right then down diagonal, continuous; 7 Mushrooms (Mushroom.png).
- 8: top-left arc -> lower loop -> upper-right arc back to top, continuous figure-eight; 8 Parrots (Parrot.png).
- 9: upper loop then right side down/bottom-left hook, continuous; 9 Yoyos (Yoyo.png).
- 10: 1 diagonal tip then stem down; lift; 0 from top counterclockwise; 10 Eggs (Egg.jpeg).
- User confirmed all flows, counting pictures, and ten-button layout. New number voice/success clips empty; existing shared celebration retained.
- Source Numbers/1.jpeg through 10.jpeg preserved. Derived *_Template.png, *_TraceMask.png, *_StrokeProgress.png in the same folder. Uniform square crop; 10 has a padded 2048-square template to preserve the full wide silhouette. No source importer/GUID edits.
- Enclosed counters excluded for 4/6/8/9/10. 4 stem/5 bar isolated. 6/8/9 use joined no-lift path sections and exclusive nearest-path masks to avoid progress ambiguity at loop junctions; closed-loop shortcut guard reused. 10 digits have separate masks.
- Ten saved CountingPicture children under number board Content/CompletionReward/RewardObject. AlphabetCompletionReward configures count, sprites and centered rows without creating objects. Child buttons tap same reward voice/animation.
- Count>1 hides the parent single Image/face. Returning to 1 restores original single apple and hides all count slots. Alphabet reward has no count slots and keeps existing behavior.
- Number title uses numeric count plus plural rewardWord; Next number for 1-9, Choose a number for 10. Rewards/balloons/audio/reset/navigation cancel as before.
- Editor: Mode4ExtendedNumberSetup.Build() creates missing 2-5 assets; BuildSixToTen() creates missing 6-10 assets then Mode4NumberSetup.Build() configures all contiguous available number lessons/buttons. Reruns preserve assets/Inspector edits and unique callbacks.

## Alphabet State / Constraints
- All 26 uppercase lessons still share one board; source/data and selection polish unchanged by this task.
- Glossy AlphabetSelectionPanel: mint-rim board, glossy sprites in sprites/SelectAlphabet; dedicated 2560x1440 Expand scaler, centered contents, aspect-preserved art.
- Guide Canvas also uses 2560x1440; AlphabetBoardLayout uniformly fits centered 1600x900 content, background covers viewport. Landscape phones are target. No runtime-created UI.
- Opening thumb never fills ink or rewards; per-lesson Demo Speed adjustable. Filled glyph moves left beside reward; five balloons on every genuine completion.
- Shared celebration plays before lesson Completion Voice; picture taps replay Completion Voice (Object Tap Voice fallback). Navigation/Rewrite cancel sound and animations.
- O/Q closed-loop shortcut guard retained. Original M/Y/Z source filenames retained; W uses padded square template and Whale uses full Whale_Reward sprite.

## Inspector / Important Files
- Number/Letter lesson assets: Reward Picture, Reward Word, Completion Voice, Object Tap Voice, Demo Speed.
- NumberDrawingPanel / Alphabet Completion Reward: Celebration Sound and ten saved countingPictures refs. Same shared sound on alphabet board.
- Assets/Mode4/scripts/Editor/Mode4NumberSetup.cs
- Assets/Mode4/scripts/Editor/Mode4ExtendedNumberSetup.cs
- Assets/Mode4/scripts/AlphabetCompletionReward.cs
- Assets/Mode4/scripts/AlphabetTracingController.cs, AlphabetTraceGraphic.cs, AlphabetLessonPanel.cs

## Latest Verification
- Actual Play pointers passed all 6-10 tutorials without ink/reward/audio, required continuous touch/lifts, closed-loop shortcut guards, completion/shared celebration, exact picture counts/taps, sequential Next and final Choose.
- 10 actual recompletion/Rewrite reset/audio cancellation passed. All ten button bindings/count resets passed, including restoring the single apple for 1; original A entry/title and Back routes passed.
- Eleven native selection control-center raycasts passed at 2560x1440. Selection and ten-Egg reward text/control bounds passed native Canvas/camera checks at 1280x720 and 2340x1080. 8 partial, 10 full reward and selection screenshots inspected.
- Masks nonempty/exclusive/full union; sampled paths inside glyphs. A-Z and Number1-5 assets unchanged; rerun preserves all ten number assets, one number board and one callback/button.
- No Mode4 source compile errors; existing unrelated ImageFill/JSON/render-settings issues remain outside scope. No physical device/build test.
- Saved scene, inactive defaults, Play stopped; temporary cameras removed and runInBackground restored. No commit/push requested. Earlier 2-5 uncommitted work preserved.
- Latest backup Temp/restore/Numbers6to10; evidence/results Temp/Numbers6to10. Earlier 2-5 evidence Temp/Numbers2345.
## Resume
- Await next request. Read TASK and the relevant guide, then only necessary source. Preserve user audio/art assignments and existing project changes.

