# Pending community fixes

- Random ghost encounters no longer crash when the current character is named Amber and the game uses its default ghost. See [RELEASE_NOTES.md](RELEASE_NOTES.md) for the published changes.

- Player ghosts retain full names containing spaces and correctly recognize the current character's full name.
- Loaded ghosts receive their saved maximum mana. The default ghost receives its configured 20 MP.
- Ghost inventories select up to five distinct available item types without ending early after duplicate random picks.
- Legacy inventories restore durability by item name and include the final mystery potion's identification state.
- Replacement messages discard stale close actions and allow multi-step conversations to continue. Blocked save and load attempts preserve pending conversations.
