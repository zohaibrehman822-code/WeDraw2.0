# Balloon celebration

The user clarified that celebration runs on every completed guided-letter attempt, including completion after Rewrite. It is not a first-ever saved achievement.

## Scene and Inspector
- Scene: Assets/Scenes/SampleScene2.unity.
- Select Canvas/Mode4DrawingPanel > AlphabetBalloonCelebration.
- Fly Duration controls travel time in seconds; larger is slower.
- Launch Spacing controls the delay between balloons.
- Sway Distance controls gentle sideways movement.
- Five saved Image objects live under CelebrationBalloons, using Assets/Mode4/sprites/Objects/Ballon.png.

## Behaviour
- A genuine child tracing completion starts five staggered bottom-to-top DOTween flights alongside the existing letter/reward animation.
- Balloons are absent during the thumb tutorial and partial tracing.
- All flights use unscaled time. Images preserve aspect ratio and do not block input.
- All balloons hide after the flight. Reset, Next, Back and disabling the panel cancel/hide them immediately.
- Rewrite completion plays the celebration again; no PlayerPrefs completion gate is used.
- UI is authored in edit mode by Mode4SharedPanelSetup and saved in the scene; no runtime UI is instantiated.

## Verification
- Actual A pointer tracing: five balloons rose, all auto-hid, and no balloon appeared during 188 tutorial frames.
- Rewrite plus a second actual A completion replayed all five balloons; UI object count stayed unchanged.
- Reset/Next-to-B/Back cancellation and non-interactive image flags passed.
- Shared C/portrait check uses a staged completed state to verify layout and common reward wiring, independently of the actual A input tests.
- Review captures and results: Temp/Mode4Balloons. Restore point: Temp/restore/Mode4Balloons.
- Portrait C staged completion passed: all five balloons visible mid-flight, proportions preserved, in bounds, auto-hidden afterward.
- Original Game view/background setting restored, portrait preset removed and Play stopped. Setup rerun saved exactly five inactive balloons; scene clean and board inactive.
- Final console had only the existing unrelated ImageFill missing-manager and empty JSON errors; no new compiler errors.
