# Active Task

Status: COMPLETE
Last updated: 2026-12-12

## Objective
Implement number 1 guided tracing in a new panel inside Canvas GuideMode Drawing Panel. One top-to-bottom stroke, one Apple reward, same flow as alphabets; voice slots empty.

## Result
- Saved NumberDrawingPanel under requested Canvas in Assets/Scenes/SampleScene2.unity.
- NumberSelectionPanel/Content/Number1Button opens Assets/Mode4/Data/Number_1.asset; drawing Back/Choose returns to number selection.
- Reused existing tracing/tutorial/reward/layout/balloon components; all references internal to number board, no runtime-created UI.
- Source Assets/Mode4/sprites/Numbers/1.jpeg preserved; three derived template/mask/progress PNGs next to it. Apple.png assigned.
- Opening thumb only, single downward stroke, side-by-side 1 Apple reward, five balloons each completion, existing celebration sound; number voices empty.
- AlphabetCompletionReward formats numeric title/navigation labels. A-Z data assets unchanged.
- New editor authoring menu WeDraw/Mode4/Create Number One Lesson; rerun preserves Number_1 settings and unique board.

## Verification
- Actual Play pointer tests: tutorial without ink/reward/audio; bottom-start guard; half-fill/outside/resume; genuine completion/celebration; tap/Rewrite/recompletion; Choose/Back; existing A entry passed.
- Mask nonempty and union matches. No original-board scene refs/missing scripts. Native Canvas camera reward checks at 1280x720 and 2340x1080 passed text/control bounds; actual partial/full 2560x1440 and wide reward previews reviewed.
- All 26 original lesson hashes unchanged; no Mode4 source compile errors. No device/build test.
- User interrupted initial previews then granted control; interrupted results discarded and fresh checks passed.
- Scene saved, inactive defaults, Play stopped, runInBackground restored. Restore Temp/restore/NumberOne; evidence Temp/NumberOne.

## Inspector
- Number_1.asset: Reward Picture, Completion Voice, Object Tap Voice, Demo Speed.
- NumberDrawingPanel / Alphabet Completion Reward: Celebration Sound.

## Next
Await review or more number lessons.
