Marsarah UI v1.8.0
================================================================
Marsarah UI is a standalone collection of UI and information improvements for Valheim.
The features originally started as the UI section of Marsarah Tweaks and have now been separated into their own mod so players can use the interface improvements without installing the gameplay tweaks.

The mod adds HUD information, improved nameplates and item indicators, detailed object hovers, better loading tips, weather information, and other interface improvements. Most features can be configured independently.

Marsarah UI also includes ServerSync support for selected gameplay/information-oriented UI features. Local UI preferences remain local by default, while server administrators can optionally override selected settings.


DEVELOPMENT NOTES
================================================================
DEEP NORTH / SPOILER NOTE:
Deep North support is being added progressively. Current support includes Smart Biome gear and biome progression coloring, Deep North enemy classifications and exclusions, Detailed Hovers support for the Frost Foundry and Frigid Kiln, Deep North recipe categorization in Biome-Sorted Crafting Tabs and animal spirit summon tracking.
I am still playing through the biome myself and want to experience the remaining content without spoilers. More Deep North-related UI improvements will be added as I continue my playthrough and discover where they are needed.

AI USAGE DISCLOSURE:
The original UI features were developed as part of my MarsarahMod / Marsarah Tweaks projects. AI tools are now used as part of my development workflow for tasks such as debugging, refactoring, compatibility updates, researching game API changes, and documentation.

Development remains human-directed: I decide what features are added, how they should behave, and I write code, review and test the changes included in releases. The mod's logo was also created using generative AI.


RELATED MARSARAH MODS
================================================================
MarsarahTweaks
  Gameplay, balance, grind-reduction and quality-of-life tweaks.
  Marsarah UI includes optional compatibility with some Tweaks features.

MarsarahBuildPieces
  Custom functional and decorative build pieces, including portals, lights and the Mystical Light Ward.

Neither mod is required to use Marsarah UI.


PERMISSIONS
================================================================
Reuploading this mod, whether in part or in full, is not permitted.
Anyone is free to take inspiration or implement similar features, but must do so with their own code and assets.


REQUIREMENTS
================================================================
This mod requires BepInEx for Valheim:
https://valheim.thunderstore.io/package/denikson/BepInExPack_Valheim/

ServerSync is bundled with MarsarahUI.dll and does not need to be installed separately.

For multiplayer servers using Marsarah UI Server Overrides, install Marsarah UI on the SERVER and all CLIENTS.


INSTALLATION
================================================================
1. Unpack the .zip file.
2. Copy MarsarahUI.dll into your Valheim/BepInEx/plugins folder.

Or use a mod manager.

If the server uses Marsarah UI Server Overrides, the mod must also be installed on the server and all connecting clients.


CONFIGURATION
================================================================
The config file is automatically created on first launch:
Valheim/BepInEx/config/Marsarah.MarsarahUI.cfg

Most Marsarah UI settings are local and remain under each player's control.
Settings can be changed through the config file or a compatible configuration manager, and most update during gameplay without requiring a restart.

Selected information-oriented features also support synchronized Server Overrides.
Overrides use UserChoice by default, allowing players to keep their local preferences unless a server administrator explicitly overrides them.

NOTE FOR EXISTING CONFIGURATIONS
----------------------------------------------------------------
UI Style, UI Animations and UI Display Mode now use shared settings under General & HUD.
Previously saved Information Rail style, display mode and animation preferences may need to be selected again.


KEYS
----------------------------------------------------------------
Insert
  Temporarily hides/shows many custom HUD widgets.

Home
  Toggles the Online Players name list.
  The total Online count remains visible while the list is hidden.


MOD CONFIGS
================================================================

===================== [01 - General & HUD] =====================

-------------------------- [UI Style] ---------------------------
► Description:
  Selects the shared visual style used by supported UI elements.
  Applies to the Information Rail, Summon Counter, Sailing HUD and Enhanced Notifications.
  Styles affect: Background, Borders, Icons, Text and value colors, Separators.
  Can choose between 3 separate visual styles.


----------------------- [UI Display Mode] -----------------------
► Description:
  Selects whether supported UI elements use icons or text labels.
  Applies to the Information Rail, Summon Counter and Sailing HUD.


----------------------- [UI Animations] -------------------------
► Description:
  Enables or disables animations for supported UI elements, including the Information Rail, Summon Counter and Enhanced Notifications.


---------------------- [Better Loading Tips] -------------------
► Description:
  Replaces the vanilla loading-tip selection with a curated pool of 51 gameplay tips.
  Tips focus on controls, progression, combat, building, food, exploration and less-obvious mechanics.
  Several very basic vanilla tips are intentionally omitted.
  Only works with English localization.  


------------------- [Portal Transition Images] ------------------
► Description:
  Replaces the vanilla teleport screen with custom biome-themed images.
  Includes images for all nine biomes and 38 alternate biome variations.
  The images are in-game screenshots modified with AI.
  When multiple alternate biomes are active, the image is selected based on priority.

► Modes:
  Images        - displays custom destination biome images.
  ImagesAndText - also displays the destination biome and active alternate biome names.
  Off           - uses the vanilla teleport screen.


------------------------ [Show Current Day] --------------------
► Description:
  Displays the current world day above the minimap.
  Also works in No Map worlds.


----------------------- [Show Current Time] --------------------
► Modes:
  DigitalClock       - 24-hour HH:MM display.
  DigitalClock12Hour - 12-hour display with AM/PM.
  DayPhases          - Night, Dawn, Morning, Day, Afternoon, Evening, Dusk.
  Off                - disables the time display.

► Day Phase Coloring:
  Day-phase text can be color coded or displayed in white.

  The display also works in No Map worlds.


-------------- [Show Weather Forecast Indicator] ---------------
► Description:
  Shows the next scheduled weather using an icon and countdown near the minimap.
  Weather icons are embedded in MarsarahUI.dll.
  The feature searches upcoming environment periods for the next different weather.
  If no different weather is found in the forecast window, the current weather icon is shown with --:--.
  Alternative-biome forecasting is supported for Dark Meadows.

► Compatibility:
  Includes mappings for several environment names used by Seasons and similar weather changes where supported.


---------------------- [Smart Biome Indicator] -----------------
► Description:
  Replaces the normal minimap biome text with a color-coded indicator based on currently equipped armor and armor quality.

► Colors:
  Purple - severely undergeared
  Red    - difficult
  Orange - below expected progression
  Yellow - around expected progression
  Green  - well prepared / above expected progression
  White  - biome has no configured gear range

► Progression Ranges:
  Meadows
  Black Forest
  Swamp
  Mountain
  Plains
  Mistlands
  Ashlands
  Deep North

► Crown of Valheim:
  While wearing the Crown of Valheim, all biomes with configured gear ranges display in green regardless of equipped armor and armor quality.

► MarsarahTweaks Compatibility:
  If Tweaks is installed and Gear Upgrade Unlock is enabled, Smart Biome uses expanded expected armor ranges where Tweaks permits earlier level-4 upgrades.


-------------------- [Alternate Biome Names] --------------------
► Description:
  Displays active alternate biome names on the minimap.
  Also works when Smart Biome Indicator is enabled.
  Multiple alternate biomes are prioritized, with +N indicating additional names when space is limited.

► Modes:
  OneRow  - displays alternate biome names in a single row.
  TwoRows - allows up to two rows.
  Off     - uses the normal biome name.

► Server Override:
  Supports UserChoice, OneRow, TwoRows and Off.


------------------------ [Show Boat Speed] ---------------------
► Description:
  Displays current ship speed while controlling a boat.
  Reverse movement uses an R prefix.
  Speed colors follow the selected UI Style.
  Uses custom speedometer icons or text labels depending on UI Display Mode.

► Compatibility:
  Adjusts automatically for Status Effects Under Minimap and No Map worlds.
  Can be enabled independently of Boat Health.


------------------------ [Show Boat Health] --------------------
► Description:
  Displays the controlled boat's remaining health as a compact bar.
  The bar uses the selected UI Style's texture and colors.
  Uses custom boat icons or text labels depending on UI Display Mode.

  Can be enabled independently of Boat Speed.
  Both indicators share the same sailing HUD and adjust their positioning automatically.


----------------------- [Show Online Players] ------------------
► Description:
  Shows total online players and player names at the bottom-right.
  Hidden when only one player is online.
  Displays up to 20 player names.
  Home Key hides/shows player names while retaining the total Online count.
  Player names temporarily hide while the chat dialog is open.


--------------- [Show Boss Power Expiration Message] ----------
► Description:
  Displays a center-screen message when an active Forsaken Power expires.


------------------ [Show Heat Meter in Ashlands] --------------
► Description:
  Displays a heat meter at the top-center while relevant Ashlands water/lava heat mechanics are active.


----------------------- [Show Raid Timer] ----------------------
► Description:
  Displays the remaining duration of an active raid beneath the vanilla raid title.
  The countdown is displayed in MM:SS format.
  Automatically hides when no raid is active or the vanilla raid banner is not visible.


------------------- [Status Effects Under Minimap] -------------
► Description:
  Moves active status effects into a compact vertical layout below the minimap.
  The sailing wind indicator and sailing controls are repositioned and resized while the feature is active.
  The Boat Speed and Boat Health indicators automatically move to match the adjusted sailing HUD.
  The vanilla status-effect and sailing layouts are restored automatically in No Map worlds.


---------------------- [Global Chat By Default] -----------------
► Description:
  Makes normal chat messages global by default.
  Preserves the player's original capitalization instead of forcing Shout text to uppercase.
  Explicit commands such as /w and /say remain available and are not redirected.


--------------- [Logon Screen Character Statistics] ------------
► Description:
  Adds a Character Statistics panel to the character selection screen.

  Displays the following statistics: 
  - Playtime: Total character playtime, calculated from TimeInBase + TimeOutOfBase.
  - Foes Dispatched: Enemy kills.
  - Bosses Demoted: Boss kills.
  - Valhalla Rejections: Deaths.
  - Longest Survival: Highest consecutive days survived.
  - Arrows Liberated: Arrows fired.
  - Walks of Shame: Own tombstones opened.
  - Items Crafted: Items crafted.
  - Items Upgraded: Items upgraded.
  - Pieces Built: Build pieces placed.
  - Rocks and Ores Brutally Smashed: Rocks/ore deposits mined.
  - Trees Brutally Murdered: Trees felled.
  - Creatures Tamed: Creatures tamed.
  - Fish Acquired Legally: Fish caught.
  - Time at Home: Time spent inside the player's base.
  - Distance Traveled: Total distance traveled, displayed in kilometers.
  - Distance Sailed: Total distance sailed, displayed in kilometers.
  - Portals Used: Number of portal uses.
  - Jumps: Number of jumps.

  The panel also displays a conditional notable fact based on the selected character's history. These are not the vanilla achievements.
  List of facts:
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
  - Activity & Events facts:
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


==================== [02 - Information Rail] ===================

--------------- [Information Rail X/Y Position] ----------------
► Description:
  Sets the exact X and Y position of the Information Rail.
  Values are absolute UI positions rather than offsets from the default position.

► Default:
  X: -88
  Y: -230


------------------ [Information Rail Scale] --------------------
► Description:
  Scales the entire Information Rail, including its icons, text, background, borders and separators.

► Default:
  100


-------------- [Inventory Weight and Free Slots] ---------------
► Description:
  Shows current weight / maximum carry weight in a filling bar near the bottom-left HUD.
  Shows the number of free inventory slots.

► Modes:
  WeightAndFreeSlots
  WeightOnly
  FreeSlotsOnly
  Off


------------------------- [Enemy Detector] ---------------------
► Description:
  Counts characters within 30 meters and displays a nearby-enemy counter.

► Modes:
  Consolidated
  Split
  SplitDeepNorth
  Off

  Consolidated combines hostile enemies into a single counter.
  Split separates normal, tough and boss enemies into individual counters.
  SplitDeepNorth additionally separates lesser Deep North enemies into their own counter.
  Bosses and minibosses count as normal enemies while using Consolidated mode.
  Enemies in the lesser category are: Frozen Greydwarf, Frozen Greydwarf Shaman and Deep North Skeleton.
  Enemies in the tough category are: Troll, Bjorn, Abomination, Writhan, Stone Golem, Fuling Berserker, Vile Bear, Seeker Soldier, Gjall, Fallen Valkyrie, Morgen, Serpent, Bonemaw, Barka and Gammeltroll.
  Other players, Deer, Hare, Seals, Baby Seals, village Shadows, Kvastur, summoned roots, T.W.I.G. and tamed creatures are excluded from the hostile count.
  Neutral Dvergr use a separate counter until aggravated.


-------------------- [Enemy Detector Position] -----------------
► Description:
  Selects where Enemy Detector information is displayed.

► Modes:
  TopCenter - displays enemy information in a separate top-center rail.
  InformationRail - displays enemy information inside the bottom-left Information Rail.


------------------- [Enemy Rail X/Y Position] ------------------
► Description:
  Sets the exact X and Y position of the separate top-center Enemy Rail.
  Only applies when Enemy Detector Position is set to TopCenter.

► Default:
  X: 0
  Y: -44


---------------------- [Enemy Rail Scale] ----------------------
► Description:
  Scales the separate top-center Enemy Rail.
  Only applies when Enemy Detector Position is set to TopCenter.

► Default:
  100


---------------------- [Show Summon Counter] --------------------
► Description:
  Shows the number of active skeletons summoned by the Dead Raiser and animal spirits summoned by the Spirit Caller.
  Skeletons and animal spirits are counted separately and displayed vertically when both types of summons are active.
  Summoned Trolls are not counted.
  Counters only appear while their respective summons are active.
  Counter colors change with active summon count.
  Uses the shared Information Rail style and Icons/Text display mode.


------------------ [Summon Counter X/Y Position] ---------------
► Description:
  Sets the exact X and Y position of the Summon Counter.

► Default:
  X: 38
  Y: -85


--------------------- [Summon Counter Scale] -------------------
► Description:
  Scales the entire Summon Counter, including its icon/text, background and border.

► Default:
  100


--------------------- [Show Skill Progress] --------------------
► Description:
  Displays a temporary full-width progress bar along the bottom of the screen when a skill advances to a new whole percentage toward its next level.
  Skill information also appears temporarily in the Enhanced Notification area or Information Rail.
  Run skill progress is intentionally excluded.

  
------------------ [Skill Progress Bar Color] ------------------
► Description:
  Selects the color of the skill progress bar.

► Colors:
  Gold
  White
  Green
  Blue
  Cyan
  Red
  Purple


-------------- [Skill Progress Percentage Location] ------------
► Description:
  Selects where skill progress information is displayed.

► Modes:
  NotificationArea - displays skill progress in Enhanced Notifications.
  InformationRail  - displays skill progress in the Information Rail.

  When Notification Mode is set to Vanilla, skill progress is always displayed in the Information Rail.


================== [03 - Items & Interaction] ==================

---------------- [Biome-Sorted Crafting Tabs] ------------------
► Description:
  Organizes crafting recipes into contextual tabs to make large recipe lists easier to navigate.

  Standard crafting stations organize recipes by biome.
  The Mead Kettle uses Recovery, Resist and Utility categories.
  The Food Preparation Table uses biome categories together with a separate Feasts category.
  Normal hand crafting does not show custom tabs.
  With nocost enabled, hand crafting shows all available categories while active crafting stations keep their normal station-specific tabs.
  Only categories containing available recipes are displayed.
  Unclassified or modded recipes are placed under Other so they remain accessible.
  The All tab always displays the complete recipe list.
  Craftable recipes are prioritized at the top while preserving the configured recipe order within craftable and unavailable groups.

► Modes:
  Scrolling    - displays one row of tabs with horizontal scrolling when needed.
  MultipleRows - displays all available tabs across multiple rows.
  Off          - disables Biome-Sorted Crafting Tabs and leaves the vanilla crafting interface untouched.

► MarsarahTweaks Compatibility:
  If MarsarahTweaks is installed and Early Linen Cape is enabled, the Linen Cape is categorized under Swamp to match the modified progression.

► Server Override:
  Servers can override this setting with UserChoice, Scrolling, MultipleRows or Off.


------------- [Show Owned Resources In Build Menu] ------------
► Description:
  Displays resource requirements as Required / Owned.
  Applies to build and crafting requirement displays.

► Compatibility:
  If Craft From Containers is installed, Marsarah UI leaves this display untouched.


---------------- [Expanded Grausten Chest View] ----------------
► Description:
  Expands the Grausten Chest inventory window to display all 40 item slots without scrolling.
  Preserves the original item slot size and arrangement.

► Details:
  Only affects the Grausten Chest with its vanilla inventory capacity.
  Other containers retain their original inventory appearance.
  Disabling the feature restores the vanilla container layout.


------------------- [Compact Wardrobe View] --------------------
► Description:
  Expands the Wardrobe inventory window and reduces item slot sizes to display all 50 slots without scrolling.

► Details:
  Item slots are displayed at 75% of their original size.
  Preserves the original 5-column, 10-row inventory arrangement.
  Only affects the Wardrobe with its vanilla inventory capacity.
  Other containers retain their original inventory appearance.
  Disabling the feature restores the vanilla container layout.


-------------------- [Enemy Nameplate Mode] -------------------
► Description:
  Reworks character nameplates with larger health bars, clearer colors and optional health information.
  Nameplate display distance can be configured independently.
  Bosses, enemies, neutral/tamed characters, normal players and PVP-enabled players use distinct colors.
  Alerted/aggravated state changes creature-name colors.

► Modes:
  BarsOnly
  BarsWithHealth
  BarsWithPercent
  BarsWithBoth
  Off


---------------- [Enemy Nameplate Distance (%)] ----------------
► Description:
  Adjusts the maximum display distance of regular nameplates relative to vanilla.

► Details:
  Requires Enemy Nameplate Mode to be enabled.
  Does not affect the separate boss nameplate display distance.

► Range:
  50%–200%
  50%  - half the vanilla distance.
  100% - vanilla distance.
  200% - twice the vanilla distance.

► Default: 200%


------------------ [Show Taming Progress] ---------------------
► Description:
  Displays taming percentage beneath a creature's health bar while acclimatizing.
  Independent of Enemy Nameplate Mode.


----------------- [Item Quality Indicator Mode] ---------------
► Description:
  Replaces the vanilla item-quality number with repeated symbols.

► Modes: Horizontal, Vertical, Off



----------------- [Symbol For Item Quality] -------------------
► Symbols:
  Star ★
  Circle ●
  Diamond ◆
  Empty Diamond ◇

► Dependency: Item Quality Indicator Mode


------------------ [Color For Item Quality] -------------------
► Colors:
  White, Yellow, Green, Red, Blue, Cyan

► Dependency: Item Quality Indicator Mode


----------------- [Better Item Durability Bar] ----------------
► Description:
  Replaces the flat durability appearance with a textured bar.
  Color transitions from green through yellow toward red as durability decreases.


==================== [04 - Detailed Hovers] ====================

----------------- [Detailed Hover Information] -----------------
► Description:
  Master setting for additional information shown while hovering supported objects.
  Individual supported hover types can also be disabled separately.

► Modes:
  ColoredText - progress/context colors are used.
  WhiteText   - additional information is shown without progress coloring.
  Off         - vanilla hover behavior.

► Supported Object Types:
  Containers
  Beehives
  Plants
  Fermenters
  Cooking Stations and Ovens
  Smelters and similar processing stations
  Eggs


------------------- [Container Contents Mode] ------------------
► Description:
  Displays the actual contents of a chest/container when hovering over it.
  Multiple stacks of the same item are combined.
  Up to 10 different item types are shown; additional types are summarized as +X Others.

► Modes:
  IconsHorizontal - displays item icons in a 5x2 grid.
  IconsVertical   - displays item icons in a 2x5 grid.
  Text            - displays aligned item quantities and names.
  Off             - disables container contents display.

► Container Access / Privacy:
  Custom container hover information is only displayed when the local player has access to the container.
  Containers protected by another player's Ward do not reveal their contents.
  Personal Chests owned by other players retain their vanilla hover and do not reveal their contents.
  The owner of a Personal Chest continues to receive the configured Detailed Hover and Container Contents information.

► MarsarahTweaks Compatibility:
  If Progression Halt seals a chest, its real contents are replaced with: "This chest is sealed."

► StoreAndCraft Compatibility:
  StoreAndCraft can add additional lines to container hover text.
  Icon-based Container Contents may overlap this additional text.
  Use the X/Y offset and icon scale options to adjust the icon grid, or select Text or Off if needed.

► Dependency: Detailed Hover Information


------------- [Container Contents Icon X/Y Offset] -------------
► Description:
  Adjusts the X and Y position of the Container Contents icon grid relative to its default hover position.
  Positive X moves the icons right; negative X moves them left.
  Positive Y moves the icons up; negative Y moves them down.
  Applies to IconsHorizontal and IconsVertical modes only.
  Does not affect Text mode.


---------------- [Container Contents Icon Scale] ---------------
► Description:
  Scales the entire Container Contents icon grid, including item icons, item counts, spacing, and the additional-items indicator.
  The value is expressed as a percentage.
  100 is the original size.
  75 makes the icons smaller, while 150 makes them larger.
  Applies to IconsHorizontal and IconsVertical modes only.
  Does not affect Text mode.


--------------------- [Container Hover Mode] -------------------
► Modes:
  CurrentPerMax       - used slots / total slots.
  AmountOfFreeSlots   - remaining free slots.
  Percent             - percentage of slots used.
  Off                 - disables additional container hover information.

► StoreAndCraft Compatibility:
  StoreAndCraft chest names and tags are preserved.
  Set Container Hover Mode to Off if you prefer StoreAndCraft's chest presentation without additional Marsarah UI container information.

► Dependency: Detailed Hover Information


---------------------- [Beehive Hover Mode] --------------------
► Modes: RemainingTime, Percent, PercentAndTime, Off
► Description: Shows honey production progress and current honey amount where applicable.
► Dependency: Detailed Hover Information


----------------------- [Plant Hover Mode] ---------------------
► Modes: RemainingTime, Percent, PercentAndTime, Off
► Description: Shows plant growth progress until ready.
► Dependency: Detailed Hover Information


--------------------- [Fermenter Hover Mode] -------------------
► Modes: RemainingTime, Percent, PercentAndTime, Off
► Description: Shows fermentation progress and current contents while fermenting.
► Dependency: Detailed Hover Information


------------------ [Cooking Station Hover Mode] ----------------
► Modes: RemainingTime, Percent, PercentAndTime, Off
► Description:
  Shows progress for individual occupied cooking slots.
  Ready/overcooking states are handled separately.
  Fuel-based cooking stations can show remaining fuel time where supported.

► Dependency: Detailed Hover Information


--------------------- [Smelter Hover Mode] ---------------------
► Modes: RemainingTime, Off
► Description:
  Shows remaining processing time together with relevant queue/fuel information where supported.

► Dependency: Detailed Hover Information


----------------------- [Egg Hover Mode] -----------------------
► Modes: RemainingTime, Percent, PercentAndTime, Off
► Description: Shows hatching progress for supported eggs.
► Dependency: Detailed Hover Information


======================= [05 - Notifications] ===================

---------------------- [Notification Mode] ---------------------
► Description:
  Controls how top-left notifications are displayed.

► Modes:
  Enhanced - replaces vanilla top-left messages with a styled notification stack.
  Vanilla  - retains the vanilla notification system.

  Enhanced Notifications display item, skill and information messages.
  Repeated item notifications are merged and show positive or negative amounts.
  Repeated shelter, repair and auto-pickup ON/OFF notifications are updated in place instead of stacking as separate entries.
  Notifications follow the selected UI Style and UI Animations settings.

► Server Override:
  Servers can select UserChoice, Enhanced or Vanilla.


------------------ [Notification X/Y Position] -----------------
► Description:
  Sets the exact X and Y position of the Enhanced Notifications stack.

► Default:
  X: 47
  Y: -120


----------------------- [Notification Scale] -------------------
► Description:
  Scales the Enhanced Notifications stack.

► Range:
  50–150%

► Default:
  100


---------------------- [Notification Duration] -----------------
► Description:
  Sets how many seconds Enhanced Notifications remain visible.

► Default:
  6 seconds


---------------- [Maximum Visible Notifications] ---------------
► Description:
  Sets the maximum number of Enhanced Notifications displayed at once.

► Default:
  5


COMPATIBILITY
================================================================
MarsarahTweaks
----------------------------------------------------------------
Optional soft dependency. Marsarah UI works without MarsarahTweaks.

Smart Biome:
  Accounts for MarsarahTweaks Gear Upgrade Unlock when enabled.

Detailed Hovers / Container Contents:
  Checks MarsarahTweaks Progression Halt. Progression-sealed chests do not reveal their real contents.

Biome-Sorted Crafting Tabs:
  Accounts for MarsarahTweaks Early Linen Cape by categorizing the Linen Cape under Swamp when enabled.

Craft From Containers
----------------------------------------------------------------
If detected, Marsarah UI does not alter the Owned Resources requirement display and lets Craft From Containers handle it instead.


FUTURE PLANS
================================================================
Possible future additions include:
- Additional hover display modes, including a Bars mode for processing stations.
- Additional Online Players information.

Deep North-specific UI improvements will continue to be reviewed and added as I progress through the biome.

These are development ideas and are not guaranteed to be implemented exactly as described.


FEEDBACK
================================================================
Suggestions and bug reports are welcome on the Posts or Bugs tabs of the Nexusmods page.
Thanks for checking out Marsarah UI!


CREDITS
================================================================
Blaxxun-bloop - ServerSync


VERSION HISTORY
================================================================

v1.8.0
- Updates:
  - Extensive performance optimization across the mod, reducing unnecessary calculations, UI updates and memory allocations.
  - Optimized Enemy Nameplates, Taming Progress, Item Quality Indicator, Better Item Durability Bar, Detailed Hovers and Container Contents.
  - Optimized Summon Counter, Enhanced Notifications, Smart Biome, Alternate Biome Names, Current Time and Day, Inventory Weight and Slots, Ashlands Heat Meter, Boat Speed and Online Players.
  - Added Enemy Nameplate Distance (%), allowing the regular nameplate display distance to be adjusted between 50% and 200% of the vanilla distance.
  - Changed the default Alternate Biome Names mode from OneRow to TwoRows.

v1.7.2
- Updates:
  - Smart Biome now accounts for the Crown of Valheim, displaying biomes in green while the Crown is worn.

v1.7.1
- Fixes:
  - Fixed Alternate Biome Names hiding the main biome name when there is insufficient space.
  - Main biome name is now always prioritized, with alternate names shortened or summarized when necessary.

- Updates:
  - Added Expanded Grausten Chest View, displaying all 40 inventory slots without scrolling.
  - Added Compact Wardrobe View, displaying all 50 inventory slots without scrolling by reducing slot sizes to 75%.
  - Both container views can be enabled or disabled independently.

v1.7.0
- Updates:
  - Enhanced Notifications now updates repeated auto-pickup ON/OFF notifications in place instead of stacking them as separate entries.
  - Show Summon Counter now supports animal spirits summoned by the Spirit Caller, displaying separate counters for skeletons and animal spirits.
  - Added unique animal summon icons for all three UI styles.
  - Added SplitDeepNorth mode to the Enemy Detector, separating lesser Deep North enemies from normal, tough and boss enemies.
  - Added unique lesser enemy icons for all three UI styles.
  - Biome-Sorted Crafting Tabs now remembers the last tab chosen when switching between crafting stations, opening chests or switching between Craft and Upgrade.
  - Crafting tabs temporarily fall back to All when the remembered category is unavailable and restore it when available again.

v1.6.0
- Updates:
  - Added new Portal Transition Images for Thistle Black Forest, Thistle Swamp and Greyling Meadows.
  - Added Portal Transition Image support for Statue Swamp, using the existing Bog Swamp image.
  - Updated alternate biome priorities to accommodate the four new variants.
  - Verified compatibility with Valheim v1.0.30.

v1.5.3
- Updates:
  - Smart Biome now supports Deep North gear and biome progression coloring.
  - Enemy Detector now correctly counts raid minibosses as minibosses in Split mode.
  - Enhanced Notifications now updates repeated shelter and repair notifications in place instead of stacking them as separate entries.
  - Notification bars dynamically adjust their width when their contents are updated.

v1.5.2
- Updates:
  - Enemy Detector now classifies Barka and Gammeltroll as tough enemies.
  - Enemy Detector now excludes harmless Deep North village Shadows from nearby enemy counts.
  - Detailed Hovers now displays remaining crafting time for the Frost Foundry while a cast is processing.
  - Detailed Hovers now displays total remaining processing time for the Frigid Kiln based on its available Ice.

v1.5.1
- Updates:
  - Enemy Detector now excludes Seals and Baby Seals from nearby enemy counts.


v1.5.0
- Fixes:
  - Fixed the bottom Skill Progress bar remaining visible when hiding the HUD with Ctrl+F3 or Insert.
  - Prevented Enhanced Notifications from attempting to draw on dedicated servers.

- Updates:
  - Adjusted the order of Plains and Ocean in Biome-Sorted Crafting Tabs.

- New Features:
  - Added Portal Transition Images
    - Replaces the vanilla teleport screen with biome-themed images for all nine biomes and 34 alternate variations.
    - The images are in-game screenshots modified with AI.
    - Added an option to display the destination biome and active alternate biome names during teleportation.
  - Added Alternate Biome Names
    - Shows the alternate biome names on the minimap, including Smart Biome compatibility, OneRow/TwoRows display modes, overflow handling and a server override.

v1.4.0
- Updates:
  - Redesigned the sailing HUD with custom Boat Speed and Boat Health icons for all three UI styles.
  - Added a compact Boat Health bar and Icons/Text display support for both sailing indicators.
  - Reorganized UI configuration sections and added shared UI Style, Animations and Display Mode settings, previously sitting under the Information Rail section.
  - Separated Skill Progress into enable, bar color and percentage location settings (can be placed in the new notification area or remain in the information rail).
  - Updated UI scaling options to use 50–150% sliders if a configuration manager is used.

- New Features:
  - Added Enhanced Notifications, replacing vanilla top-left messages with a customizable notification stack.
  - Added merging for repeated item notifications with positive and negative amounts.
  - Added style-based notification appearance, animations, positioning, scaling, duration and maximum visible count.
  - Added a synchronized Notification Mode override with UserChoice, Enhanced and Vanilla.

v1.3.4
- Fixes:
  - Fixed Fire Arrows being categorized under Black Forest instead of Meadows in Biome-Sorted Crafting Tabs.

- Updates:
  - Added configurable X/Y positioning for Container Contents icons in both horizontal and vertical display modes.
  - Added configurable icon scaling, including item counts and the additional-items indicator.

- New Features:
  - Added Show Raid Timer, displaying the remaining time of an active raid beneath the vanilla raid title.

v1.3.3
- Updates:
  - Updated Biome-Sorted Crafting Tabs so normal hand crafting shows no custom tabs, nocost hand crafting shows all available categories, and workstation-specific tabs remain unchanged.

v1.3.2
- Fixes / Compatibility:
  - Reworked Biome-Sorted Crafting Tabs to avoid cloning or reparenting vanilla crafting UI elements.
  - Disabling the feature now restores the vanilla crafting layout and removes its custom UI.
  - Switching from Upgrade back to Craft now focuses the selected recipe.

v1.3.1
- Fixes:
  - Fixed Biome-Sorted Crafting Tabs overriding vanilla craftable-first recipe priority. Craftable recipes are now shown first while retaining the custom recipe sorting.

v1.3.0
- New Features:
  - Added Biome-Sorted Crafting Tabs.
  - Added Scrolling and MultipleRows tab layouts, with Off available to disable the feature.
  - Standard crafting stations organize recipes by biome.
  - Added specialized categories for the Mead Kettle and Food Preparation Table.
  - Added Deep North recipe categorization and an Other fallback for unclassified or modded recipes.
  - Added custom recipe sorting within the new crafting-tab system.

- Information Rail / HUD Layout:
  - Added configurable X/Y positioning and scaling for the Information Rail.
  - Added configurable X/Y positioning and scaling for the separate top-center Enemy Rail.
  - Added configurable X/Y positioning and scaling for the Summon Counter.
  - Enemy Detector now defaults to TopCenter for new configurations. Existing saved configurations retain their previous selection.

- Server Overrides / Compatibility:
  - Added a synchronized Biome-Sorted Crafting Tabs override with UserChoice, Scrolling, MultipleRows and Off.
  - Added MarsarahTweaks Early Linen Cape compatibility so crafting-tab progression matches the Tweaks setting.

v1.2.0
- Fixes / Optimizations:
  - Fixed periodic stutters caused by Enemy Nameplates around nearby creatures.
  - Optimized Enemy Nameplate text creation, caching and disabled-state processing.
  - Reduced unnecessary background processing across multiple UI features when disabled.
  - Cached frequently used reflection lookups and reduced repeated UI creation/cleanup work.

- Updates:
  - Added a 12-hour digital clock mode with AM/PM.
  - Added optional Day Phases coloring.
  - Removed the "Time" label from digital clock displays.
  - Added individual Off options for each Detailed Hover type.
  - Enemy Detector now ignores Kvastur.

v1.1.1
- Fixes/Updates:
  - Excluded the T.W.I.G. training dummy from the Enemy Detector.
  - Fixed Cooking Station detailed-hover timers for non-owner clients on dedicated servers.
  - Detailed Hovers no longer reveal container contents when the container is protected by another player's Ward.

- Compatibility:
  - Updated compatibility with Marsarah Tweaks mod to account for the new configuration naming and ordering.

v1.1.0
- Fixes / Updates:
  - Updated Weather Forecast for Valheim 1.0 BiomeSector / AltBiome weather behavior.
  - Fixed Better Item Durability Bar quickslot mapping when empty quickslots appear before an item, preserving broken-item flashing at zero durability.
  - Fixed restoration of the original durability-bar sprite when Better Item Durability Bar is disabled.

- New UI Features:
  - Added Status Effects Under Minimap.
  - Added Global Chat By Default with server override support.
  - Added Skill Progress Bar and Information Rail skill display.
  - Added Logon Screen Character Statistics with character statistics and conditional notable facts.

- Information Rail:
  - Reworked the bottom-left information area into a unified Information Rail.
  - Inventory Weight, Free Slots, Enemy Detector and Skill Progress now share the rail.
  - Added animated transitions for temporary information.
  - Added three selectable visual styles.
  - Added Icons and Text display modes.
  - Added optional top-center positioning for the Enemy Detector.
  - Summon Counter now follows Information Rail styling and display mode.

- Enemy Detector:
  - Added Consolidated and Split modes.
  - Split mode separates normal, tough and boss enemies.
  - Fixed the normal enemy counter remaining visible at zero enemies.

- Container Contents:
  - Added IconsHorizontal, IconsVertical, Text and Off modes.
  - Added actual item icons and combined stack totals.
  - Added 5x2 and 2x5 icon layouts.
  - Improved Text mode alignment.

- Configuration:
  - Reorganized settings into General & HUD, Information Rail, Items & Interaction, Detailed Hovers and Server Overrides categories.
  - Added explicit setting ordering for compatible Configuration Manager mods without adding a dependency.
  - Added server overrides for Information Rail Display Mode and Global Chat By Default.
  - Config section/key names changed in v1.1.0, so users upgrading from v1.0.0 may need to configure their preferences again.

v1.0.0
- Initial standalone release.

- Standalone UI Mod:
  - Moved the UI features previously included in Marsarah Tweaks into MarsarahUI.
  - Removed the old alternate UI layout system and retained the preferred layout.
  - Added ServerSync support for optional server-side overrides while keeping normal UI settings local.

- Server Overrides:
  - Added optional server overrides for Enemy Detector, Current Day, Current Time, Weather Forecast, Smart Biome, Ashlands Heat Meter, Enemy Nameplate Mode, Taming Progress, Detailed Hover Information and Container Contents.
  - Overrides default to UserChoice so local preferences remain in effect unless explicitly overridden.

- HUD / Information Features:
  - Better Loading Tips with 51 gameplay tips.
  - Inventory Weight and Free Slots.
  - Enemy Detector.
  - Boat Speed.
  - Current Day and Current Time.
  - Weather Forecast with embedded icons.
  - Smart Biome Indicator.
  - Summon Counter.
  - Online Players.
  - Owned Resources display.
  - Boss Power Expiration Message.
  - Ashlands Heat Meter.

- Interface Improvements:
  - Enemy Nameplate display modes.
  - Taming Progress.
  - Item Quality indicator layouts, symbols and colors.
  - Better Item Durability Bar.
  - Detailed Hover Information and optional Container Contents.

- Compatibility:
  - MarsarahTweaks Gear Upgrade Unlock and Progression Halt integration.
  - Craft From Containers compatibility.
  - Minimal Status Effects compatibility.

- Valheim 1.0 Updates:
  - Added Lox Fur to Smart Biome Plains weighting.
  - Expanded Better Loading Tips with additional useful gameplay tips.
