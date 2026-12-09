# Active Task

Status: COMPLETE
Last updated: 2026-12-09

## Objective
Use Canvas GuideMode Drawing Panel/Mode4DrawingPanel for guided lessons, preserving the user's BG/two decorations and earlier board/reward/balloon design.

## Result
- Moved original board contents and components, remapped scene/button references, removed old duplicate panel.
- Centered uniform board fitting, aspect-preserved artwork, corner-anchored user decorations, guide Canvas sorting fixed.
- Shared authoring commands now use the new canonical panel and BG.
- No runtime UI creation, lesson data/audio changes, or rejected selection redesign.

## Verification
- A/B/C open the shared target; C completion/reward tap/Choose/A reopen/Rewrite/Close passed.
- Landscape 2560x1440, 1280x720 and 2340x1080 layout checks passed; reward/native button hits checked at small/wide sizes.
- Rebuilding shared setup preserves one panel and original user art IDs. Scene saved; Play stopped; preview settings restored.
- Existing ImageFill missing-manager error remains outside scope. No hardware/build verification.

## Relevant Files
- Assets/Scenes/SampleScene2.unity
- Assets/Mode4/scripts/Editor/Mode4GuideCanvasSetup.cs
- Assets/Mode4/scripts/Editor/Mode4SharedPanelSetup.cs
- Restore: Temp/restore/Mode4GuideCanvas; checks/captures: Temp/Mode4GuideCanvas.

## Next Action
Await user review. Keep canonical panel and user decorations; do not reapply discarded selection polish.
