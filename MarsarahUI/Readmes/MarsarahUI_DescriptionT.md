# <strong> Marsarah UI </strong>

**Version:** 1.8.0  
**Author:** Marsarah

---

## <strong> 🧰 About the Mod </strong>

Marsarah UI is a standalone collection of UI and information improvements for Valheim.  
The features originally started as the UI section of **Marsarah Tweaks** and have now been separated into their own mod so players can use the interface improvements without installing the gameplay tweaks.  

The mod adds useful HUD information, improved nameplates and item indicators, detailed object hovers, better loading tips, weather information, and other interface improvements. Most features can be configured independently.

Marsarah UI also includes **ServerSync** support for selected gameplay/information-oriented UI features. Local UI preferences remain local by default, while server administrators can optionally override selected settings.

---

## **Development Notes**

**Deep North / Spoiler Note:** Deep North support is being added progressively. Current support includes Smart Biome gear and biome progression coloring, Deep North enemy classifications and exclusions, Detailed Hovers support for the Frost Foundry and Frigid Kiln, Deep North recipe categorization in Biome-Sorted Crafting Tabs and animal spirit summon tracking.
I am still playing through the biome myself and want to experience the remaining content without spoilers. More Deep North-related UI improvements will be added as I continue my playthrough and discover where they are needed.

**AI Usage Disclosure:** The original UI features were developed as part of my MarsarahMod / Marsarah Tweaks projects. AI tools are now used as part of my development workflow for tasks such as debugging, refactoring, compatibility updates, researching game API changes, and documentation.  
Development remains human-directed: I decide what features are added, how they should behave, and I write code, review and test the changes included in releases. The mod's logo was also created using generative AI.

### **Related Marsarah Mods**

- [**MarsarahTweaks**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahTweaks/) - Gameplay, balance, grind-reduction and quality-of-life tweaks. Marsarah UI includes optional compatibility with some Tweaks features.
- [**MarsarahBuildPieces**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahBuildPieces/) - Custom functional and decorative build pieces, including portals, lights and the Mystical Light Ward.
- Neither mod is required to use Marsarah UI.

---

## <strong> 🔒 Permissions </strong>

Reuploading this mod, whether in part or in full, is **not permitted**.  
Anyone is free to take inspiration or implement similar features, but must do so with their own code and assets.

---

## <strong> 🧱 Requirements </strong>

This mod requires **BepInEx for Valheim**, available here:  
https://valheim.thunderstore.io/package/denikson/BepInExPack_Valheim/

For multiplayer servers using Marsarah UI's Server Overrides, install the mod on the **server** and **all clients**.

---

## <strong> 📦 Installation </strong>

- Unpack the `.zip` file and copy `MarsarahUI.dll` into your `Valheim/BepInEx/plugins` folder.
- Or use a mod manager.

If the server uses Marsarah UI Server Overrides, the mod must also be installed on the server and all connecting clients.

---

## <strong> ⚙️ Configuration </strong>

A config file is generated on first launch:
Valheim/BepInEx/config/Marsarah.MarsarahUI.cfg

Most Marsarah UI settings are local and remain under each player's control. Settings can be changed through the config file or a compatible configuration manager, and most update during gameplay without requiring a restart.

Selected information-oriented features also support synchronized Server Overrides. These use UserChoice by default, allowing players to keep their local preferences unless a server administrator explicitly overrides them.

Updating from v1.0.0:
The configuration layout and setting keys were reorganized in v1.1.0. Existing selections from v1.0.0 may need to be configured again after updating.

Insert temporarily toggles many custom HUD widgets.
Home toggles the Online Players name list while keeping the online-player count visible.

---

## <strong> 💰 Donations </strong>

My mods are and will always be free to use. If you'd like to support my work, you can donate here:  
https://paypal.me/Marsarah9

---

## <strong> ⚡ General & HUD </strong>

### <strong>🔧 UI Style</strong>
- Choose between **3 shared visual styles** for supported UI elements, including the Information Rail, Summon Counter, Sailing HUD and Enhanced Notifications.

### <strong>🔧 UI Display Mode</strong>
- Choose between **Icons** and **Text** display modes for supported UI elements, including the Information Rail, Summon Counter and Sailing HUD.

### <strong>🔧 UI Animations</strong>
- Enables or disables animations for supported UI elements.

### <strong>🔧 Better Loading Tips</strong>
- Replaces the vanilla loading-tip selection with a larger pool of more useful gameplay tips.
- Includes **51 tips** covering controls, progression, combat, building, food, exploration and less-obvious mechanics.
- Intentionally leaves out several very basic vanilla tips in favor of more useful information.
- Only applies when using the **English** localization.

### <strong>🔧 Portal Transition Images</strong>
- Replaces the vanilla teleport screen with custom biome-themed images showing the destination biome.
- Includes images for all nine biomes and 38 alternate biome variations.
- The images are in-game screenshots modified with AI.
- When multiple alternate biomes are active, the image is selected based on priority.
- Modes: **Images, ImagesAndText, Off**.
- **ImagesAndText** also displays the destination biome and active alternate biome names.
- **Off** restores the vanilla teleport screen.

### <strong>🔧 Show Current Day</strong>
- Displays the current world day above the minimap and continues to work in No Map worlds.

### <strong>🔧 Show Current Time</strong>
- Displays the current time above the minimap.
- Modes: **DigitalClock**, **DigitalClock12Hour**, **DayPhases**, **Off**.
- **DigitalClock** uses a 24-hour clock.
- **DigitalClock12Hour** uses a 12-hour clock with AM/PM.
- **DayPhases** uses Night, Dawn, Morning, Day, Afternoon, Evening and Dusk.
- Day Phase coloring can be enabled or disabled independently.
- Continues to work in No Map worlds.

### <strong>🔧 Show Weather Forecast Indicator</strong>
- Displays the next scheduled weather using an icon and countdown near the minimap.
- Uses weather icons embedded directly in the mod.
- If no different weather is scheduled in the forecast window, the current weather is shown with a `--:--` timer.
- Supports Valheim 1.0 alternative-biome forecasting, including **Dark Meadows**.
- Includes mappings for weather used by Seasons and similar environment changes where supported.

### <strong>🔧 Smart Biome Indicator</strong>
- Replaces the normal minimap biome text with a color-coded indicator based on equipped armor and upgrade level.
- Colors progress from **purple** for severely undergeared through red, orange, yellow and **green** for well prepared.
- Evaluates progression from Meadows through Deep North. Other biomes display in white.
- Displays biomes in **green** while wearing the Crown of Valheim.
- If **MarsarahTweaks** is installed and **Gear Upgrade Unlock** is enabled, Smart Biome adjusts its expected armor ranges accordingly.

### <strong>🔧 Alternate Biome Names</strong>
- Displays active alternate biome names on the minimap, including when Smart Biome is enabled.
- Modes: **OneRow, TwoRows, Off**.
- When multiple alternate biomes are active, names are prioritized and additional names are summarized as **+N** when space is limited.
- Supports an optional synchronized server override.

### <strong>🔧 Show Boat Speed</strong>
- Displays current ship speed while steering, with an **R** prefix when reversing.
- Uses custom speedometer icons or text labels, with colors matching the selected UI style.
- Adjusts automatically for different sailing HUD layouts and No Map worlds.

### <strong>🔧 Show Boat Health</strong>
- Displays the controlled boat's remaining health using a compact, textured health bar.
- Uses custom boat icons or text labels, with colors matching the selected UI style.
- Can be enabled independently of Boat Speed.

### <strong>🔧 Show Online Players</strong>
- Displays the total number of online players and up to **20 player names** at the bottom-right.
- Hidden when only one player is online.
- **Home** hides/shows the names while retaining the total online count.

### <strong>🔧 Show Boss Power Expiration Message</strong>
- Displays a center-screen message when an active Forsaken Power expires.

### <strong>🔧 Show Heat Meter in Ashlands</strong>
- Displays a heat meter at the top-center of the screen while relevant Ashlands water/lava heat mechanics are active.

### <strong>🔧 Show Raid Timer</strong>
- Displays the remaining time of an active raid beneath the vanilla raid title.
- Shows the countdown in minutes and seconds.
- Automatically hides when no raid is active or the vanilla raid banner is not visible.

### <strong>🔧 Status Effects Under Minimap</strong>
- Moves status effects into a compact vertical layout below the minimap.
- Repositions and resizes the sailing wind indicator and sailing controls to avoid overlap.
- Boat Speed and Boat Health automatically move with the adjusted sailing UI.
- Automatically restores the vanilla layout when disabled or when No Map mode is active.

### <strong>🔧 Global Chat By Default</strong>
- Makes normal chat messages global by default without requiring the player to manually select Shout.
- Preserves the player's original capitalization.
- Explicit commands such as **/w and /say** continue to work normally.
- Supports an optional synced server override.

### <strong>🔧 Logon Screen Character Statistics</strong>
- Adds an optional statistics panel to the character selection screen.
- Displays **19 character statistics** covering playtime, combat, survival, crafting, homestead activities, travel and exploration.
- Also displays a conditional notable fact based on the selected character's history. This is not to be confused with the vanilla achievements.
- List of facts:
  - Unusual death facts:
    - The Forest Remembers: Killed by a falling tree at least 1 time.
    - Curiosity Won: Killed by the edge of the world at least 1 time.
    - Occupational Hazard: Killed by a cart at least 1 time.
    - Flight Test Failed: Killed by a catapult at least 1 time.
    - Workplace Safety Violation: Killed by a drawbridge at least 1 time.
    - Disposal Error: Killed by the obliterator at least 1 time.
    - Security System Working as Intended: Killed by a turret at least 1 time.
    - Captain Went Down With the Ship: Killed by a boat at least 1 time.
    - The Floor Was Lava: Killed by Ashlands lava at least 1 time.
    - Hostile Waters: Killed by the Ashlands ocean at least 1 time.
  - Repeated death facts:
    - Natural Enemy: Gravity: Died from falling at least 3 times.
    - Swimming Lessons Recommended: Drowned at least 2 times.
    - Ventilation Required: Died from smoke inhalation at least 2 times.
    - Own Worst Enemy: Died by own hand at least 2 times.
    - Fire Safety Optional: Burned to death at least 3 times.
    - Should Have Packed a Cloak: Frozen to death at least 3 times.
    - Poison Control: Died from poison at least 3 times.
  - Activity & Events facts
    - The Finishing Touch: Dealt the final blow to at least 5 bosses.
    - The Ones That Got Away: Lost at least 10 fish.
    - Odin's HR Has Been Notified: Hit a raven at least 5 times.
    - Necromancy Is a Hobby: Summoned at least 250 skeletons.
    - Retrieval Specialist: Opened at least 5 tombstones belonging to other players.
    - Born in a Barn: At least 100 more doors opened than closed, with at least 10% of opened doors left unclosed.
    - Thar She Blows: Caused at least 5 leviathans to sink.
    - Treasure Hunter: Found at least 10 treasures from buried treasure and location treasure counters combined.
      - Note: Dungeon treasure is intentionally excluded.
    - Captain: Traveled at least 100 km while sailing at the helm.
    - Measure Twice, Build Once? Built at least 100 pieces and removed at least 50% as many pieces as were built.
  - Level 100 skill facts:
    - Mountain Goat: Jump level 100.
    - Still Faster Than a Boat: Swim level 100.
    - You Were Never Here: Sneak level 100.
    - The Forest Definitely Remembers: Wood Cutting level 100.
    - Professional Rock Argument: Pickaxes level 100.
    - Not Today: Blocking level 100.
    - Cardio Is a Lifestyle: Run level 100.
    - Fish Fear Me: Fishing level 100.
    - Born in the Saddle: Ride level 100.
    - Outstanding in the Field: Farming level 100.
    - Yes, Chef: Cooking level 100.
  - Master Skill fact:
    - Master of Everything: Every vanilla skill has reached level 100.
    - When Master of Everything qualifies, the individual level 100 skill facts are not added to the random pool. Master of Everything represents the achievement instead.


## <strong> ⚡ Information Rail </strong>
- The Information Rail can be repositioned using exact **X/Y coordinates** and scaled independently.
- The separate top-center Enemy Rail can also be repositioned and scaled independently.
- The Enemy Detector now defaults to **TopCenter** for new configurations.

### <strong>🔧 Information Rail</strong>
- Adds a unified information area at the bottom-left of the HUD.
- Inventory Weight, Free Slots, Enemy Detector and temporary Skill Progress information use the Information Rail.
- Temporary elements use the shared UI Animations setting.
- Appearance follows the selected UI Style, with different backgrounds, borders, icons and colors.
- Supports the shared **Icons** and **Text** display modes.
- The Enemy Detector can optionally be moved out of the rail to a separate top-center display.
- The Summon Counter remains separate but follows the shared UI Style and Display Mode.

### <strong>🔧 Inventory Weight and Free Slots</strong>
- Displays inventory information inside the Information Rail.
- Modes: **WeightAndFreeSlots, WeightOnly, FreeSlotsOnly, Off**.
- Weight uses a filling bar and current/max weight display.
- Free Slots shows remaining inventory slots.
- Colors and presentation follow the selected Information Rail style.

### <strong>🔧 Enemy Detector</strong>
- Counts nearby characters within **30 meters**.
- Modes: **Consolidated, Split, SplitDeepNorth, Off**.
- Consolidated combines hostile enemies into a single counter.
- Split separates normal, tough and boss enemies into individual counters.
- SplitDeepNorth additionally separates lesser Deep North enemies into their own counter.
- Bosses and minibosses count as normal enemies while using Consolidated mode.
- Neutral Dvergr are shown separately until aggravated.
- Other players, Deer, Hare, Seals, Baby Seals, village Shadows, Kvastur, summoned roots, T.W.I.G. and tamed creatures are excluded from the hostile count.
- Enemies in the lesser category are: Frozen Greydwarf, Frozen Greydwarf Shaman and Deep North Skeleton.
- Enemies in the tough category are: Troll, Bjorn, Abomination, Writhan, Stone Golem, Fuling Berserker, Vile Bear, Seeker Soldier, Gjall, Fallen Valkyrie, Morgen, Serpent, Bonemaw, Barka and Gammeltroll.
- Can be displayed inside the Information Rail or moved to a separate top-center display.
- Uses the shared Information Rail visual style and Icons/Text display mode.

### <strong>🔧 Show Summon Counter</strong>
- Displays active summoned skeletons from the Dead Raiser and animal spirits from the Spirit Caller.
- Skeletons and animal spirits are counted separately and displayed vertically when both types of summons are active.
- Summoned Trolls are not counted.
- Counters only appear while their respective summons are active.
- Uses the shared Information Rail visual style and Icons/Text display mode.
- Can be repositioned using exact **X/Y coordinates** and scaled independently.

### <strong>🔧 Show Skill Progress</strong>
- Displays a temporary progress bar along the bottom edge of the screen when a skill advances to a new whole percentage toward its next level.
- Skill progress information can appear in **Enhanced Notifications** or the **Information Rail**.
- When Notification Mode is Vanilla, skill progress information appears in the Information Rail.
- Run skill progress is intentionally excluded.
- Selectable bar colors: **Gold, White, Green, Blue, Cyan, Red, Purple**.


## <strong> ⚡ Items & Interaction</strong>

### <strong>🔧 Biome-Sorted Crafting Tabs</strong>
- Organizes crafting recipes into contextual tabs.
- Modes: **Scrolling, MultipleRows, Off**.
- Standard crafting stations organize recipes by biome.
- The Mead Kettle uses **Recovery, Resist and Utility** categories.
- The Food Preparation Table uses biome categories together with a separate **Feasts** category.
- Normal hand crafting does not show custom tabs; with **nocost** enabled, hand crafting shows all available categories while active crafting stations keep their normal station-specific tabs.
- Only tabs containing available recipes are shown.
- Unclassified and modded recipes remain available under **Other**.
- Includes Deep North recipe categorization.
- When MarsarahTweaks **Early Linen Cape** is enabled, the Linen Cape is categorized under Swamp to match the modified progression.
- Includes a synchronized server override with **UserChoice, Scrolling, MultipleRows and Off**.
- Craftable recipes are prioritized at the top while retaining the configured recipe sorting.

### <strong>🔧 Show Owned Resources In Build Menu</strong>
- Displays resource requirements as **required / owned** values in build and crafting requirement displays.
- Example: `2/20` when 2 Wood is required and 20 is owned.
- Automatically steps aside when **Craft From Containers** is installed.

### <strong>🔧 Expanded Grausten Chest View</strong>
- Expands the Grausten Chest inventory window to display all 40 slots without scrolling.
- Preserves the original item slot size.
- Does not affect other containers.

### <strong>🔧 Compact Wardrobe View</strong>
- Expands the Wardrobe inventory window to display all 50 slots without scrolling.
- Reduces item slot sizes to 75% of their original size.
- Does not affect other containers.

### <strong>🔧 Enemy Nameplate Mode</strong>
- Reworks character nameplates with larger health bars, clearer colors and configurable display distance.
- Bosses, enemies, neutral/tamed characters, normal players and PVP-enabled players use distinct colors.
- Alerted and aggravated states change creature-name colors.
- Modes: **BarsOnly, BarsWithHealth, BarsWithPercent, BarsWithBoth, Off**.

### <strong>🔧 Enemy Nameplate Distance (%)</strong>
- Adjusts the maximum display distance of regular nameplates relative to vanilla.
- Range: **50%–200%**, with 100% preserving the vanilla distance.
- Default: **200%**, maintaining twice the vanilla distance.
- Requires Enemy Nameplate Mode to be enabled.
- Does not affect the separate boss nameplate display distance. 

### <strong>🔧 Show Taming Progress</strong>
- Displays the current taming percentage beneath the creature's health bar while an animal is acclimatizing.
- Works independently of Enemy Nameplate Mode.

### <strong>🔧 Item Quality Indicator</strong>
- Replaces the vanilla item-quality number with repeated symbols.
- Layouts: **Horizontal, Vertical, Off**.
- Symbols: **Star ★, Circle ●, Diamond ◆, Empty Diamond ◇**.
- Colors: **White, Yellow, Green, Red, Blue, Cyan**.

### <strong>🔧 Better Item Durability Bar</strong>
- Uses a textured durability bar that transitions from green through yellow toward red as durability decreases.


## <strong> ⚡ Detailed Hovers</strong>

### <strong>🔧 Detailed Hover Information</strong>
- Adds additional information to Containers, Beehives, Plants, Fermenters, Cooking Stations/Ovens, Smelters and similar processing stations, and Eggs.
- Master modes: **ColoredText, WhiteText, Off**.
- Each supported hover type can also be disabled individually.
- Most progress-based hovers support remaining time, percentage, or both.

**Container Hover Information:**
- Can show used/max slots, free slots, percentage filled, or be disabled independently.
- **Container Contents Mode** options:
  - **IconsHorizontal** - actual item icons in a 5x2 layout.
  - **IconsVertical** - actual item icons in a 2x5 layout.
  - **Text** - aligned item quantities and names.
  - **Off** - disables contents display.
- Multiple stacks of the same item are combined.
- Displays up to 10 different item types with **+N Others** for additional types.
- **Container Contents Icon X/Y Offset** allows repositioning the icon grid relative to its default hover position.
- **Container Contents Icon Scale** adjusts the size of the icon grid, including item counts and the additional-items indicator. The default is 100%.
- Positioning and scaling apply to IconsHorizontal and IconsVertical modes only. Text mode is unaffected.
- If **MarsarahTweaks Progression Halt** seals a chest, its contents are hidden and replaced with **"This chest is sealed."**
- Custom container information and contents are only shown when the local player has access to the container.
- Containers protected by another player's Ward do not reveal their contents.
- Other players' **Personal Chests** retain their vanilla hover and do not reveal their contents.

- **Compatibility:**
  - If StoreAndCraft chest labels or tags do not display as expected, try setting Container Hover Mode to Off.
  - If icon-based Container Contents overlap additional hover text from another mod, use the X/Y offset and scale settings to adjust their placement. Alternatively, use Text or Off for Container Contents.


## <strong> ⚡ Notifications </strong>

### <strong>🔧 Enhanced Notifications</strong>
- Replaces vanilla top-left messages with a customizable notification stack.
- Displays item, skill and information messages with icons and styling matching the selected UI Style.
- Repeated item notifications are combined, showing positive or negative amounts.
- Repeated shelter, repair and auto-pickup ON/OFF notifications are updated in place instead of stacking as separate entries.
- Supports animations, adjustable position, scale, duration and maximum visible count.
- **Notification Mode:** Enhanced or Vanilla, with an optional synchronized server override.

---

## <strong> 🔗 Compatibility </strong>

### **MarsarahTweaks**
- Optional soft dependency. Marsarah UI works without Tweaks.
- Smart Biome accounts for **Gear Upgrade Unlock**.
- Biome-Sorted Crafting Tabs accounts for **Early Linen Cape** by categorizing the Linen Cape under Swamp when enabled.
- Detailed Hovers and Container Contents respect **Progression Halt** and will not reveal sealed chest contents.

### **Craft From Containers**
- Marsarah UI steps aside and lets Craft From Containers handle the Owned Resources display.

---

## <strong> 🔮 Future Plans </strong>

Future ideas include additional hover display modes, improved Online Players information, additional UI indicators, and other interface improvements.

Deep North-specific UI improvements will continue to be reviewed and added as I progress through the biome.

---

## <strong> 💬 Feedback </strong>

Suggestions and bug reports are welcome on the **Posts** or **Bugs** tabs of the Nexusmods page.  
Thanks for checking out Marsarah UI!

## <strong> 🧑‍🤝‍🧑 Credits </strong>
Blaxxun-bloop - for ServerSync

## <strong> 📜 Version History </strong>
Check the Changelog tab.
