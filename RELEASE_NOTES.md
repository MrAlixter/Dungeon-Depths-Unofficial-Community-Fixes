# Dungeon Depths v13.0 — Unofficial Community Fixes 3.1

This patch fixes a crash in random ghost encounters and corrects how the game restores item data and handles multi-step dialogue.

- **Ghost encounters.** The fallback ghost can appear when your character is named Amber without crashing the game. Player ghosts keep full names containing spaces and start with their saved maximum mana. The fallback ghost starts with 20 MP. Ghosts can carry up to five distinct kinds of eligible items from the fallen character.
- **Legacy inventories.** Item durability is restored by item name even if the order of the inventory has changed. The final mystery potion in the saved list keeps its identification state.
- **Dialogue.** A replacement message no longer triggers an action left over from the previous message. Follow-up dialogue actions can still run in order. Blocked save or load attempts leave the current dialogue available.

## Playing

Download `Dungeon-Depths-Community-Test-3.1.zip` from the release assets, extract it into a separate folder, and run `Dungeon_Depths.exe`. Windows and .NET Framework 4.8 are required. Existing saves from Community Fixes #3 use the same format. Keep a backup before copying them into the new folder.

Please include the tag `v13.0-community.3.1` and steps to reproduce when reporting a bug via GitHub Issues.

Dungeon Depths was created by **VowelHeavyUsername**. **MrAlixter** maintains this unofficial community update. See the README for credits.
