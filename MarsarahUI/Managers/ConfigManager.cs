using BepInEx;
using BepInEx.Configuration;
using MarsarahUI.Patches.UI;
using ServerSync;
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;

namespace MarsarahUI.Managers
{
	public static class ConfigManager
	{
		private static readonly LogManager log = new LogManager("Config Manager", LogManager.LogLevel.Warning);

		private static ConfigFile Config;
		private static readonly ConfigSync configSync = new ConfigSync(MarsarahUI.ModGUID)
		{
			DisplayName = MarsarahUI.ModName,
			CurrentVersion = MarsarahUI.ModVersion,
			MinimumRequiredVersion = MarsarahUI.ModVersion
		};
		private static FileSystemWatcher watcher;

		private static string ConfigFileName => MarsarahUI.ModGUID + ".cfg";
		private static string ConfigFileFullPath => Paths.ConfigPath + Path.DirectorySeparatorChar + ConfigFileName;

		public static class ConfigSections
		{
			public const string GeneralHUD = "01 - General & HUD (Local)";
			public const string InformationRail = "02 - Information Rail (Local)";
			public const string ItemsInteraction = "03 - Items & Interaction (Local)";
			public const string DetailedHovers = "04 - Detailed Hovers (Local)";
			public const string Notifications = "05 - Notifications (Local)";
			public const string ServerOverrides = "06 - Server Overrides (Synced)";
		}

		public struct ConfigMetadata
		{
			public string Name;
			public string Description;
			public string Section;
			public int Order;

			public ConfigMetadata(string name, string description, string section, int order)
			{
				Name = name;
				Description = description;
				Section = section;
				Order = order;
			}
		}

		private sealed class ConfigurationManagerAttributes
		{
			public int? Order;
		}

		// ===== General & HUD
		public enum UIStyle
		{
			Style1,
			Style2,
			Style3
		}

		public enum TimeMode
		{
			DigitalClock,
			DigitalClock12Hour,
			DayPhases,
			Off
		}

		public enum PortalTransitionMode
		{
			Images,
			ImagesAndText,
			Off
		}

		public enum AlternateBiomeDisplayMode
		{
			Off,
			OneRow,
			TwoRows
		}

		// ===== Information Rail
		public enum InfoRailDisplayMode
		{
			Icons,
			Text
		}

		public enum InventoryDisplayMode
		{
			WeightAndFreeSlots,
			WeightOnly,
			FreeSlotsOnly,
			Off
		}

		public enum EnemyDetectorMode
		{
			Consolidated,
			Split,
			SplitDeepNorth,
			Off
		}

		public enum EnemyDetectorPosition
		{
			TopCenter,
			InformationRail
		}

		public enum SkillProgressBarColor
		{
			Gold,
			White,
			Green,
			Blue,
			Cyan,
			Red,
			Purple
		}

		public enum SkillProgressPercentageLocation
		{
			NotificationArea,
			InformationRail
		}

		// ===== Items & Interaction
		public enum BiomeCraftingTabsMode
		{
			Scrolling,
			MultipleRows,
			Off
		}

		public enum EnemyNameplateMode
		{
			BarsOnly,
			BarsWithHealth,
			BarsWithPercent,
			BarsWithBoth,
			Off
		}

		public enum ItemQualityMode
		{
			Horizontal,
			Vertical,
			Off
		}

		public enum ItemQualitySymbol
		{
			Star,
			Circle,
			Diamond,
			EmptyDiamond
		}

		public enum ItemQualityColor
		{
			White,
			Yellow,
			Green,
			Red,
			Blue,
			Cyan
		}

		// ===== Detailed Hovers
		public enum HoverInfoMode
		{
			ColoredText,
			WhiteText,
			Off
		}

		public enum ContainerContentsMode
		{
			IconsHorizontal,
			IconsVertical,
			Text,
			Off
		}

		public enum ContainerHoverMode
		{
			CurrentPerMax,
			AmountOfFreeSlots,
			Percent,
			Off
		}

		public enum BeeHoverMode
		{
			RemainingTime,
			Percent,
			PercentAndTime,
			Off
		}

		public enum PlantHoverMode
		{
			RemainingTime,
			Percent,
			PercentAndTime,
			Off
		}

		public enum FermenterHoverMode
		{
			RemainingTime,
			Percent,
			PercentAndTime,
			Off
		}

		public enum CookingStationHoverMode
		{
			RemainingTime,
			Percent,
			PercentAndTime,
			Off
		}

		public enum SmelterHoverMode
		{
			RemainingTime,
			Off
		}

		public enum EggHoverMode
		{
			RemainingTime,
			Percent,
			PercentAndTime,
			Off
		}

		// ===== Notifications
		public enum NotificationMode
		{
			Enhanced,
			Vanilla
		}

		// ===== Server Overrides
		public enum BoolOverride
		{
			UserChoice,
			ForceOn,
			ForceOff
		}

		public enum TimeModeOverride
		{
			UserChoice,
			DigitalClock,
			DigitalClock12Hour,
			DayPhases,
			Off
		}

		public enum AlternateBiomeDisplayModeOverride
		{
			UserChoice,
			Off,
			OneRow,
			TwoRows
		}

		public enum EnemyNameplateModeOverride
		{
			UserChoice,
			BarsOnly,
			BarsWithHealth,
			BarsWithPercent,
			BarsWithBoth,
			Off
		}

		public enum InfoRailDisplayModeOverride
		{
			UserChoice,
			Icons,
			Text
		}

		public enum BiomeCraftingTabsModeOverride
		{
			UserChoice,
			Scrolling,
			MultipleRows,
			Off
		}

		public enum NotificationModeOverride
		{
			UserChoice,
			Enhanced,
			Vanilla
		}

		public static class Configs
		{
			// ===== General & HUD
			public static readonly ConfigMetadata UIStyle = new ConfigMetadata("UI Style", "Choose the shared visual style used by supported MarsarahUI elements, including the information rail, summon counter, enhanced notifications, and other HUD elements that use the shared style.", ConfigSections.GeneralHUD, 140);
			public static readonly ConfigMetadata UIInfoRailDisplayMode = new ConfigMetadata("UI Display Mode", "Choose whether supported UI elements, including the information rail, summon counter, and sailing HUD, display icons or text labels.", ConfigSections.GeneralHUD, 130);
			public static readonly ConfigMetadata UIAnimations = new ConfigMetadata("UI Animations", "Animate supported MarsarahUI elements such as the information rail, summon counter, and enhanced notifications. Disable this if you experience UI-related performance issues.", ConfigSections.GeneralHUD, 125);
			public static readonly ConfigMetadata UIBetterLoadingTips = new ConfigMetadata("Better Loading Tips", "Replaces the vanilla loading tips with a larger selection of more useful gameplay tips.", ConfigSections.GeneralHUD, 120);
			public static readonly ConfigMetadata UIPortalTransition = new ConfigMetadata("Portal Transition Images", "Choose between displaying custom portal images, custom portal images with destination biome text, or Valheim's vanilla teleport screen.", ConfigSections.GeneralHUD, 115);
			public static readonly ConfigMetadata UICurrentDay = new ConfigMetadata("Show Current Day", "Shows the current day above the minimap.", ConfigSections.GeneralHUD, 100);
			public static readonly ConfigMetadata UITimeMode = new ConfigMetadata("Show Current Time", "Shows the current time above the minimap. Choose between 24-hour digital clock, 12-hour digital clock, day phases, or off.", ConfigSections.GeneralHUD, 90);
			public static readonly ConfigMetadata UIColorDayPhases = new ConfigMetadata("Color Day Phases", "Colors the Day Phases time display based on the current phase of the day. Only applies when Show Current Time is set to DayPhases.", ConfigSections.GeneralHUD, 85);
			public static readonly ConfigMetadata UIWeatherForecast = new ConfigMetadata("Show Weather Forecast Indicator", "Shows the next scheduled weather as an icon at the bottom-right of the minimap and the remaining time to that weather.", ConfigSections.GeneralHUD, 80);
			public static readonly ConfigMetadata UISmartBiome = new ConfigMetadata("Smart Biome Indicator", "Shows smart biome text on the minimap (colored according to worn armor relative to current biome).", ConfigSections.GeneralHUD, 75);
			public static readonly ConfigMetadata UIAlternateBiomeNames = new ConfigMetadata("Alternate Biome Names", "Choose how alternate biome names are displayed on the minimap. OneRow shows a compact single-line label, TwoRows shows up to two lines, and Off uses the normal biome name. Lower-priority alternates are summarized with +N when space is limited.", ConfigSections.GeneralHUD, 70);
			public static readonly ConfigMetadata UIBoatSpeed = new ConfigMetadata("Show Boat Speed", "Shows the controlled boat's speed near the sailing controls.", ConfigSections.GeneralHUD, 69);
			public static readonly ConfigMetadata UIBoatHealth = new ConfigMetadata("Show Boat Health", "Shows the controlled boat's health as a bar near the sailing controls.", ConfigSections.GeneralHUD, 68);
			public static readonly ConfigMetadata UIOnlinePlayers = new ConfigMetadata("Show Online Players", "Displays the number of online players in the bottom-right corner. Player names can be toggled with the Home key. Not displayed if only one player is online.", ConfigSections.GeneralHUD, 60);
			public static readonly ConfigMetadata UIShowPowerExpiration = new ConfigMetadata("Show Boss Power Expiration Message", "Displays a message in the center of the screen when any Forsaken Power expires.", ConfigSections.GeneralHUD, 50);
			public static readonly ConfigMetadata UIAshlandsHeatLevel = new ConfigMetadata("Show Heat Meter in Ashlands", "Shows a heat meter at the top-center of the screen when in Ashlands water or lava.", ConfigSections.GeneralHUD, 40);
			public static readonly ConfigMetadata UIRaidTimer = new ConfigMetadata("Show Raid Timer", "Shows the remaining duration beneath the vanilla raid title while the raid banner is visible.", ConfigSections.GeneralHUD, 35);
			public static readonly ConfigMetadata UIStatusEffectsUnderMinimap = new ConfigMetadata("Status Effects Under Minimap", "Moves status effects below the minimap and displays them in a more compact layout.", ConfigSections.GeneralHUD, 30);
			public static readonly ConfigMetadata UIGlobalChatByDefault = new ConfigMetadata("Global Chat By Default", "Makes regular chat messages visible to all players regardless of distance.", ConfigSections.GeneralHUD, 20);
			public static readonly ConfigMetadata UICharacterStatistics = new ConfigMetadata("Logon Screen Character Statistics", "Displays statistics and notable facts for the selected character on the character selection screen.", ConfigSections.GeneralHUD, 10);

			// ===== Information Rail
			public static readonly ConfigMetadata UIInfoRailPosition = new ConfigMetadata("Information Rail X/Y Position", "Sets the exact X and Y position of the information rail.", ConfigSections.InformationRail, 54);
			public static readonly ConfigMetadata UIInfoRailScale = new ConfigMetadata("Information Rail Scale", "Sets the scale of the information rail as a percentage. 100 is the default size.", ConfigSections.InformationRail, 53);
			public static readonly ConfigMetadata UIInventoryWeightAndSlots = new ConfigMetadata("Inventory Weight and Free Slots", "Choose whether the bottom-left information rail displays inventory weight, free slots, both, or neither.", ConfigSections.InformationRail, 50);
			public static readonly ConfigMetadata UIEnemyDetector = new ConfigMetadata("Enemy Detector", "Choose whether nearby hostile enemies are shown in one consolidated counter, split into normal, tough, and boss counters, additionally separate lesser Deep North enemies, or disable enemy detection.", ConfigSections.InformationRail, 40);
			public static readonly ConfigMetadata UIEnemyDetectorPosition = new ConfigMetadata("Enemy Detector Position", "Choose whether the enemy detector is displayed in the bottom-left information rail or separately at the top-center of the screen.", ConfigSections.InformationRail, 30);
			public static readonly ConfigMetadata UIEnemyRailPosition = new ConfigMetadata("Enemy Rail X/Y Position", "Sets the exact X and Y position of the top-center enemy rail.", ConfigSections.InformationRail, 29);
			public static readonly ConfigMetadata UIEnemyRailScale = new ConfigMetadata("Enemy Rail Scale", "Sets the scale of the top-center enemy rail as a percentage. 100 is the default size.", ConfigSections.InformationRail, 28);
			public static readonly ConfigMetadata UISummonCounter = new ConfigMetadata("Show Summon Counter", "Shows the number of active skeleton and animal summons from the Dead Raiser and Spirit Caller.", ConfigSections.InformationRail, 20);
			public static readonly ConfigMetadata UISummonCounterPosition = new ConfigMetadata("Summon Counter X/Y Position", "Sets the exact X and Y position of the summon counter.", ConfigSections.InformationRail, 19);
			public static readonly ConfigMetadata UISummonCounterScale = new ConfigMetadata("Summon Counter Scale", "Sets the scale of the summon counter as a percentage. 100 is the default size.", ConfigSections.InformationRail, 18);
			public static readonly ConfigMetadata UIShowSkillProgress = new ConfigMetadata("Show Skill Progress", "Shows skill progress while advancing toward the next skill level.", ConfigSections.InformationRail, 12);
			public static readonly ConfigMetadata UISkillProgressBarColor = new ConfigMetadata("Skill Progress Bar Color", "Choose the color of the skill progress bar shown at the bottom while advancing toward the next skill level.", ConfigSections.InformationRail, 11);
			public static readonly ConfigMetadata UISkillProgressPercentageLocation = new ConfigMetadata("Skill Progress Percentage Location", "Choose whether the skill progress percentage is shown in the enhanced notification area or in the information rail. When Notification Mode is Vanilla, the percentage is always shown in the information rail.", ConfigSections.InformationRail, 10);

			// ===== Items & Interaction
			public static readonly ConfigMetadata UIBiomeSortedCraftingTabs = new ConfigMetadata("Biome-Sorted Crafting Tabs", "Organizes crafting recipes into contextual tabs (separated by biome and type). Choose Scrolling, MultipleRows, or Off.", ConfigSections.ItemsInteraction, 80);
			public static readonly ConfigMetadata UIShowOwnedResources = new ConfigMetadata("Show Owned Resources In Build Menu", "Displays the total amount of resources in the player's inventory in addition to the required resource amount for the selected piece or recipe in the build or crafting menu.", ConfigSections.ItemsInteraction, 70);
			public static readonly ConfigMetadata UIExpandedGraustenChest = new ConfigMetadata("Expanded Grausten Chest View", "Expands the Grausten Chest inventory window to display all item slots without scrolling. Does not affect other containers.", ConfigSections.ItemsInteraction, 65);
			public static readonly ConfigMetadata UICompactWardrobe = new ConfigMetadata("Compact Wardrobe View", "Expands the Wardrobe inventory window and reduces the size of its item slots to display all 50 slots without scrolling. Does not affect other containers.", ConfigSections.ItemsInteraction, 64);
			public static readonly ConfigMetadata UIEnemyNameplateMode = new ConfigMetadata("Enemy Nameplate Mode", "Changes the way enemy nameplates are displayed by changing bar style and colors and alerted/aggravated status. Has different ways of showing HP.", ConfigSections.ItemsInteraction, 60);
			public static readonly ConfigMetadata UIEnemyNameplateDistance = new ConfigMetadata("Enemy Nameplate Distance (%)", "Adjusts the maximum display distance of regular nameplates relative to vanilla. 100% preserves the vanilla distance, 50% halves it, and 200% doubles it. Requires Enemy Nameplate Mode to be enabled.", ConfigSections.ItemsInteraction, 55);
			public static readonly ConfigMetadata UITamingProgress = new ConfigMetadata("Show Taming Progress", "Displays current taming percentage of animals that are acclimatizing under the HP bar. This is independent of Enemy Nameplate Mode.", ConfigSections.ItemsInteraction, 50);
			public static readonly ConfigMetadata UIItemQualityIndicatorMode = new ConfigMetadata("Item Quality Indicator Mode", "Changes the way item quality is displayed by converting the vanilla number to symbols.", ConfigSections.ItemsInteraction, 40);
			public static readonly ConfigMetadata UIItemQualitySymbol = new ConfigMetadata("Symbol For Item Quality", "Choose the symbol used for the item quality indicator. Requires Item Quality Indicator Mode to be enabled.", ConfigSections.ItemsInteraction, 30);
			public static readonly ConfigMetadata UIItemQualityColor = new ConfigMetadata("Color For Item Quality", "Choose the color used for the item quality indicator. Requires Item Quality Indicator Mode to be enabled.", ConfigSections.ItemsInteraction, 20);
			public static readonly ConfigMetadata UIItemDurabilityColor = new ConfigMetadata("Better Item Durability Bar", "Colors the item durability bar according to current durability and modifies the sprite texture.", ConfigSections.ItemsInteraction, 10);

			// ===== Detailed Hovers
			public static readonly ConfigMetadata UIHoverInfoMode = new ConfigMetadata("Detailed Hover Information", "Controls the style of detailed hover information, or disables all detailed hovers.", ConfigSections.DetailedHovers, 90);
			public static readonly ConfigMetadata UIContainerContents = new ConfigMetadata("Container Contents Mode", "Choose how container contents are displayed when hovering: horizontal icons, vertical icons, text, or off.", ConfigSections.DetailedHovers, 80);
			public static readonly ConfigMetadata UIContainerContentsOffset = new ConfigMetadata("Container Contents Icon X/Y Offset", "Adjusts the X and Y position of container content icons relative to their default hover position.", ConfigSections.DetailedHovers, 79);
			public static readonly ConfigMetadata UIContainerContentsScale = new ConfigMetadata("Container Contents Icon Scale", "Sets the scale of the container contents icons and item counts as a percentage. 100 is the default size.", ConfigSections.DetailedHovers, 78);
			public static readonly ConfigMetadata UIContainerHoverMode = new ConfigMetadata("Container Hover Mode", "Choose the method of displaying Container hover info, or Off to disable it.", ConfigSections.DetailedHovers, 70);
			public static readonly ConfigMetadata UIBeeHoverMode = new ConfigMetadata("Beehive Hover Mode", "Choose the method of displaying Beehive hover info, or Off to disable it.", ConfigSections.DetailedHovers, 60);
			public static readonly ConfigMetadata UIPlantHoverMode = new ConfigMetadata("Plant Hover Mode", "Choose the method of displaying Plant hover info, or Off to disable it.", ConfigSections.DetailedHovers, 50);
			public static readonly ConfigMetadata UIFermenterHoverMode = new ConfigMetadata("Fermenter Hover Mode", "Choose the method of displaying Fermenter hover info, or Off to disable it.", ConfigSections.DetailedHovers, 40);
			public static readonly ConfigMetadata UICookingStationHoverMode = new ConfigMetadata("Cooking Station Hover Mode", "Choose the method of displaying Cooking Station hover info, or Off to disable it.", ConfigSections.DetailedHovers, 30);
			public static readonly ConfigMetadata UISmelterHoverMode = new ConfigMetadata("Smelter Hover Mode", "Choose the method of displaying Smelter hover info, or Off to disable it.", ConfigSections.DetailedHovers, 20);
			public static readonly ConfigMetadata UIEggHoverMode = new ConfigMetadata("Egg Hover Mode", "Choose the method of displaying Egg hatching hover info, or Off to disable it.", ConfigSections.DetailedHovers, 10);

			// ===== Notifications
			public static readonly ConfigMetadata UINotificationMode = new ConfigMetadata("Notification Mode", "Choose whether transient notifications use the enhanced MarsarahUI notification stack, or the vanilla Valheim notification system.", ConfigSections.Notifications, 50);
			public static readonly ConfigMetadata UINotificationPosition = new ConfigMetadata("Notification X/Y Position", "Sets the exact X and Y position of the enhanced notification stack.", ConfigSections.Notifications, 40);
			public static readonly ConfigMetadata UINotificationScale = new ConfigMetadata("Notification Scale", "Sets the scale of the enhanced notification stack as a percentage. 100 is the default size.", ConfigSections.Notifications, 30);
			public static readonly ConfigMetadata UINotificationDuration = new ConfigMetadata("Notification Duration", "Sets how many seconds enhanced notifications remain visible before disappearing.", ConfigSections.Notifications, 20);
			public static readonly ConfigMetadata UINotificationMaxVisible = new ConfigMetadata("Maximum Visible Notifications", "Sets the maximum number of enhanced notifications that can be visible at the same time.", ConfigSections.Notifications, 10);

			// ===== Server Overrides
			public static readonly ConfigMetadata LockServerOverrides = new ConfigMetadata("Lock Server Overrides", "If on, only server admins can change Server Override settings. Local UI settings are never affected.", ConfigSections.ServerOverrides, 130);
			public static readonly ConfigMetadata EnableServerOverrides = new ConfigMetadata("Enable Server Overrides", "If on, the server can override selected UI settings for connected players. Settings left as UserChoice continue to use each player's local UI preference.", ConfigSections.ServerOverrides, 120);
			public static readonly ConfigMetadata OverrideInfoRailDisplayMode = new ConfigMetadata("Information Rail Display Mode Override", "Overrides the player's local Information Rail Display Mode setting.", ConfigSections.ServerOverrides, 115);
			public static readonly ConfigMetadata OverrideEnemyDetector = new ConfigMetadata("Enemy Detector Override", "Overrides the player's local Enemy Detector setting.", ConfigSections.ServerOverrides, 110);
			public static readonly ConfigMetadata OverrideBiomeCraftingTabs = new ConfigMetadata("Biome-Sorted Crafting Tabs Override", "Overrides the player's local Biome-Sorted Crafting Tabs setting.", ConfigSections.ServerOverrides, 105);
			public static readonly ConfigMetadata OverrideCurrentDay = new ConfigMetadata("Current Day Override", "Overrides the player's local Current Day setting.", ConfigSections.ServerOverrides, 100);
			public static readonly ConfigMetadata OverrideCurrentTime = new ConfigMetadata("Current Time Override", "Overrides the player's local Current Time setting.", ConfigSections.ServerOverrides, 90);
			public static readonly ConfigMetadata OverrideWeatherForecast = new ConfigMetadata("Weather Forecast Override", "Overrides the player's local Weather Forecast setting.", ConfigSections.ServerOverrides, 80);
			public static readonly ConfigMetadata OverrideSmartBiome = new ConfigMetadata("Smart Biome Override", "Overrides the player's local Smart Biome setting.", ConfigSections.ServerOverrides, 70);
			public static readonly ConfigMetadata OverrideAlternateBiomeNames = new ConfigMetadata("Alternate Biome Names Mode Override", "Overrides the player's local Alternate Biome Names display mode.", ConfigSections.ServerOverrides, 65);
			public static readonly ConfigMetadata OverrideAshlandsHeat = new ConfigMetadata("Ashlands Heat Meter Override", "Overrides the player's local Ashlands Heat Meter setting.", ConfigSections.ServerOverrides, 60);
			public static readonly ConfigMetadata OverrideEnemyNameplates = new ConfigMetadata("Enemy Nameplate Mode Override", "Overrides the player's local Enemy Nameplate Mode setting.", ConfigSections.ServerOverrides, 50);
			public static readonly ConfigMetadata OverrideTamingProgress = new ConfigMetadata("Taming Progress Override", "Overrides the player's local Taming Progress setting.", ConfigSections.ServerOverrides, 40);
			public static readonly ConfigMetadata OverrideDetailedHovers = new ConfigMetadata("Detailed Hover Information Override", "Choose whether Detailed Hover Information uses the player's local setting, is forced on, or is forced off.", ConfigSections.ServerOverrides, 30);
			public static readonly ConfigMetadata OverrideContainerContents = new ConfigMetadata("Container Contents Override", "Overrides the player's local Container Contents setting.", ConfigSections.ServerOverrides, 20);
			public static readonly ConfigMetadata OverrideGlobalChatByDefault = new ConfigMetadata("Global Chat By Default Override", "Overrides the player's local Global Chat By Default setting.", ConfigSections.ServerOverrides, 10);
			public static readonly ConfigMetadata OverrideNotificationMode = new ConfigMetadata("Notification Mode Override", "Overrides the player's local Notification Mode setting.", ConfigSections.ServerOverrides, 5);
		}

		// ===== General & HUD
		public static ConfigEntry<UIStyle> UIStyleChoice;
		public static ConfigEntry<InfoRailDisplayMode> InfoRailDisplayModeChoice;
		public static ConfigEntry<bool> UIAnimationsEnabled;
		public static ConfigEntry<bool> BetterLoadingTipsEnabled;
		public static ConfigEntry<PortalTransitionMode> PortalTransitionChoice;
		public static ConfigEntry<bool> ShowCurrentDay;
		public static ConfigEntry<TimeMode> TimeChoice;
		public static ConfigEntry<bool> ColorDayPhases;
		public static ConfigEntry<bool> ShowWeatherForecast;
		public static ConfigEntry<bool> ShowSmartBiome;
		public static ConfigEntry<AlternateBiomeDisplayMode> AlternateBiomeDisplayModeChoice;
		public static ConfigEntry<bool> ShowOnlinePlayers;
		public static ConfigEntry<bool> ShowBoatSpeed;
		public static ConfigEntry<bool> ShowBoatHealth;
		public static ConfigEntry<bool> ShowBossExpirationMessage;
		public static ConfigEntry<bool> ShowHeatLevelInAshlands;
		public static ConfigEntry<bool> ShowRaidTimer;
		public static ConfigEntry<bool> StatusEffectsUnderMinimap;
		public static ConfigEntry<bool> GlobalChatByDefault;
		public static ConfigEntry<bool> ShowCharacterStatistics;

		// ===== Information Rail
		public static ConfigEntry<Vector2> InfoRailPosition;
		public static ConfigEntry<int> InfoRailScale;
		public static ConfigEntry<InventoryDisplayMode> InventoryDisplayChoice;
		public static ConfigEntry<EnemyDetectorMode> EnemyDetectorChoice;
		public static ConfigEntry<EnemyDetectorPosition> EnemyDetectorPositionChoice;
		public static ConfigEntry<Vector2> EnemyRailPosition;
		public static ConfigEntry<int> EnemyRailScale;
		public static ConfigEntry<bool> ShowSummonCounter;
		public static ConfigEntry<Vector2> SummonCounterPosition;
		public static ConfigEntry<int> SummonCounterScale;
		public static ConfigEntry<bool> ShowSkillProgress;
		public static ConfigEntry<SkillProgressBarColor> SkillProgressBarColorChoice;
		public static ConfigEntry<SkillProgressPercentageLocation> SkillProgressPercentageLocationChoice;

		// ===== Items & Interaction
		public static ConfigEntry<BiomeCraftingTabsMode> BiomeCraftingTabsChoice;
		public static ConfigEntry<bool> ShowOwnedResources;
		public static ConfigEntry<bool> ExpandedGraustenChest;
		public static ConfigEntry<bool> CompactWardrobe;
		public static ConfigEntry<EnemyNameplateMode> EnemyNameplateChoice;
		public static ConfigEntry<int> EnemyNameplateDistance;
		public static ConfigEntry<bool> ShowTamingProgress;
		public static ConfigEntry<ItemQualityMode> ItemQualityIndicatorChoice;
		public static ConfigEntry<ItemQualitySymbol> ItemQualitySymbolChoice;
		public static ConfigEntry<ItemQualityColor> ItemQualityColorChoice;
		public static ConfigEntry<bool> ColoredItemDurabilityBar;

		// ===== Detailed Hovers
		public static ConfigEntry<HoverInfoMode> DetailedHoverInfoChoice;
		public static ConfigEntry<ContainerContentsMode> ContainerContentsChoice;
		public static ConfigEntry<Vector2> ContainerContentsOffset;
		public static ConfigEntry<int> ContainerContentsScale;
		public static ConfigEntry<ContainerHoverMode> ContainerHoverModeChoice;
		public static ConfigEntry<BeeHoverMode> BeehiveHoverModeChoice;
		public static ConfigEntry<PlantHoverMode> PlantHoverModeChoice;
		public static ConfigEntry<FermenterHoverMode> FermenterHoverModeChoice;
		public static ConfigEntry<CookingStationHoverMode> CookingStationHoverModeChoice;
		public static ConfigEntry<SmelterHoverMode> SmelterHoverModeChoice;
		public static ConfigEntry<EggHoverMode> EggHoverModeChoice;

		// ===== Notifications
		public static ConfigEntry<NotificationMode> NotificationModeChoice;
		public static ConfigEntry<Vector2> NotificationPosition;
		public static ConfigEntry<int> NotificationScale;
		public static ConfigEntry<float> NotificationDuration;
		public static ConfigEntry<int> NotificationMaxVisible;

		// ===== Server Overrides
		public static ConfigEntry<bool> ServerOverridesLocked;
		public static ConfigEntry<bool> ServerOverridesEnabled;

		public static ConfigEntry<InfoRailDisplayModeOverride> InfoRailDisplayModeOverrideChoice;
		public static ConfigEntry<BoolOverride> EnemyDetectorOverride;
		public static ConfigEntry<BiomeCraftingTabsModeOverride> BiomeCraftingTabsOverrideChoice;
		public static ConfigEntry<BoolOverride> CurrentDayOverride;
		public static ConfigEntry<TimeModeOverride> CurrentTimeOverride;
		public static ConfigEntry<BoolOverride> WeatherForecastOverride;
		public static ConfigEntry<BoolOverride> SmartBiomeOverride;
		public static ConfigEntry<AlternateBiomeDisplayModeOverride> AlternateBiomeDisplayModeOverrideChoice;
		public static ConfigEntry<BoolOverride> AshlandsHeatOverride;
		public static ConfigEntry<EnemyNameplateModeOverride> EnemyNameplatesOverride;
		public static ConfigEntry<BoolOverride> TamingProgressOverride;
		public static ConfigEntry<BoolOverride> DetailedHoversOverride;
		public static ConfigEntry<BoolOverride> ContainerContentsOverride;
		public static ConfigEntry<BoolOverride> GlobalChatByDefaultOverride;
		public static ConfigEntry<NotificationModeOverride> NotificationModeOverrideChoice;


		// ===== Effective General & HUD
		public static InfoRailDisplayMode EffectiveInfoRailDisplayModeChoice => ResolveEnum(InfoRailDisplayModeChoice, InfoRailDisplayModeOverrideChoice, InfoRailDisplayModeOverride.UserChoice);
		public static bool EffectiveUIAnimations => UIAnimationsEnabled.Value;
		public static bool EffectiveBetterLoadingTipsEnabled => BetterLoadingTipsEnabled.Value;
		public static bool EffectivePortalTransitionEnabled => PortalTransitionChoice.Value != PortalTransitionMode.Off;
		public static bool EffectiveShowPortalDestinationText => PortalTransitionChoice.Value == PortalTransitionMode.ImagesAndText;
		public static bool EffectiveShowCurrentDay => ResolveBool(ShowCurrentDay, CurrentDayOverride);
		public static TimeMode EffectiveTimeChoice => ResolveEnum(TimeChoice, CurrentTimeOverride, TimeModeOverride.UserChoice);
		public static bool EffectiveColorDayPhases => ColorDayPhases.Value;
		public static bool EffectiveShowWeatherForecast => ResolveBool(ShowWeatherForecast, WeatherForecastOverride);
		public static bool EffectiveShowSmartBiome => ResolveBool(ShowSmartBiome, SmartBiomeOverride);
		public static AlternateBiomeDisplayMode EffectiveAlternateBiomeDisplayMode => ResolveEnum(AlternateBiomeDisplayModeChoice, AlternateBiomeDisplayModeOverrideChoice, AlternateBiomeDisplayModeOverride.UserChoice);
		public static bool EffectiveShowBoatSpeed => ShowBoatSpeed.Value;
		public static bool EffectiveShowBoatHealth => ShowBoatHealth.Value;
		public static bool EffectiveShowOnlinePlayers => ShowOnlinePlayers.Value;
		public static bool EffectiveShowBossExpirationMessage => ShowBossExpirationMessage.Value;
		public static bool EffectiveShowHeatLevelInAshlands => ResolveBool(ShowHeatLevelInAshlands, AshlandsHeatOverride);
		public static bool EffectiveShowRaidTimer => ShowRaidTimer.Value;
		public static bool EffectiveStatusEffectsUnderMinimap => StatusEffectsUnderMinimap.Value;
		public static bool EffectiveGlobalChatByDefault => ResolveBool(GlobalChatByDefault, GlobalChatByDefaultOverride);
		public static bool EffectiveShowCharacterStatistics => ShowCharacterStatistics.Value;

		// ===== Effective Information Rail

		public static InventoryDisplayMode EffectiveInventoryDisplayChoice => InventoryDisplayChoice.Value;
		public static bool EffectiveShowInventoryWeightAndSlots => EffectiveInventoryDisplayChoice != InventoryDisplayMode.Off;

		public static EnemyDetectorMode EffectiveEnemyDetectorChoice
		{
			get
			{
				if (!ServerOverridesEnabled.Value || EnemyDetectorOverride.Value == BoolOverride.UserChoice)
					return EnemyDetectorChoice.Value;

				switch (EnemyDetectorOverride.Value)
				{
					case BoolOverride.ForceOn:
						return EnemyDetectorChoice.Value == EnemyDetectorMode.Off
							? EnemyDetectorMode.Consolidated
							: EnemyDetectorChoice.Value;

					case BoolOverride.ForceOff:
						return EnemyDetectorMode.Off;

					default:
						return EnemyDetectorChoice.Value;
				}
			}
		}

		public static bool EffectiveShowEnemyDetector => EffectiveEnemyDetectorChoice != EnemyDetectorMode.Off;
		public static EnemyDetectorPosition EffectiveEnemyDetectorPositionChoice => EnemyDetectorPositionChoice.Value;

		public static bool EffectiveShowSummonCounter => ShowSummonCounter.Value;

		public static bool EffectiveShowSkillProgress => ShowSkillProgress.Value;
		public static SkillProgressBarColor EffectiveSkillProgressBarColor => SkillProgressBarColorChoice.Value;

		public static SkillProgressPercentageLocation EffectiveSkillProgressPercentageLocation
		{
			get
			{
				if (EffectiveNotificationModeChoice == NotificationMode.Vanilla)
				{
					return SkillProgressPercentageLocation.InformationRail;
				}

				return SkillProgressPercentageLocationChoice.Value;
			}
		}

		// ===== Effective Items & Interaction
		public static BiomeCraftingTabsMode EffectiveBiomeCraftingTabsChoice => ResolveEnum(BiomeCraftingTabsChoice, BiomeCraftingTabsOverrideChoice, BiomeCraftingTabsModeOverride.UserChoice);
		public static bool EffectiveBiomeSortedCraftingTabs => EffectiveBiomeCraftingTabsChoice != BiomeCraftingTabsMode.Off;

		public static bool EffectiveShowOwnedResources => ShowOwnedResources.Value;
		public static bool EffectiveExpandedGraustenChest => ExpandedGraustenChest.Value;
		public static bool EffectiveCompactWardrobe => CompactWardrobe.Value;
		public static EnemyNameplateMode EffectiveEnemyNameplateChoice => ResolveEnum(EnemyNameplateChoice, EnemyNameplatesOverride, EnemyNameplateModeOverride.UserChoice);
		public static int EffectiveEnemyNameplateDistance => EnemyNameplateDistance.Value;
		public static bool EffectiveShowTamingProgress => ResolveBool(ShowTamingProgress, TamingProgressOverride);
		public static ItemQualityMode EffectiveItemQualityIndicatorChoice => ItemQualityIndicatorChoice.Value;
		public static ItemQualitySymbol EffectiveItemQualitySymbolChoice => ItemQualitySymbolChoice.Value;
		public static ItemQualityColor EffectiveItemQualityColorChoice => ItemQualityColorChoice.Value;
		public static bool EffectiveColoredItemDurabilityBar => ColoredItemDurabilityBar.Value;

		// ===== Effective Detailed Hovers
		public static HoverInfoMode EffectiveDetailedHoverInfoChoice
		{
			get
			{
				if (!ServerOverridesEnabled.Value || DetailedHoversOverride.Value == BoolOverride.UserChoice)
					return DetailedHoverInfoChoice.Value;

				switch (DetailedHoversOverride.Value)
				{
					case BoolOverride.ForceOn:
						return DetailedHoverInfoChoice.Value == HoverInfoMode.Off
							? HoverInfoMode.ColoredText
							: DetailedHoverInfoChoice.Value;

					case BoolOverride.ForceOff:
						return HoverInfoMode.Off;

					default:
						return DetailedHoverInfoChoice.Value;
				}
			}
		}

		public static ContainerContentsMode EffectiveContainerContentsChoice
		{
			get
			{
				if (!ServerOverridesEnabled.Value || ContainerContentsOverride.Value == BoolOverride.UserChoice)
					return ContainerContentsChoice.Value;

				switch (ContainerContentsOverride.Value)
				{
					case BoolOverride.ForceOn:
						return ContainerContentsChoice.Value == ContainerContentsMode.Off
							? ContainerContentsMode.IconsHorizontal
							: ContainerContentsChoice.Value;

					case BoolOverride.ForceOff:
						return ContainerContentsMode.Off;

					default:
						return ContainerContentsChoice.Value;
				}
			}
		}

		public static ContainerHoverMode EffectiveContainerHoverModeChoice => ContainerHoverModeChoice.Value;
		public static BeeHoverMode EffectiveBeehiveHoverModeChoice => BeehiveHoverModeChoice.Value;
		public static PlantHoverMode EffectivePlantHoverModeChoice => PlantHoverModeChoice.Value;
		public static FermenterHoverMode EffectiveFermenterHoverModeChoice => FermenterHoverModeChoice.Value;
		public static CookingStationHoverMode EffectiveCookingStationHoverModeChoice => CookingStationHoverModeChoice.Value;
		public static SmelterHoverMode EffectiveSmelterHoverModeChoice => SmelterHoverModeChoice.Value;
		public static EggHoverMode EffectiveEggHoverModeChoice => EggHoverModeChoice.Value;

		// ===== Effective Notifications
		public static NotificationMode EffectiveNotificationModeChoice => ResolveEnum(NotificationModeChoice, NotificationModeOverrideChoice, NotificationModeOverride.UserChoice);
		public static Vector2 EffectiveNotificationPosition => NotificationPosition.Value;
		public static int EffectiveNotificationScale => NotificationScale.Value;
		public static float EffectiveNotificationDuration => NotificationDuration.Value;
		public static int EffectiveNotificationMaxVisible => NotificationMaxVisible.Value;

		// ===== Init
		public static void Init(ConfigFile configFile)
		{
			Config = configFile;

			// ===== General & HUD
			UIStyleChoice = CreateConfig(Configs.UIStyle, UIStyle.Style1);
			UIStyleManager.Initialize(UIStyleChoice);
			InfoRailDisplayModeChoice = CreateConfig(Configs.UIInfoRailDisplayMode, InfoRailDisplayMode.Icons);
			UIAnimationsEnabled = CreateConfig(Configs.UIAnimations, true);
			BetterLoadingTipsEnabled = CreateConfig(Configs.UIBetterLoadingTips, true);
			PortalTransitionChoice = CreateConfig(Configs.UIPortalTransition, PortalTransitionMode.Images);
			ShowCurrentDay = CreateConfig(Configs.UICurrentDay, true);
			TimeChoice = CreateConfig(Configs.UITimeMode, TimeMode.DigitalClock);
			ColorDayPhases = CreateConfig(Configs.UIColorDayPhases, true);
			ShowWeatherForecast = CreateConfig(Configs.UIWeatherForecast, true);
			ShowSmartBiome = CreateConfig(Configs.UISmartBiome, true);
			AlternateBiomeDisplayModeChoice = CreateConfig(Configs.UIAlternateBiomeNames, AlternateBiomeDisplayMode.TwoRows);
			ShowBoatSpeed = CreateConfig(Configs.UIBoatSpeed, true);
			ShowBoatHealth = CreateConfig(Configs.UIBoatHealth, true);
			ShowOnlinePlayers = CreateConfig(Configs.UIOnlinePlayers, true);
			ShowBossExpirationMessage = CreateConfig(Configs.UIShowPowerExpiration, true);
			ShowHeatLevelInAshlands = CreateConfig(Configs.UIAshlandsHeatLevel, true);
			ShowRaidTimer = CreateConfig(Configs.UIRaidTimer, true);
			StatusEffectsUnderMinimap = CreateConfig(Configs.UIStatusEffectsUnderMinimap, true);
			GlobalChatByDefault = CreateConfig(Configs.UIGlobalChatByDefault, true);
			ShowCharacterStatistics = CreateConfig(Configs.UICharacterStatistics, true);

			// ===== Information Rail			
			InfoRailPosition = CreateConfig(Configs.UIInfoRailPosition, new Vector2(-88f, -230f));
			InfoRailScale = CreateScaleConfig(Configs.UIInfoRailScale, 100);
			InventoryDisplayChoice = CreateConfig(Configs.UIInventoryWeightAndSlots, InventoryDisplayMode.WeightAndFreeSlots);
			EnemyDetectorChoice = CreateConfig(Configs.UIEnemyDetector, EnemyDetectorMode.Consolidated);
			EnemyDetectorPositionChoice = CreateConfig(Configs.UIEnemyDetectorPosition, EnemyDetectorPosition.TopCenter);
			EnemyRailPosition = CreateConfig(Configs.UIEnemyRailPosition, new Vector2(0f, -44f));
			EnemyRailScale = CreateScaleConfig(Configs.UIEnemyRailScale, 100);
			ShowSummonCounter = CreateConfig(Configs.UISummonCounter, true);
			SummonCounterPosition = CreateConfig(Configs.UISummonCounterPosition, new Vector2(38f, -85f));
			SummonCounterScale = CreateScaleConfig(Configs.UISummonCounterScale, 100);
			ShowSkillProgress = CreateConfig(Configs.UIShowSkillProgress, true);
			SkillProgressBarColorChoice = CreateConfig(Configs.UISkillProgressBarColor, SkillProgressBarColor.Gold);
			SkillProgressPercentageLocationChoice = CreateConfig(Configs.UISkillProgressPercentageLocation, SkillProgressPercentageLocation.NotificationArea);

			// ===== Items & Interaction
			BiomeCraftingTabsChoice = CreateConfig(Configs.UIBiomeSortedCraftingTabs, BiomeCraftingTabsMode.Scrolling);
			ShowOwnedResources = CreateConfig(Configs.UIShowOwnedResources, true);
			ExpandedGraustenChest = CreateConfig(Configs.UIExpandedGraustenChest, true);
			CompactWardrobe = CreateConfig(Configs.UICompactWardrobe, true);
			EnemyNameplateChoice = CreateConfig(Configs.UIEnemyNameplateMode, EnemyNameplateMode.BarsWithHealth);
			EnemyNameplateDistance = CreateConfig(Configs.UIEnemyNameplateDistance, 200, new AcceptableValueRange<int>(50, 200));
			ShowTamingProgress = CreateConfig(Configs.UITamingProgress, true);
			ItemQualityIndicatorChoice = CreateConfig(Configs.UIItemQualityIndicatorMode, ItemQualityMode.Horizontal);
			ItemQualitySymbolChoice = CreateConfig(Configs.UIItemQualitySymbol, ItemQualitySymbol.Star);
			ItemQualityColorChoice = CreateConfig(Configs.UIItemQualityColor, ItemQualityColor.Yellow);
			ColoredItemDurabilityBar = CreateConfig(Configs.UIItemDurabilityColor, true);

			// ===== Detailed Hovers
			DetailedHoverInfoChoice = CreateConfig(Configs.UIHoverInfoMode, HoverInfoMode.ColoredText);
			ContainerContentsChoice = CreateConfig(Configs.UIContainerContents, ContainerContentsMode.IconsHorizontal);
			ContainerContentsOffset = CreateConfig(Configs.UIContainerContentsOffset, Vector2.zero);
			ContainerContentsScale = CreateScaleConfig(Configs.UIContainerContentsScale, 100);
			ContainerHoverModeChoice = CreateConfig(Configs.UIContainerHoverMode, ContainerHoverMode.CurrentPerMax);
			BeehiveHoverModeChoice = CreateConfig(Configs.UIBeeHoverMode, BeeHoverMode.RemainingTime);
			PlantHoverModeChoice = CreateConfig(Configs.UIPlantHoverMode, PlantHoverMode.RemainingTime);
			FermenterHoverModeChoice = CreateConfig(Configs.UIFermenterHoverMode, FermenterHoverMode.RemainingTime);
			CookingStationHoverModeChoice = CreateConfig(Configs.UICookingStationHoverMode, CookingStationHoverMode.RemainingTime);
			SmelterHoverModeChoice = CreateConfig(Configs.UISmelterHoverMode, SmelterHoverMode.RemainingTime);
			EggHoverModeChoice = CreateConfig(Configs.UIEggHoverMode, EggHoverMode.RemainingTime);

			// ===== Notifications
			NotificationModeChoice = CreateConfig(Configs.UINotificationMode, NotificationMode.Enhanced);
			NotificationPosition = CreateConfig(Configs.UINotificationPosition, new Vector2(47f, -120f));
			NotificationScale = CreateScaleConfig(Configs.UINotificationScale, 100);
			NotificationDuration = CreateConfig(Configs.UINotificationDuration, 6f);
			NotificationMaxVisible = CreateConfig(Configs.UINotificationMaxVisible, 5);

			// ===== Server Overrides
			ServerOverridesLocked = CreateServerOverride(Configs.LockServerOverrides, true);
			_ = configSync.AddLockingConfigEntry(ServerOverridesLocked);
			ServerOverridesEnabled = CreateServerOverride(Configs.EnableServerOverrides, true);
			InfoRailDisplayModeOverrideChoice = CreateServerOverride(Configs.OverrideInfoRailDisplayMode, InfoRailDisplayModeOverride.UserChoice);
			EnemyDetectorOverride = CreateServerOverride(Configs.OverrideEnemyDetector, BoolOverride.UserChoice);
			BiomeCraftingTabsOverrideChoice = CreateServerOverride(Configs.OverrideBiomeCraftingTabs, BiomeCraftingTabsModeOverride.UserChoice);
			CurrentDayOverride = CreateServerOverride(Configs.OverrideCurrentDay, BoolOverride.UserChoice);
			CurrentTimeOverride = CreateServerOverride(Configs.OverrideCurrentTime, TimeModeOverride.UserChoice);
			WeatherForecastOverride = CreateServerOverride(Configs.OverrideWeatherForecast, BoolOverride.UserChoice);
			SmartBiomeOverride = CreateServerOverride(Configs.OverrideSmartBiome, BoolOverride.UserChoice);
			AlternateBiomeDisplayModeOverrideChoice = CreateServerOverride(Configs.OverrideAlternateBiomeNames, AlternateBiomeDisplayModeOverride.UserChoice);
			AshlandsHeatOverride = CreateServerOverride(Configs.OverrideAshlandsHeat, BoolOverride.UserChoice);
			EnemyNameplatesOverride = CreateServerOverride(Configs.OverrideEnemyNameplates, EnemyNameplateModeOverride.UserChoice);
			TamingProgressOverride = CreateServerOverride(Configs.OverrideTamingProgress, BoolOverride.UserChoice);
			DetailedHoversOverride = CreateServerOverride(Configs.OverrideDetailedHovers, BoolOverride.UserChoice);
			ContainerContentsOverride = CreateServerOverride(Configs.OverrideContainerContents, BoolOverride.UserChoice);
			GlobalChatByDefaultOverride = CreateServerOverride(Configs.OverrideGlobalChatByDefault, BoolOverride.UserChoice);
			NotificationModeOverrideChoice = CreateServerOverride(Configs.OverrideNotificationMode, NotificationModeOverride.UserChoice);

			SetupWatcher();
		}

		private static ConfigEntry<T> CreateConfig<T>(ConfigMetadata metadata, T defaultValue, AcceptableValueBase acceptableValues = null)
		{
			ConfigurationManagerAttributes attributes = new ConfigurationManagerAttributes
			{
				Order = metadata.Order
			};

			ConfigEntry<T> configEntry = Config.Bind(metadata.Section, metadata.Name, defaultValue, new ConfigDescription(metadata.Description, acceptableValues, attributes));
			configEntry.SettingChanged += (_, __) => OnConfigChanged(metadata.Name);
			return configEntry;
		}

		private static ConfigEntry<int> CreateScaleConfig(ConfigMetadata metadata, int defaultValue)
		{
			return CreateConfig(metadata, defaultValue, new AcceptableValueRange<int>(50, 150));
		}

		private static ConfigEntry<T> CreateServerOverride<T>(ConfigMetadata metadata, T defaultValue)
		{
			ConfigurationManagerAttributes attributes = new ConfigurationManagerAttributes
			{
				Order = metadata.Order
			};

			ConfigEntry<T> configEntry = Config.Bind(metadata.Section, metadata.Name, defaultValue, new ConfigDescription(metadata.Description, null, attributes));

			SyncedConfigEntry<T> syncedConfigEntry = configSync.AddConfigEntry(configEntry);
			syncedConfigEntry.SynchronizedConfig = true;

			configEntry.SettingChanged += (_, __) => OnConfigChanged(metadata.Name);

			return configEntry;
		}

		private static bool ResolveBool(ConfigEntry<bool> localEntry, ConfigEntry<BoolOverride> overrideEntry)
		{
			if (!ServerOverridesEnabled.Value || overrideEntry.Value == BoolOverride.UserChoice)
				return localEntry.Value;

			switch (overrideEntry.Value)
			{
				case BoolOverride.ForceOn:
					return true;

				case BoolOverride.ForceOff:
					return false;

				default:
					return localEntry.Value;
			}
		}

		private static TLocal ResolveEnum<TLocal, TOverride>(ConfigEntry<TLocal> localEntry, ConfigEntry<TOverride> overrideEntry, TOverride userChoice) where TLocal : struct, Enum where TOverride : struct, Enum
		{
			if (!ServerOverridesEnabled.Value)
				return localEntry.Value;

			TOverride overrideValue = overrideEntry.Value;

			if (EqualityComparer<TOverride>.Default.Equals(overrideValue, userChoice))
				return localEntry.Value;

			if (EnumOverrideCache<TLocal, TOverride>.Values.TryGetValue(overrideValue, out TLocal resolvedValue))
				return resolvedValue;

			if (Enum.TryParse(overrideValue.ToString(), out resolvedValue))
				return resolvedValue;

			log.Warn($"Could not resolve server override '{overrideEntry.Definition.Key}' value '{overrideValue}'. Falling back to local value.");
			return localEntry.Value;
		}

		private static class EnumOverrideCache<TLocal, TOverride> where TLocal : struct, Enum where TOverride : struct, Enum
		{
			public static readonly Dictionary<TOverride, TLocal> Values = BuildValues();

			private static Dictionary<TOverride, TLocal> BuildValues()
			{
				Dictionary<TOverride, TLocal> values = new Dictionary<TOverride, TLocal>();

				foreach (TOverride overrideValue in Enum.GetValues(typeof(TOverride)))
				{
					if (Enum.TryParse(overrideValue.ToString(), out TLocal resolvedValue))
					{
						values[overrideValue] = resolvedValue;
					}
				}

				return values;
			}
		}

		private static void SetupWatcher()
		{
			watcher = new FileSystemWatcher(Paths.ConfigPath, ConfigFileName)
			{
				IncludeSubdirectories = true,
				SynchronizingObject = ThreadingHelper.SynchronizingObject,
				EnableRaisingEvents = true
			};

			watcher.Changed += ReadConfigValues;
			watcher.Created += ReadConfigValues;
			watcher.Renamed += ReadConfigValues;
		}

		private static void ReadConfigValues(object sender, FileSystemEventArgs e)
		{
			if (!File.Exists(ConfigFileFullPath)) return;

			try
			{
				Config.Reload();
			}
			catch
			{
				log.Error($"There was an issue loading {ConfigFileName}");
			}
		}

		private static void OnConfigChanged(string configName)
		{
			log.Info($"Config setting '{configName}' changed!");
			Config.Save();

			// ===== General & HUD
			if (configName == Configs.UICurrentDay.Name ||
				configName == Configs.UITimeMode.Name ||
				configName == Configs.OverrideCurrentDay.Name ||
				configName == Configs.OverrideCurrentTime.Name ||
				configName == Configs.EnableServerOverrides.Name)
			{
				UITimeAndDay.UpdatePositions();
			}

			if (configName == Configs.UIAnimations.Name)
			{
				UIInfoRail.ApplyAnimationSetting();
				UISummonDisplay.ApplyAnimationSetting();
				UINotifications.ApplyAnimationSetting();
			}

			if (configName == Configs.UIAlternateBiomeNames.Name ||
				configName == Configs.OverrideAlternateBiomeNames.Name ||
				configName == Configs.EnableServerOverrides.Name)
			{
				UIAlternateBiomeNames.RefreshFromConfig();
			}

			// ===== Information Rail
			if (configName == Configs.UIInfoRailPosition.Name ||
				configName == Configs.UIInfoRailScale.Name)
			{
				UIInfoRail.ApplyInfoRailTransform();
			}

			if (configName == Configs.UIEnemyRailPosition.Name ||
				configName == Configs.UIEnemyRailScale.Name)
			{
				UIInfoRail.ApplyEnemyRailTransform();
			}

			if (configName == Configs.UISummonCounterPosition.Name ||
				configName == Configs.UISummonCounterScale.Name)
			{
				UISummonDisplay.ApplySummonCounterTransform();
			}

			// ===== Items & Interaction
			if (configName == Configs.UIBiomeSortedCraftingTabs.Name ||
				configName == Configs.OverrideBiomeCraftingTabs.Name ||
				configName == Configs.EnableServerOverrides.Name)
			{
				UICraftingTabs.RefreshFromConfig();
			}

			if (configName == Configs.UIItemQualityIndicatorMode.Name ||
				configName == Configs.UIItemQualitySymbol.Name ||
				configName == Configs.UIItemQualityColor.Name)
			{
				UIItemQuality.UpdateSymbols();
			}

			if (configName == Configs.UIEnemyNameplateDistance.Name)
			{
				UIEnemyNameplates.RefreshDisplayDistance();
			}

			// ===== Detailed Hovers
			if (configName == Configs.UIHoverInfoMode.Name ||
				configName == Configs.UIContainerContents.Name ||
				configName == Configs.UIContainerContentsOffset.Name ||
				configName == Configs.UIContainerContentsScale.Name ||
				configName == Configs.OverrideDetailedHovers.Name ||
				configName == Configs.OverrideContainerContents.Name ||
				configName == Configs.EnableServerOverrides.Name)
			{
				UIContainerContents.HideContainerContents();
			}

			// ===== Notifications
			if (configName == Configs.UINotificationMode.Name ||
				configName == Configs.OverrideNotificationMode.Name ||
				configName == Configs.EnableServerOverrides.Name ||
				configName == Configs.UINotificationDuration.Name ||
				configName == Configs.UINotificationMaxVisible.Name)
			{
				UINotifications.RefreshFromConfig();
			}

			if (configName == Configs.UINotificationMode.Name ||
				configName == Configs.OverrideNotificationMode.Name ||
				configName == Configs.EnableServerOverrides.Name ||
				configName == Configs.UIShowSkillProgress.Name ||
				configName == Configs.UISkillProgressPercentageLocation.Name)
			{
				UIInfoRail.RefreshSkillProgressPercentageLocation();
			}

			if (configName == Configs.UINotificationPosition.Name ||
				configName == Configs.UINotificationScale.Name)
			{
				UINotifications.ApplyNotificationTransform();
			}
		}
	}
}