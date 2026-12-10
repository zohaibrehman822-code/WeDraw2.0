# D/E/F guided lessons

Scene: Assets/Scenes/SampleScene2.unity.
Shared board: Canvas GuideMode Drawing Panel/Mode4DrawingPanel.
Selection: six saved A-F buttons in two centered rows, using the existing button design.

## Writing rules approved by user
- D: vertical stem top-to-bottom, lift, start at top-left and follow the right curve clockwise to bottom-left.
- E: vertical stem top-to-bottom, then top, middle, bottom bars left-to-right, each with a new touch.
- F: vertical stem top-to-bottom, then top and middle bars left-to-right, each with a new touch.
- E uses four saved progress dots. Extra dots hide for lessons with fewer strokes; all dots hide on reward.

## Inspector content
Select Assets/Mode4/Data/Letter_D.asset, Letter_E.asset or Letter_F.asset.
- Reward Picture/Word: assigned Duck/Egg/Fish from supplied Objects images.
- Completion Voice, Object Tap Voice, Success Sound: empty, ready for drag/drop.
- Show Apple Face: off for these objects.
- Demo Speed: opening thumb tutorial speed; tutorial never colors the letter.

Derived centered sprites, TraceMask and StrokeProgress PNGs live beside the supplied alphabet JPEGs. They preserve black outlines/dashes and isolate stroke ownership at junctions; D's hole stays clear.

## Authoring
WeDraw > Mode4 > Create or Update D E and F authors missing D/E/F data, then rebuilds the shared panel. Existing lesson assets and Inspector edits are preserved on rerun.
Older shared setup menus include available A-F assets and retain the canonical GuideMode Canvas. No UI is created at runtime.

## Verification
Actual pointer strokes and required lifts, uncolored tutorial, correct rewards/balloons, D-to-E-to-F Next, final Choose and F Rewrite passed. A/B/C open/reset and C-to-D order checked.
Six-button bounds/native hits passed at 2560x1440,1280x720,2340x1080; small/wide reward bounds/hits, text meshes and square aligned letter geometry passed. Captures visually reviewed.
Atlas tiles are disjoint and equal their completed union; D hole and E/F gaps remain clear. Rebuild preserves lesson hashes and one saved board/six buttons.
Play stopped, original GameView/background restored, test presets removed; clean saved scene. Existing ImageFill/empty JSON errors appeared during Play, unrelated to this work. No hardware/build test.
Restore: Temp/restore/Mode4DEF. Evidence: Temp/Mode4DEF.
