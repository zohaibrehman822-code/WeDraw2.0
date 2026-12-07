# A for Apple reward

A now uses the shared alphabet panel. See SHARED_ALPHABET_SETUP.md for the current setup.

- Scene: Assets/Scenes/SampleScene2.unity, shared root Mode4DrawingPanel.
- Saved reward UI: Content/CompletionReward; illustration: RewardObject.
- Select Assets/Mode4/Data/Letter_A.asset to assign Reward Picture, Reward Word, Completion Voice, Object Tap Voice and Success Sound.
- The supplied Apple picture and word are already assigned. Audio slots are intentionally empty.
- Completion keeps the filled A on the left and pops Apple on the right. See SIDE_BY_SIDE_REWARD.md for current layout tuning.
- Show Apple Face adds the saved eyes/smile overlay; disable it if replacement artwork has its own face.
- Animation durations/bob height remain on the shared root's AlphabetCompletionReward component.
- Tutorial speed is per-letter Demo Speed on Letter_A.asset.
- Original apple reward and current shared-board integration passed Play checks. Captures are in Temp/Mode4Apple and Temp/Mode4Shared.

Earlier instructions to put letter-specific clips directly on the scene component are superseded by the letter assets.
