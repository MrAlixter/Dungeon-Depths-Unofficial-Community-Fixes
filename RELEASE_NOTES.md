# Dungeon Depths v13.0 — Unofficial Community Fixes #3

This update adds borderless fullscreen and favourites for spells and special abilities. It also fixes several issues with saves, fusion, shops and combat.

## Interface and controls

- Press **Alt+Enter** to switch between borderless fullscreen and your previous window size and position.
- In the letter-based **Magic** and **Special** menus, press **Shift + the action's letter**, then choose **A–J** to pin it to the first page. Replacing an existing favourite asks for confirmation. Press Shift + the letter again to unpin it. Magic and Special save their shortcuts separately for each character.
- Settings, Controls, About, dungeon generation, character creation, shops and Junk Chime open inside the game window. **Close Menu** defaults to **Esc** and can be rebound in Controls.
- The map, event log and inventory share a darker interface. Invalid or duplicate key bindings preserve the previous settings.

## Saves and fusion

- Manual saves use the same backup and write protection as **F5**. The previous save is kept as a `.bak` file when a slot is overwritten.
- Fusion previews preserve the active character's class, abilities and Junk Chime. Current-format saves in old `.ave` slots can appear in the fusion list.
- Crystal fusion consumes one crystal. Cancelling returns the reserved crystal. Short or missing character names are handled correctly.

## Shops, combat and quests

- The Hypnotist restores the conversation and exit buttons after refunding an unavailable advanced class change.
- Shop searches show the correct prices with discounts and markups. Shop and Junk Chime searches handle unidentified potion names. Empty selections and zero-quantity purchases are handled safely.
- Shady Wizard and Stellar Witch can initialize before the player character is ready. Snare validates bait selection. Gum sale effects use the quantity actually sold.
- **Lurk** makes newly encountered enemies miss their first turn. Enemies killed by damage over time stop acting. Mayue can still use Extra Lives while polymorphed.
- **Ring of the Rabbit** heals correctly on dodge and caps healing at maximum HP. **Breaking an Egg** consumes one Sword of the Brutal. The wait timer handles large or invalid inputs safely.

## Playing

Download `Dungeon-Depths-Community-Test-3.zip` from the release assets, extract it into a separate folder, and run `Dungeon_Depths.exe`. Windows and .NET Framework 4.8 are required. Back up existing saves before trying the build. The game version remains 13.0 and the save format now includes optional favourite shortcuts.

Please include the tag `v13.0-community.3` and steps to reproduce when reporting a bug via GitHub Issues.

Dungeon Depths was created by **VowelHeavyUsername**. **MrAlixter** maintains this unofficial community update. See the README for credits.
