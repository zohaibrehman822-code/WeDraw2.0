# Side-by-side completion layout

Current behaviour (2026-12-08): the child's actual filled letter stays visible after completion, slides/shrinks to the left, and the selected reward picture pops in on the right. The existing shared reward title, stars, tap interaction and buttons remain.

## Inspector controls
- Select Canvas/Mode4DrawingPanel in SampleScene2.
- AlphabetCompletionReward controls Letter Move Duration, Completed Letter Position and Completed Letter Scale, plus the existing bounce/pop/bob settings.
- Default letter target is (-215, 12) at uniform scale 0.72. The right reward sits at (215, 12).
- Per-letter pictures/words/audio still belong to Assets/Mode4/Data/Letter_A/B/C assets. See SHARED_ALPHABET_SETUP.md.

## Implementation
- The original LetterTemplate and LetterClip move together, preserving the completed fill; no duplicate letter UI is spawned.
- Reward paper is disabled because the board already supplies opaque white paper. Reward text renders above the template so its white image rectangle cannot clip the title.
- Saved reward stars live under Content to render above the letter. The reward controller explicitly hides them outside completion.
- Reset, Next and reopening restore both letter visuals to centered position zero and scale one, and cancel all reward tweens/audio.
- Mode4SharedPanelSetup now supports the panel nested under Canvas, as found in the user's scene.
- AlphabetBoardLayout uniformly fits the 1600x900 Content to the parent Canvas, centers the board, expands its existing opaque background and preserves the blue artwork's aspect ratio. The main Canvas settings are unchanged.
- All UI is authored and saved in SampleScene2; runtime code only updates existing objects and meshes.

## Review / verification
- Actual A/B/C pointer tracing and thumb-only tutorials passed with matching template/ink transforms at completion.
- Review pass 1 found a title overlap from the letter's white rectangle; pass 2 fixed layering. Later wide review found under-screen bleed, fixed by expanding the existing opaque board backdrop.
- Reference 1920x1080, wide 2400x1080, tablet 1600x1200 and portrait 1080x1920 checks passed: square letter, centered board, separated pair, controls in bounds and full background coverage.
- Reward tap raycast reached the right-hand picture. Next restored centered full-size B geometry.
- Reset during leftward movement restored tracing geometry, cleared completion, hid stars and prevented delayed reward revival.
- Restore point: Temp/restore/Mode4SideBySide. Captures/results: Temp/Mode4SideBySide.
- Existing ImageFill missing-manager and empty JSON errors were observed; no new compiler errors.
