# Shared alphabet panel setup

Scene: Assets/Scenes/SampleScene2.unity.
There is one Mode4DrawingPanel for all letters. Selection buttons load letter data into it.

Current layout update (2026-12-09): the panel is nested at Canvas GuideMode Drawing Panel/Mode4DrawingPanel. The old main-Canvas panel was removed; the user BG and two corner decorations are preserved. On completion the actual filled letter moves left and the reward appears on the right. AlphabetBoardLayout preserves centering/scaling and full background coverage under that parent Canvas. See SIDE_BY_SIDE_REWARD.md for details.

## Where to drag pictures and sounds
1. In Project, open Assets/Mode4/Data.
2. Select Letter_A.asset through Letter_Z.asset.
3. In the Inspector, use Reward - drag and drop here:
   - Reward Picture: the reward object sprite.
   - Reward Word: its name, for example Apple. Used for the title and tap prompt.
   - Completion Voice: plays after the shared celebration, and replays on reward picture taps. Assign your letter/word clip here.
   - Object Tap Voice: fallback for completion and picture taps only when Completion Voice is empty.
   - Success Sound: optional fallback when no shared Celebration Sound is assigned.
4. Show Apple Face adds the saved face overlay to the supplied plain apple. Disable it for other objects or artwork that already has a face.
5. Demo Speed controls this letter's opening thumb speed.

A keeps its Apple picture and word. B currently has a Ball picture/word; C has a cat picture with an empty word. All audio slots are currently empty; preserve user assignments. Without a picture, the shared reward celebrates using the letter itself and a You wrote B/C title. Empty audio slots play nothing.

Assign clips to the letter assets, not the scene AudioSources. Voice and effect sources are already wired on the shared board.

## Scene wiring
- Mode4DrawingPanel has AlphabetLessonPanel and AlphabetCompletionReward.
- Content/LetterClip/TracingSurface has the shared tracing controller and graphic.
- Content/CompletionReward contains the saved generic reward layout and RewardObject image.
- A-Z selection buttons have AlphabetLessonButton, with Panel and Lesson assigned.
- AlphabetLessonPanel's Lessons list determines Next order. After the final lesson, Choose a letter returns to selection.
- To add another letter later, provide its tracing data asset, assign it to a saved selection button, and include it in Lessons for Next navigation. Changing only a letter sprite cannot create its tracing path/masks.

## Implementation
- AlphabetLesson.cs stores artwork, tracing paths, masks/material, demo speed and reward/audio settings.
- AlphabetLessonPanel.cs cancels old input/tutorial/reward before applying new letter data.
- AlphabetTraceGraphic.cs reads selected paths and switches between straight and curved masking.
- AlphabetCompletionReward.cs reads per-letter picture/title/audio and uses the saved DOTween layout.
- No UI GameObjects are created at runtime. The existing centered board, anchors and uniform CanvasScaler are retained.
- Editor command: WeDraw > Mode4 > Create or Update Shared Alphabet Panel. Existing assets and user reward assignments are preserved when rerun. Older Mode4 setup menu commands route to this shared setup after migration.
- Restore point: Temp/restore/Mode4Shared. Verification files: Temp/Mode4Shared.

## Verification on 2026-12-07
- A/B/C actual pointer completion, approved lift/continuous rules and correct reward content passed on the same board.
- Sampled 240 A, 433 B and 56 C tutorial frames without ink or rewards. No UI RectTransforms were created during lesson changes/completion.
- Next A-to-B-to-C, final return to selection, rapid A/B/C/A switching, Reset and Back passed.
- Per-letter voice/tap/effect audio and reset cancellation passed using muted silent clips in a temporary lesson copy; no project audio assets changed.
- Curved-to-straight material reset passed. Partial C fill and all three rewards were visually reviewed.
- Reference, wide phone, tablet and portrait layouts preserved letter geometry, centered placement and in-bounds controls.
- Repeating setup preserved data assets and produced one tracing root/controller with correct button bindings. A's pre-existing selection-hide callback was retained.
- Existing ImageFill missing-manager, empty JSON and URP settings errors remain outside this work; no new compiler errors observed.
- Game view/background settings restored, temporary presets removed, Play stopped, scene saved inactive.


## D/E/F extension (2026-12-09)
- Six saved selection buttons now load A-F on the same board, with D Duck/E Egg/F Fish rewards. Sounds remain empty for these lessons.
- E uses four saved progress indicators. See DEF_LESSONS.md for approved stroke/lift order, authoring and current verification.


## Shared completion audio (2026-12-11)
- On Canvas GuideMode Drawing Panel/Mode4DrawingPanel, AlphabetCompletionReward > Celebration Sound references Well Done Celebration Medium Test 03.wav.
- Completion plays celebration immediately, then the selected lesson Completion Voice after playback ends. Picture taps repeat that voice without replaying celebration. Early taps animate but do not interrupt/overlap the initial sequence.
- Letter voice slots remain empty for the user to fill later. No AudioSource assignments are needed from the user.
- Saved RewardVoice/RewardEffects live under the board root, outside hidden reward artwork. Reset/Back/Next and letter changes cancel active/pending audio.

## G/H/I extension (2026-12-11)
- Nine A-I buttons in three rows now load the same board. G Goat, H House and I Igloo rewards assigned; their sound slots remain empty.
- G is continuous, H/I have three separate strokes. See GHI_LESSONS.md for approved direction/order and verification.
- Existing shared completion celebration and A-F lesson assignments are preserved.


## J/K/L extension (2026-12-11)
- Twelve A-L buttons in four columns/three rows open the shared board. J Jam/K Kite/L Lion rewards assigned; new sound slots empty.
- Approved J hook and L are continuous; J top bar and K strokes require lifts. See JKL_LESSONS.md for paths/testing.
- Existing A-I assignments/shared audio preserved.


## M-R extension (2026-12-11)
- Eighteen A-R buttons6x3 load shared board. M Mushroom/N Nuts/O Octopus/P Parrot/Q Queen/R Robot assigned; new sounds empty.
- O/Q full closed loops require full tracing; initial-dot/end shortcuts rejected. Earlier assets/audio preserved. See MNOPQR_LESSONS.md for approved flows and verification.


## S-Z extension (2026-12-12)
- All26 A-Z buttons7x4, final5 centered, load one board. S-Z rewards assigned; their sound slots empty.
- Wide W uses uniform padding; Whale_Reward.asset uses full supplied texture rather than stray tiny slice. Original source/import IDs unchanged.
- See STUVWXYZ_LESSONS.md for approved flows and checks. Existing A-R assets/shared audio preserved.

