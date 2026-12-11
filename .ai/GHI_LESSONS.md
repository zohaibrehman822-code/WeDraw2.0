# G/H/I guided lessons

Scene: Assets/Scenes/SampleScene2.unity.
Shared board: Canvas GuideMode Drawing Panel/Mode4DrawingPanel.

## Approved writing flows
- G: start upper-right, counterclockwise around left/bottom, up the right side and finish the middle bar right-to-left, one continuous touch.
- H: left line down, lift, right line down, lift, middle line left-to-right.
- I: center line down, lift, top bar left-to-right, lift, bottom bar left-to-right.

## Content and Inspector
- Assets/Mode4/Data/Letter_G.asset: Goat; Letter_H.asset: House; Letter_I.asset: Igloo.
- Reward pictures/words assigned from supplied Objects PNGs; Show Apple Face off.
- Completion Voice/Object Tap Voice/Success Sound empty. User can assign Completion Voice later; existing shared celebration plays first and picture taps replay that voice.
- Demo Speed controls uncolored opening thumb tutorial.
- Derived centered sprites, TraceMask and StrokeProgress PNGs are beside supplied uppercase JPEGs. Masks partition H/I strokes at junctions; gaps remain unfilled.

## Authoring/layout
- Menu WeDraw > Mode4 > Create or Update G H and I authors missing G-I assets and rebuilds shared board; existing assets/Inspector changes preserved.
- D/E/F menu remains available. Shared setup includes contiguous available A-I assets and nine unique buttons, order A-B-C-D-E-F-G-H-I; final I Choose returns to selection.
- Selection keeps existing button artwork/TMP style; three rows use centered columns and compact heights with title clearance. No runtime UI creation.

## Verification
Actual G/H/I pointer input, required lifts, tutorial without ink/reward/audio, correct rewards/balloons, G-to-H-to-I Next, I Rewrite/recompletion and final Choose passed. Original A-F selection/reset and F-to-G order passed.
New mask ownership/complete union/gaps passed. All A-F lesson hashes unchanged; idempotent authoring preserves all nine assets.
Final title clearance, native button center hits/bounds/text checked at2560x1440,1280x720,2340x1080. Small/wide reward alignment/square geometry/control hits checked. Captures visually reviewed.
Play stopped, preview size/background/mute restored, test presets removed, clean saved scene. Existing unrelated ImageFill/empty JSON Play errors remain. No hardware/build test.
Restore: Temp/restore/Mode4GHI; evidence: Temp/Mode4GHI.
