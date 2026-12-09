# Durable Decisions

## D001 - Scene-authored UI
- Status: Active
- User requires all Mode4 UI and generated artwork saved in the project, with no runtime UI creation.
- Scripts belong in Assets/Mode4/scripts; sprites in Assets/Mode4/sprites.

## D002 - Writing directions and lifts
- Status: Active
- A joins the rising left diagonal and falling right diagonal in one touch. Lift, then trace the crossbar left-to-right.
- B traces the stem top-to-bottom. Lift, then trace upper and lower curves continuously from the top.
- C starts upper-right, travels around the left side and finishes lower-right in one touch.
- Earlier A return-up-the-right-leg and right-to-left crossbar proposals are superseded.

## D003 - Tutorial and tracing
- Status: Active
- On opening, the thumb demonstrates the full route once without colouring the letter.
- Tutorial speed is Inspector-adjustable through Demo Speed on the tracing controller.
- Child tracing colours only the appropriate stroke region; adjacent strokes remain unfilled.
- Completion uses one letter-specific Debug.Log per attempt.
- A additionally bounces the finished letter, then shows a smiling apple with stars and A for Apple. Apple tap gives feedback, Retry resets A, and Next opens B. This reward must never run during the opening tutorial.
- Reward voice, apple tap voice and success sound are optional empty Inspector slots until the user supplies clips.
- Current assignment location is the selected AlphabetLesson asset in Assets/Mode4/Data, rather than the shared scene component.

## D004 - Board and screen scaling
- Status: Active
- Use the supplied blue background, wooden board, Back and Refresh artwork in SampleScene2.
- Keep the letter centered and scale uniformly so screen changes do not stretch paths or detach guides.

## D005 - Shared AI memory
- Status: Active
- AGENTS.md is the entry point. STATE.md and TASK.md are compact startup context.
- MEMORY.md and TASKS.md retain historical detail; do not load full history by default.
- Current source/configuration overrides stale historical notes.

## D006 - One shared alphabet board
- Status: Active
- User requested one saved tracing panel for all letters. The separate B/C scene panels are removed.
- AlphabetLesson assets hold per-letter sprites, masks, paths/lifts, demo speed, reward picture/word and audio clips.
- A retains Apple. B/C reward content is user-configurable; preserve assigned pictures/words. Missing pictures fall back to the selected letter.
- Selection and Next load data into the same scene objects. Last-letter Next returns to selection.
- Existing authoring commands must not recreate duplicate letter panels after migration.

## D007 - Completed letter beside its reward
- Status: Active (2026-12-08)
- Keep the child's filled letter visible, move it to the left and pop the selected reward on the right.
- Move the existing template and ink together; do not spawn a duplicate letter or runtime UI.
- Reset and lesson changes restore centered full-size tracing and cancel the transition.
- Use the user's Canvas GuideMode Drawing Panel/Mode4DrawingPanel hierarchy (migrated 2026-12-09). A local AlphabetBoardLayout fits the board without changing the main Canvas settings and covers screen margins with the existing opaque background.

## D008 - Balloons on every guided completion
- Status: Active (2026-12-08)
- User clarified that five balloons should rise on every completed attempt, including after Rewrite, rather than being gated to the first-ever completion.
- Use the supplied Objects/Ballon.png and saved scene images. Do not create runtime UI or persist an achievement flag.
- Launch only from real child completion, not the thumb tutorial. Reset/Next/Back cancel flights, and balloons never block input.

## D009 - Last UI polish discarded
- Status: Reverted at user's request (2026-12-09)
- The landscape UI redesign was undone using the pre-polish scene/scripts. Do not reapply its cards, SelectionContent, InstructionPlate, scale 0.66, prompt-copy change or authoring utility unless requested again.
- Earlier shared lessons, side-by-side completion rewards and five-balloon celebration are retained.
- Landscape phones and preserved sprite proportions remain user preferences for future work; the rejected implementation is not the current layout.

## D010 - User-authored GuideMode Canvas
- Status: Active (2026-12-09)
- Use Canvas GuideMode Drawing Panel/Mode4DrawingPanel. Move original board contents and remap references; remove the old Canvas/Mode4DrawingPanel.
- Preserve the user's BG/decorations, reference resolution and original board styling. Center/fit uniformly, anchor corner art, preserve sprite aspect, and render guide Canvas above main-menu input.
- Landscape phone layouts preserve relative alignment; content scales uniformly rather than retaining fixed physical pixel positions.

