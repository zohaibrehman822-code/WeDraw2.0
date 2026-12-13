# Project Map

## Agent Entry Points
- AGENTS.md: shared startup, narrow inspection and memory maintenance instructions.
- .ai/STATE.md and TASK.md: current state and active task.
- .ai/ALPHABETS_GUIDE.md: primary current A-Z implementation reference, flows, data/audio slots, scene paths and change instructions.
- .ai/NUMBERS_GUIDE.md: primary current 1-10 implementation reference, counting rewards, lift rules, authoring limits and verification.
- .ai/PROJECT.md and DECISIONS.md: stable context and approved choices.
- .ai/MEMORY.md and TASKS.md: historical detail, loaded selectively.

## Mode4 Alphabet Lessons
- Assets/Scenes/SampleScene2.unity: canonical Canvas Alphabet Selection/AlphabetSelectionPanel and shared Canvas GuideMode Drawing Panel/Mode4DrawingPanel. Use full paths; inactive legacy names may remain.
- Assets/Mode4/Data/Letter_A.asset through Letter_Z.asset: per-letter tracing and reward data. Drag reward pictures/voices/effects here.
- Assets/Mode4/scripts/AlphabetLesson.cs: letter data schema.
- Assets/Mode4/scripts/AlphabetLessonPanel.cs and AlphabetLessonButton.cs: data loading, shared navigation and selection bindings.
- Assets/Mode4/scripts/AlphabetTracingController.cs: input, tutorial, transitions, reset and completion.
- Assets/Mode4/scripts/AlphabetCompletionReward.cs: shared reward animation/content/audio and Retry/Next actions.
- Assets/Mode4/scripts/AlphabetBoardLayout.cs: uniform board fitting and full background coverage under the GuideMode Canvas.
- Assets/Mode4/scripts/AlphabetBalloonCelebration.cs: five saved, non-interactive balloons floating up on each completed attempt; tuning on the shared panel.
- .ai/BALLOONS.md: balloon setup, replay behaviour and verification.
- Canonical AlphabetSelectionPanel has the saved glossy mint-rim design, direct A-Z buttons and dedicated Canvas. See ALPHABETS_GUIDE.md; older group notes may describe earlier layouts.
- .ai/SIDE_BY_SIDE_REWARD.md: current filled-letter-left/reward-right layout, tuning and verification.
- Assets/Mode4/scripts/Editor/Mode4AppleRewardSetup.cs: edit-mode reward authoring; preserves assigned audio clips when rerun.
- .ai/APPLE_REWARD.md: reward Inspector setup and verification notes.
- .ai/SHARED_ALPHABET_SETUP.md: current drag-and-drop instructions and verification.
- Assets/Mode4/scripts/Editor/Mode4SharedPanelSetup.cs: migration/shared scene authoring. Older setup menus route here after migration.
- Assets/Mode4/scripts/AlphabetTraceGraphic.cs: paths, projection and masked ink rendering.
- Assets/Mode4/scripts/Editor/Mode4SceneSetup.cs: A editor authoring.
- Assets/Mode4/scripts/Editor/Mode4AlphabetSetup.cs: B/C editor authoring.
- Assets/Mode4/sprites/Alphabets/: supplied letters, centered sprite assets, masks and curve progress textures.
- Assets/Mode4/shaders/ and materials/: curved stroke fill.
- Assets/Mode4/sprites/: board, hand and guidance sprites.

## Shared Artwork
- Assets/NewUI/GameStartPanel/: blue background/splashes.
- Assets/NewUI/GameMainMenu/Back-Button-1.png: Back icon.
- Assets/Refresh-Button.png: Reset icon.

## Other Systems / Configuration
- Assets/Scripts/DrawingMode/, ImageFill/, Mode3/, UI/, Sounds/, Level/: existing systems.
- Assets/Scenes/: SampleScene, SampleScene2 and TestScene.
- Packages/manifest.json: package references and MCP source.
- ProjectSettings/ProjectVersion.txt: required Unity version.
- ProjectSettings/EditorBuildSettings.asset: build scenes; inspect before a build.

- Assets/Mode4/scripts/Editor/Mode4GuideCanvasSetup.cs: edit-mode migration into user Canvas, canonical lookup and aspect/anchor/sorting layout.


- Assets/Mode4/scripts/Editor/Mode4ExtendedAlphabetSetup.cs: D/E/F data authoring and shared setup; .ai/DEF_LESSONS.md documents approved paths/rewards/testing.


- .ai/GHI_LESSONS.md: approved G/H/I paths/rewards, nine-button selection and verification; Mode4ExtendedAlphabetSetup.BuildGHI authors missing G-I assets.


- .ai/JKL_LESSONS.md: J/K/L approved flows/rewards, twelve-button selection and verification; Mode4ExtendedAlphabetSetup.BuildJKL creates missing J-L assets.


- .ai/MNOPQR_LESSONS.md: approved M-R flows/rewards, eighteen-button selection, closed-loop completion guard and verification; Mode4ExtendedAlphabetSetup.BuildMNOPQR creates missing6 assets.


- .ai/STUVWXYZ_LESSONS.md: final S-Z flows/rewards, padded W/full Whale sprite,26-button selection and verification; Mode4ExtendedAlphabetSetup.BuildSTUVWXYZ authors missing8 assets.

