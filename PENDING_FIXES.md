# Pending community fixes

These changes are local and are not included in the published Community Fixes #2 build.

- Loading a character from the fullscreen title screen now waits for the map tiles before drawing the dungeon.
- Widescreen fullscreen gives the map and event log the extra width while keeping square tiles and the character sidebar on the right. Combat uses its original compact panel and button spacing, centered over the map. Spell and special selection menus align with the combat panel. The event log extends to the bottom of the sidebar.
- After the hypnotist refunds an unavailable advanced class change, you can return to the conversation and leave the shop.
- The map, inventory and log have matching frames and dark action buttons that fit the game palette in windowed and fullscreen modes.
- Press Alt+Enter to switch between borderless fullscreen and your previous window size and position. The game keeps its current interface scale.
- Embedded menus appear after their layout is ready. Character creation opens at the top, with scrollbars only when its content needs them.
- Character creation opens inside the game window. Close Menu defaults to Escape and can be rebound in Controls. Closing character creation returns to the start menu.
- Closing a shop with no merchant portrait now uses the merchant's usual farewell.
- Controls, Settings, About, dungeon generation settings, shops and Junk Chime now open inside the game window. Large menus can be scrolled, and the Controls save and cancel buttons stay in view.
- Gum's merchant transformation requires selling at least 50 pieces of that gum. Requesting 50 while carrying fewer no longer triggers the effect.
- Shop search results retain the merchant's discounts and markups, so displayed prices match the purchase charge.
- The wait timer safely handles oversized and invalid input. Accepted numbers are limited to 0–1000 turns before conversion, avoiding an overflow error.
- Shop and Junk Chime windows safely handle clearing the last selected item and pressing Inspect on an empty separator row.
- Crystal fusion consumes one Fusion Crystal instead of two. Cancelling still returns the reserved crystal, and crystals carried by the saved partner are retained.
- Fusion name generation safely handles one-letter, vowel-free and missing names, avoiding errors while listing or combining saved characters.
- Lurk's opening surprise now survives enemy initialization: newly spawned foes skip their first turn while Lurk is active, then resume acting normally.
- Selling the Sword of the Brutal during Breaking an Egg no longer removes a second copy. Selling a spare keeps the equipped sword, and an equipped-only sword that was not sold cannot trigger the quest handover. Direct quest handover still consumes one sword.
- Enemies killed by poison, bleeding or burning stop their turn immediately. Polymorphed enemies no longer attack or attempt to revert after death, and repeated death calls cannot repeat their death handling. Mayue can still consume Extra Lives and resume fighting while polymorphed.
- Invalid or duplicate control bindings no longer erase the existing settings. Saving controls keeps the previous configuration as a `.bak` backup, and a failed write leaves the editor open. Missing or damaged controls files use the default keys until new settings are saved.
- Shady Wizard and Stellar Witch no longer check the player's class during construction, avoiding an error when the character is not yet available. Their stock still updates for the current class before conversation.
- The Snare bait selector defaults to Nothing and safely handles an empty selection. Only listed bait can be selected, and an unavailable item can no longer be consumed or reduced to a negative count.

- Manual saves now write a complete replacement before updating the slot and keep the previous file as a `.bak` backup, matching F5 protection. Failed writes report an error without announcing success or removing the legacy save.
- Viewing saved characters for fusion preserves the active character's Junk Chime contents and ability lists. Previewing a character saved on another floor also reads that character's optional inventory correctly.
- Previewing a Cleric/Rogue crystal fusion assigns Necromancer to the fusion candidate instead of changing the current character's class before confirmation.
- Searching the shop or Junk Chime inventory by an unidentified potion's displayed name no longer causes an error. Searches also accept spaces as shown in the item list.
- Ring of the Rabbit correctly converts its 40% healing to HP, stops at maximum health, and no longer causes extreme health values or overflow on repeated dodges.
- Shop purchases require a positive quantity. Services can no longer run for free or issue a refund through a purchase of zero items.
- Current-format saves remain available for fusion after F5 updates an old `.ave` slot. Missing or damaged candidates are handled safely, and reopening fusion no longer duplicates the character list. As before, fusion requires a character saved with the current game version.
