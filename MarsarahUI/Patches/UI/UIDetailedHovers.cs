using HarmonyLib;
using MarsarahUI.Managers;
using System;
using System.Text;
using System.Reflection;
using UnityEngine;
using static MarsarahUI.Managers.ConfigManager;

namespace MarsarahUI.Patches.UI
{
	internal class UIDetailedHovers
	{
		private static readonly LogManager log = new LogManager("UI Detailed Hover Info", LogManager.LogLevel.Warning);

		private static readonly MethodInfo GetHoneyLevelMethod = typeof(Beehive).GetMethod("GetHoneyLevel", BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo GetTimeSincePlantedMethod = typeof(Plant).GetMethod("TimeSincePlanted", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetGrowTimeMethod = typeof(Plant).GetMethod("GetGrowTime", BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo GetFermenterStatusMethod = typeof(Fermenter).GetMethod("GetStatus", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetFermenterContentNameMethod = typeof(Fermenter).GetMethod("GetContentName", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetFermentationTimeMethod = typeof(Fermenter).GetMethod("GetFermentationTime", BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo GetSlotMethod = typeof(CookingStation).GetMethod("GetSlot", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetItemConversionMethod = typeof(CookingStation).GetMethod("GetItemConversion", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetHoverTextMethod = typeof(CookingStation).GetMethod("HoverText", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetCSFuelMethod = typeof(CookingStation).GetMethod("GetFuel", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo OnHoverFuelSwitchMethod = typeof(CookingStation).GetMethod("OnHoverFuelSwitch", BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo GetQueueSizeMethod = typeof(Smelter).GetMethod("GetQueueSize", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetFuelMethod = typeof(Smelter).GetMethod("GetFuel", BindingFlags.NonPublic | BindingFlags.Instance);
		private static readonly MethodInfo GetBakeTimerMethod = typeof(Smelter).GetMethod("GetBakeTimer", BindingFlags.NonPublic | BindingFlags.Instance);

		private static readonly MethodInfo ContainerCheckAccessMethod = AccessTools.Method(typeof(Container), "CheckAccess", new Type[] { typeof(long) });

		private static readonly Func<Beehive, int> GetHoneyLevelGetter = CreateGetter<Beehive, int>(GetHoneyLevelMethod);

		private static readonly Func<Plant, double> GetTimeSincePlantedGetter = CreateGetter<Plant, double>(GetTimeSincePlantedMethod);
		private static readonly Func<Plant, float> GetGrowTimeGetter = CreateGetter<Plant, float>(GetGrowTimeMethod);

		private static readonly Func<Fermenter, string> GetFermenterContentNameGetter = CreateGetter<Fermenter, string>(GetFermenterContentNameMethod);
		private static readonly Func<Fermenter, double> GetFermentationTimeGetter = CreateGetter<Fermenter, double>(GetFermentationTimeMethod);

		private static readonly Func<Smelter, int> GetQueueSizeGetter = CreateGetter<Smelter, int>(GetQueueSizeMethod);
		private static readonly Func<Smelter, float> GetFuelGetter = CreateGetter<Smelter, float>(GetFuelMethod);
		private static readonly Func<Smelter, float> GetBakeTimerGetter = CreateGetter<Smelter, float>(GetBakeTimerMethod);

		private static GameObject cachedEggPrefab;
		private static Character cachedEggCharacter;

		[HarmonyPatch(typeof(Hud), "OnDestroy")]
		private static class DetailedHoverHudDestroyPatch
		{
			private static void Postfix()
			{
				cachedEggPrefab = null;
				cachedEggCharacter = null;

				log.Info("Cleared detailed hover caches.");
			}
		}

		[HarmonyPatch(typeof(Container), nameof(Container.GetHoverText))]
		internal static class DetailedHoverContainer_Patch
		{
			private static void Postfix(Container __instance, Inventory ___m_inventory, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off) return;

				bool showContainerInfo = ConfigManager.EffectiveContainerHoverModeChoice != ContainerHoverMode.Off;
				bool showContainerContents = ConfigManager.EffectiveContainerContentsChoice != ContainerContentsMode.Off;

				if (!showContainerInfo && !showContainerContents) return;

				if (__instance.m_checkGuardStone &&
					!PrivateArea.CheckAccess(__instance.transform.position, 0f, flash: false))
				{
					string localizedName = Localization.instance.Localize(__instance.m_name);
					__result = $"{localizedName}\nContents hidden by ward.";
					return;
				}

				if (!HasContainerAccess(__instance)) return;
				if (___m_inventory == null || ___m_inventory.NrOfItems() == 0) return;

				__result = GetContainerHover(__instance, ___m_inventory);
			}

			private static string GetContainerHover(Container container, Inventory inventory)
			{
				ContainerHoverMode containerMode = ConfigManager.EffectiveContainerHoverModeChoice;

				int max = inventory.GetWidth() * inventory.GetHeight();
				string containerText = "";

				switch (containerMode)
				{
					case ContainerHoverMode.CurrentPerMax:
						int used = inventory.NrOfItems();
						string usedPerMaxText = $"{used}/{max}";
						containerText = PaintTextIfEnabled(usedPerMaxText, GetInventoryRatioColor(used, max));
						break;

					case ContainerHoverMode.AmountOfFreeSlots:
						int emptySlots = inventory.GetEmptySlots();
						string emptySlotsText = emptySlots.ToString();
						containerText = $"Free Slots: {PaintTextIfEnabled(emptySlotsText, GetInventoryEmptySlotsColor(emptySlots, max))}";
						break;

					case ContainerHoverMode.Percent:
						float usedPercentRaw = inventory.SlotsUsedPercentage();
						float usedPercentNormalized = usedPercentRaw / 100f;
						string usedPercentText = $"{usedPercentRaw}%";
						containerText = PaintTextIfEnabled(usedPercentText, GetPercentColorInverted(usedPercentNormalized));
						break;
				}

				string localizedName = Localization.instance.Localize(container.m_name);
				string localizedOpen = Localization.instance.Localize("$piece_container_open");
				string localizedStack = Localization.instance.Localize("$msg_stackall_hover");
				string useKeyColored = $"[{PaintText(Localization.instance.Localize("$KEY_Use"), Color.yellow)}]";
				string containerItemsLine = UIContainerContents.GetContainerInventoryList(container, inventory);

				string header = containerMode != ContainerHoverMode.Off ? $"{localizedName} ({containerText})" : localizedName;

				return containerItemsLine != ""
					? $"{header}\n{useKeyColored} {localizedOpen} {localizedStack}\n\n{containerItemsLine}"
					: $"{header}\n{useKeyColored} {localizedOpen} {localizedStack}";
			}

			private static Color GetInventoryRatioColor(int used, int max)
			{
				float fill = max > 0 ? (float)used / max : 0f;

				return fill < 0.5f
					? Color.Lerp(Color.green, Color.yellow, fill / 0.5f)
					: Color.Lerp(Color.yellow, Color.red, (fill - 0.5f) / 0.5f);
			}

			private static Color GetInventoryEmptySlotsColor(int empty, int max)
			{
				float fill = max > 0 ? (float)empty / max : 0f;

				return fill < 0.5f
					? Color.Lerp(Color.red, Color.yellow, fill / 0.5f)
					: Color.Lerp(Color.yellow, Color.green, (fill - 0.5f) / 0.5f);
			}
		}

		[HarmonyPatch(typeof(Beehive), nameof(Beehive.GetHoverText))]
		internal static class DetailedHoverBeehive_Patch
		{
			private static bool Prefix(Beehive __instance, ZNetView ___m_nview, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveBeehiveHoverModeChoice == BeeHoverMode.Off) return true;

				if (!PrivateArea.CheckAccess(__instance.transform.position, 0f, flash: false))
				{
					__result = Localization.instance.Localize(__instance.m_name + "\n$piece_noaccess");
					return false;
				}

				__result = GetBeehiveHover(__instance, ___m_nview);
				return false;
			}

			private static string GetBeehiveHover(Beehive beehive, ZNetView nview)
			{
				string name = Localization.instance.Localize(beehive.m_name);

				if (GetHoneyLevelMethod == null || nview?.GetZDO() == null)
				{
					log.Warn("Beehive reflection methods not found.");
					return name;
				}

				int honeyLevel = InvokeGetter(beehive, GetHoneyLevelGetter, GetHoneyLevelMethod);
				float produced = nview.GetZDO().GetFloat("product");
				float remaining = beehive.m_secPerUnit - produced;

				BeeHoverMode beeMode = ConfigManager.EffectiveBeehiveHoverModeChoice;
				string progressText = "";

				switch (beeMode)
				{
					case BeeHoverMode.Percent:
						float honeyPercent = Mathf.Clamp01(produced / beehive.m_secPerUnit);
						progressText = PaintTextIfEnabled($"{honeyPercent:0%}", GetPercentColor(honeyPercent));
						break;

					case BeeHoverMode.RemainingTime:
						progressText = PaintTextIfEnabled(FormatTime(remaining), Color.cyan);
						break;

					case BeeHoverMode.PercentAndTime:
						float combinedPercent = Mathf.Clamp01(produced / beehive.m_secPerUnit);
						string percentColored = PaintTextIfEnabled($"{combinedPercent:0%}", GetPercentColor(combinedPercent));
						string timeColored = PaintTextIfEnabled(FormatTime(remaining), Color.cyan);
						progressText = $"{percentColored} - {timeColored}";
						break;
				}

				string productName = Localization.instance.Localize(beehive.m_honeyItem.m_itemData.m_shared.m_name);
				Color honeyColor = GetHoneyColor(honeyLevel, beehive.m_maxHoney);
				string productColored = PaintTextIfEnabled(productName, honeyColor);
				string honeyCountColored = PaintTextIfEnabled("x" + honeyLevel, honeyColor);
				string useKeyColored = $"[{PaintText(Localization.instance.Localize("$KEY_Use"), Color.yellow)}]";

				if (honeyLevel == beehive.m_maxHoney)
				{
					return $"{name} ( {productColored} {honeyCountColored} )\n{useKeyColored} {Localization.instance.Localize("$piece_beehive_extract")}";
				}

				if (honeyLevel > 0)
				{
					return $"{name} ( {progressText}, {productColored} {honeyCountColored} )\n{useKeyColored} {Localization.instance.Localize("$piece_beehive_extract")}";
				}

				string emptyText = PaintTextIfEnabled(Localization.instance.Localize("$piece_container_empty"), GetEmptyColor());

				return $"{name} ( {progressText}, {emptyText} )\n{useKeyColored} {Localization.instance.Localize("$piece_beehive_check")}";
			}

			private static Color GetHoneyColor(int honeyLevel, int maxHoney)
			{
				float fill = maxHoney > 0 ? (float)honeyLevel / maxHoney : 0f;

				return fill < 0.5f
					? Color.Lerp(Color.red, Color.yellow, fill / 0.5f)
					: Color.Lerp(Color.yellow, Color.green, (fill - 0.5f) / 0.5f);
			}

			private static Color GetEmptyColor()
			{
				return new Color(1f, 0.4f, 0f);
			}
		}

		[HarmonyPatch(typeof(Plant), nameof(Plant.GetHoverText))]
		internal static class DetailedHoverPlant_Patch
		{
			private static bool Prefix(Plant __instance, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectivePlantHoverModeChoice == PlantHoverMode.Off) return true;

				if (!PrivateArea.CheckAccess(__instance.transform.position, 0f, flash: false))
				{
					__result = Localization.instance.Localize(__instance.m_name + "\n$piece_noaccess");
					return false;
				}

				__result = GetPlantHover(__instance);
				return false;
			}

			private static string GetPlantHover(Plant plant)
			{
				string name = Localization.instance.Localize(plant.m_name);

				if (GetTimeSincePlantedMethod == null || GetGrowTimeMethod == null)
				{
					log.Warn("Plant reflection methods not found.");
					return name;
				}

				PlantHoverMode plantMode = ConfigManager.EffectivePlantHoverModeChoice;

				double age = InvokeGetter(plant, GetTimeSincePlantedGetter, GetTimeSincePlantedMethod);
				float growTime = InvokeGetter(plant, GetGrowTimeGetter, GetGrowTimeMethod);

				string growthLine = "";

				switch (plantMode)
				{
					case PlantHoverMode.Percent:
						float growthPercent = Mathf.Clamp01((float)(age / growTime));
						growthLine = PaintTextIfEnabled($"{growthPercent:0%}", GetPercentColor(growthPercent));
						break;

					case PlantHoverMode.RemainingTime:
						float remaining = Mathf.Max(0f, growTime - (float)age);
						growthLine = PaintTextIfEnabled(FormatTime(remaining), Color.cyan);
						break;

					case PlantHoverMode.PercentAndTime:
						float combinedPercent = Mathf.Clamp01((float)(age / growTime));
						string percentColored = PaintTextIfEnabled($"{combinedPercent:0%}", GetPercentColor(combinedPercent));

						float combinedRemaining = Mathf.Max(0f, growTime - (float)age);
						string timeColored = PaintTextIfEnabled(FormatTime(combinedRemaining), Color.cyan);

						growthLine = $"{percentColored} - {timeColored}";
						break;
				}

				string useKeyColored = $"[{PaintText(Localization.instance.Localize("$KEY_Use"), Color.yellow)}]";

				if (age >= growTime)
				{
					return $"{name} ( {Localization.instance.Localize("$hud_ready")} )\n{useKeyColored} {Localization.instance.Localize("$inventory_pickup")}";
				}

				return $"{name} ( {growthLine} )";
			}
		}

		[HarmonyPatch(typeof(Fermenter), nameof(Fermenter.GetHoverText))]
		internal static class DetailedHoverFermenter_Patch
		{
			private static bool Prefix(Fermenter __instance, bool ___m_exposed, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveFermenterHoverModeChoice == FermenterHoverMode.Off) return true;

				if (!PrivateArea.CheckAccess(__instance.transform.position, 0f, flash: false))
				{
					__result = Localization.instance.Localize(__instance.m_name + "\n$piece_noaccess");
					return false;
				}

				string hoverText = GetFermenterHover(__instance, ___m_exposed);

				if (hoverText == null) return true;

				__result = hoverText;
				return false;
			}

			private static string GetFermenterHover(Fermenter fermenter, bool exposed)
			{
				string name = Localization.instance.Localize(fermenter.m_name);

				if (GetFermenterStatusMethod == null ||
					GetFermenterContentNameMethod == null ||
					GetFermentationTimeMethod == null)
				{
					log.Warn("Fermenter reflection methods not found.");
					return null;
				}

				object statusObject = GetFermenterStatusMethod.Invoke(fermenter, null);
				if (statusObject == null) return null;

				string statusName = Enum.GetName(GetFermenterStatusMethod.ReturnType, statusObject);

				switch (statusName)
				{
					case "Fermenting":
						string contentName = Localization.instance.Localize(InvokeGetter(fermenter, GetFermenterContentNameGetter, GetFermenterContentNameMethod));
						string localizedExposed = Localization.instance.Localize("$piece_fermenter_exposed");
						string localizedFermenting = Localization.instance.Localize("$piece_fermenter_fermenting");

						if (exposed)
						{
							return $"{name} ( {contentName} )\n{localizedExposed}";
						}

						double timePassed = InvokeGetter(fermenter, GetFermentationTimeGetter, GetFermentationTimeMethod);
						float totalTime = fermenter.m_fermentationDuration;

						switch (ConfigManager.EffectiveFermenterHoverModeChoice)
						{
							case FermenterHoverMode.Percent:
								float percent = Mathf.Clamp01((float)(timePassed / totalTime));
								return $"{name} ( {contentName} )\n{localizedFermenting}: {PaintTextIfEnabled($"{percent:0%}", GetPercentColor(percent))}";

							case FermenterHoverMode.RemainingTime:
								float remaining = Mathf.Max(0f, totalTime - (float)timePassed);
								return $"{name} ( {contentName} )\n{localizedFermenting}: {PaintTextIfEnabled(FormatTime(remaining), Color.cyan)}";

							case FermenterHoverMode.PercentAndTime:
								float combinedPercent = Mathf.Clamp01((float)(timePassed / totalTime));
								string percentColored = PaintTextIfEnabled($"{combinedPercent:0%}", GetPercentColor(combinedPercent));

								float combinedRemaining = Mathf.Max(0f, totalTime - (float)timePassed);
								string timeColored = PaintTextIfEnabled(FormatTime(combinedRemaining), Color.cyan);

								return $"{name} ( {contentName} )\n{localizedFermenting}: {percentColored} - {timeColored}";
						}

						break;

					case "Ready":
						string readyContentName = InvokeGetter(fermenter, GetFermenterContentNameGetter, GetFermenterContentNameMethod);
						string useKeyColored = $"[{PaintText(Localization.instance.Localize("$KEY_Use"), Color.yellow)}]";
						string localizedReady = PaintTextIfEnabled(Localization.instance.Localize("$piece_fermenter_ready"), Color.green);
						string localizedTap = Localization.instance.Localize("$piece_fermenter_tap");

						return Localization.instance.Localize($"{name} ( {localizedReady} )\n{readyContentName}\n{useKeyColored} {localizedTap}");
				}

				return null;
			}
		}

		[HarmonyPatch(typeof(CookingStation), "Awake")]
		internal static class CookingStation_AddFoodSwitchHoverPatch
		{
			private static void Postfix(CookingStation __instance)
			{				
				if (__instance == null) return;
				// If I add this I need to handle live config somehow. Skipping for the moment.
				//if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off) return;

				if (__instance.m_addFoodSwitch != null &&
					__instance.m_addFoodSwitch.m_onHover == null &&
					GetHoverTextMethod != null)
				{
					__instance.m_addFoodSwitch.m_onHover = () =>
					{
						string vanillaText = Localization.instance.Localize(GetHoverTextMethod.Invoke(__instance, null) as string);

						if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveCookingStationHoverModeChoice == CookingStationHoverMode.Off)
						{
							return vanillaText;
						}

						string hoverText = GetCookingStationHover(__instance);

						return !string.IsNullOrEmpty(hoverText)
							? hoverText
							: vanillaText;
					};
				}

				if (__instance.m_addFuelSwitch != null &&
					__instance.m_addFuelSwitch.m_onHover == null &&
					OnHoverFuelSwitchMethod != null &&
					GetCSFuelMethod != null)
				{
					__instance.m_addFuelSwitch.m_onHover = () =>
					{
						string vanillaText = Localization.instance.Localize(OnHoverFuelSwitchMethod.Invoke(__instance, null) as string);

						if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveCookingStationHoverModeChoice == CookingStationHoverMode.Off)
						{
							return vanillaText;
						}

						float fuel = (float)GetCSFuelMethod.Invoke(__instance, null);
						float remainingSeconds = fuel * __instance.m_secPerFuel;

						if (remainingSeconds <= 0f)
						{
							return vanillaText;
						}

						return $"{vanillaText}\nTime Left: {PaintTextIfEnabled(FormatTime(remainingSeconds), Color.cyan)}";
					};
				}
			}
		}

		[HarmonyPatch(typeof(CookingStation), "GetHoverText")]
		internal static class CookingStationHoverPatch
		{
			private static bool Prefix(CookingStation __instance, ZNetView ___m_nview, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveCookingStationHoverModeChoice == CookingStationHoverMode.Off) return true;
				if (___m_nview == null || !___m_nview.IsValid()) return true;

				bool isOven = __instance.m_useFuel && !__instance.m_requireFire;
				if (isOven && !IsFrostFoundry(__instance)) return true;

				string hoverText = GetCookingStationHover(__instance);

				if (hoverText == null) return true;

				__result = hoverText;
				return false;
			}
		}

		private static string GetCookingStationHover(CookingStation station)
		{
			if (GetSlotMethod == null || GetItemConversionMethod == null)
			{
				log.Warn("CookingStation reflection methods not found.");
				return null;
			}

			string stationName = Localization.instance.Localize(station.m_name);
			StringBuilder slotInfo = null;

			int activeSlots = 0;
			bool hasReadyItem = false;
			bool frostFoundryFinished = false;
			bool hasOvercookedItem = false;

			bool isFrostFoundry = IsFrostFoundry(station);

			object[] slotArguments = { 0, null, 0f, null, false };
			object[] conversionArguments = { null };

			for (int i = 0; i < station.m_slots.Length; i++)
			{
				slotArguments[0] = i;
				slotArguments[1] = null;
				slotArguments[2] = 0f;
				slotArguments[3] = null;
				slotArguments[4] = false;

				GetSlotMethod.Invoke(station, slotArguments);

				string itemName = slotArguments[1] as string;
				float cookedTime = (float)slotArguments[2];

				if (string.IsNullOrEmpty(itemName)) continue;

				if (itemName == station.m_overCookedItem?.name)
				{
					hasOvercookedItem = true;
					continue;
				}

				conversionArguments[0] = itemName;

				CookingStation.ItemConversion itemConversion = (CookingStation.ItemConversion)GetItemConversionMethod.Invoke(station, conversionArguments);

				if (itemConversion == null) continue;

				activeSlots++;

				if (isFrostFoundry && cookedTime >= itemConversion.m_cookTime)
				{
					frostFoundryFinished = true;
					continue;
				}

				if (cookedTime >= itemConversion.m_cookTime && cookedTime < itemConversion.m_cookTime * 2f)
				{
					hasReadyItem = true;
				}

				string displayText = BuildCookingSlotText(itemConversion, cookedTime, itemName);

				if (slotInfo == null)
				{
					slotInfo = new StringBuilder();
				}

				slotInfo.Append('\n').Append(displayText);
			}

			if (frostFoundryFinished) return string.Empty;

			if (activeSlots == 0 && !hasOvercookedItem) return null;

			string slotText = slotInfo?.ToString() ?? "";

			string useKeyColored = $"[{PaintText(Localization.instance.Localize("$KEY_Use"), Color.yellow)}]";
			string localizedCook = Localization.instance.Localize("$piece_cstand_cook");
			string localizedTake = Localization.instance.Localize("$piece_itemstand_take");

			if (hasReadyItem || hasOvercookedItem)
			{
				return $"{stationName}\n{useKeyColored} {localizedTake}{slotText}";
			}

			return activeSlots >= station.m_slots.Length ? $"{stationName}{slotText}" : $"{stationName}\n{useKeyColored} {localizedCook} {slotText}";
		}

		private static string BuildCookingSlotText(CookingStation.ItemConversion conversion, float cookedTime, string currentItemName)
		{
			float cookTime = conversion.m_cookTime;
			float overCookTime = cookTime * 2f;

			GameObject currentPrefab = ObjectDB.instance.GetItemPrefab(currentItemName);

			string currentName = currentPrefab != null
				? Localization.instance.Localize(currentPrefab.GetComponent<ItemDrop>().m_itemData.m_shared.m_name)
				: currentItemName;

			switch (ConfigManager.EffectiveCookingStationHoverModeChoice)
			{
				case CookingStationHoverMode.Percent:
					if (cookedTime > cookTime)
					{
						float overcookPercent = Mathf.Clamp01((cookedTime - cookTime) / cookTime);
						return $"{currentName}: {PaintTextIfEnabled($"{overcookPercent:0%}", GetPercentColorInverted(overcookPercent))}";
					}

					float percent = Mathf.Clamp01(cookedTime / cookTime);
					return $"{currentName}: {PaintTextIfEnabled($"{percent:0%}", GetPercentColor(percent))}";

				case CookingStationHoverMode.RemainingTime:
					if (cookedTime > cookTime)
					{
						float overcookRemaining = Mathf.Max(0f, overCookTime - cookedTime);
						return $"{currentName}: {PaintTextIfEnabled(FormatTime(overcookRemaining), Color.red)}";
					}

					float remaining = Mathf.Max(0f, cookTime - cookedTime);
					return $"{currentName}: {PaintTextIfEnabled(FormatTime(remaining), Color.cyan)}";

				case CookingStationHoverMode.PercentAndTime:
					if (cookedTime > cookTime)
					{
						float overcookPercent = Mathf.Clamp01((cookedTime - cookTime) / cookTime);
						string overcookPercentColored = PaintTextIfEnabled($"{overcookPercent:0%}", GetPercentColorInverted(overcookPercent));

						float overcookRemaining = Mathf.Max(0f, overCookTime - cookedTime);
						string overcookTimeColored = PaintTextIfEnabled(FormatTime(overcookRemaining), Color.red);

						return $"{currentName}: {overcookPercentColored} - {overcookTimeColored}";
					}

					float combinedPercent = Mathf.Clamp01(cookedTime / cookTime);
					string percentColored = PaintTextIfEnabled($"{combinedPercent:0%}", GetPercentColor(combinedPercent));

					float combinedRemaining = Mathf.Max(0f, cookTime - cookedTime);
					string timeColored = PaintTextIfEnabled(FormatTime(combinedRemaining), Color.cyan);

					return $"{currentName}: {percentColored} - {timeColored}";
			}

			return null;
		}

		[HarmonyPatch(typeof(Smelter), "OnHoverAddOre")]
		internal static class SmelterHoverAddPatch
		{
			private static void Postfix(Smelter __instance, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveSmelterHoverModeChoice == SmelterHoverMode.Off) return;

				__result = GetSmelterHover(__instance, __result);
			}
		}

		[HarmonyPatch(typeof(Smelter), "OnHoverAddFuel")]
		internal static class SmelterHoverFuelPatch
		{
			private static void Postfix(Smelter __instance, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveSmelterHoverModeChoice == SmelterHoverMode.Off) return;

				__result = GetSmelterHover(__instance, __result);
			}
		}

		[HarmonyPatch(typeof(Smelter), "OnHoverEmptyOre")]
		internal static class SmelterHoverEmptyPatch
		{
			private static void Postfix(Smelter __instance, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveSmelterHoverModeChoice == SmelterHoverMode.Off) return;

				__result = GetSmelterHover(__instance, __result);
			}
		}

		private static string GetSmelterHover(Smelter smelter, string result)
		{
			if (!smelter.IsActive()) return result;

			if (GetFuelMethod == null || GetQueueSizeMethod == null || GetBakeTimerMethod == null)
			{
				log.Warn("Smelter reflection methods not found.");
				return result;
			}

			float fuel = InvokeGetter(smelter, GetFuelGetter, GetFuelMethod);
			int queueSize = InvokeGetter(smelter, GetQueueSizeGetter, GetQueueSizeMethod);
			float bakeTimer = InvokeGetter(smelter, GetBakeTimerGetter, GetBakeTimerMethod);

			//log.Info($"Frigid Kiln: Fuel={fuel}, Queue={queueSize}, BakeTimer={bakeTimer}, SecondsPerProduct={smelter.m_secPerProduct}, FuelPerProduct={smelter.m_fuelPerProduct}");

			if (Utils.GetPrefabName(smelter.gameObject) == "piece_FrostKiln")
			{
				if (fuel <= 0f || smelter.m_fuelPerProduct <= 0) return result;

				float remainingSecondsFrigid = fuel * smelter.m_secPerProduct / smelter.m_fuelPerProduct;

				return Localization.instance.Localize($"{result}\n{PaintTextIfEnabled(FormatTime(remainingSecondsFrigid), Color.cyan)}");
			}

			if (queueSize <= 0) return result;

			float durationPerItem = smelter.m_secPerProduct;
			int fuelPerProduct = smelter.m_fuelPerProduct;

			int additionalItems;

			if (fuelPerProduct > 0)
			{
				int fullItemsFromFuel = Mathf.FloorToInt(fuel / fuelPerProduct);
				int maxAvailableAfterCurrent = Mathf.Max(0, queueSize - 1);

				additionalItems = Mathf.Clamp(fullItemsFromFuel, 0, maxAvailableAfterCurrent);
			}
			else
			{
				additionalItems = Mathf.Max(0, queueSize - 1);
			}

			float remainingCurrent = Mathf.Clamp(durationPerItem - bakeTimer, 0f, durationPerItem);
			float remainingSeconds = remainingCurrent + additionalItems * durationPerItem;

			float power = 1f;

			if (smelter.m_windmill != null)
			{
				power = Mathf.Max(smelter.m_windmill.GetPowerOutput(), 0.0001f);
				remainingSeconds /= power;
			}

			string hover = "";

			if (smelter.m_windmill != null)
			{
				int percentPower = Mathf.RoundToInt(power * 100f);
				hover += $"\nWind: {PaintTextIfEnabled($"{percentPower}%", GetPercentColor(power))}";
			}

			hover += $"\n{PaintTextIfEnabled(FormatTime(remainingSeconds), Color.cyan)}";

			return Localization.instance.Localize($"{result} {hover}");
		}

		[HarmonyPatch(typeof(EggGrow), nameof(EggGrow.GetHoverText))]
		internal static class EggGrowHoverPatch
		{
			private static void Postfix(EggGrow __instance, ZNetView ___m_nview, ref string __result)
			{
				if (ConfigManager.EffectiveDetailedHoverInfoChoice == HoverInfoMode.Off || ConfigManager.EffectiveEggHoverModeChoice == EggHoverMode.Off) return;

				__result = GetEggHover(__instance, ___m_nview, __result);
			}

			private static string GetEggHover(EggGrow egg, ZNetView nview, string originalHover)
			{
				if (nview == null || !nview.IsValid()) return originalHover;

				ZDO zdo = nview.GetZDO();
				if (zdo == null) return originalHover;

				float growStart = zdo.GetFloat(ZDOVars.s_growStart);
				if (growStart <= 0f) return originalHover;

				double elapsed = ZNet.instance.GetTimeSeconds() - growStart;
				float growTime = egg.m_growTime;

				string creatureName = GetEggCreatureName(egg);

				creatureName = Localization.instance.Localize(creatureName);

				if (elapsed >= growTime)
				{
					return $"{originalHover}\n{creatureName}: {PaintTextIfEnabled("Hatching soon", Color.green)}";
				}

				float percent = Mathf.Clamp01((float)(elapsed / growTime));
				float remaining = Mathf.Max(0f, growTime - (float)elapsed);

				string hover = "";

				switch (ConfigManager.EffectiveEggHoverModeChoice)
				{
					case EggHoverMode.RemainingTime:
						hover = $"{creatureName}: {PaintTextIfEnabled(FormatTime(remaining), Color.cyan)}";
						break;

					case EggHoverMode.Percent:
						hover = $"{creatureName}: {PaintTextIfEnabled($"{percent:0%}", GetPercentColor(percent))}";
						break;

					case EggHoverMode.PercentAndTime:
						string percentColored = PaintTextIfEnabled($"{percent:0%}", GetPercentColor(percent));
						string timeColored = PaintTextIfEnabled(FormatTime(remaining), Color.cyan);

						hover = $"{creatureName}: {percentColored} - {timeColored}";
						break;
				}

				return $"{originalHover}\n{hover}";
			}
		}

		private static string FormatTime(float seconds)
		{
			int totalSeconds = Mathf.FloorToInt(seconds);

			int hours = totalSeconds / 3600;
			int minutes = totalSeconds % 3600 / 60;
			int remainingSeconds = totalSeconds % 60;

			if (hours > 0)
			{
				return $"{hours}h {minutes}m {remainingSeconds}s";
			}

			if (minutes > 0)
			{
				return $"{minutes}m {remainingSeconds}s";
			}

			return $"{remainingSeconds}s";
		}

		private static Color GetPercentColor(float percent)
		{
			return percent < 0.5f
				? Color.Lerp(Color.red, Color.yellow, percent / 0.5f)
				: Color.Lerp(Color.yellow, Color.green, (percent - 0.5f) / 0.5f);
		}

		private static Color GetPercentColorInverted(float percent)
		{
			return percent < 0.5f
				? Color.Lerp(Color.green, Color.yellow, percent / 0.5f)
				: Color.Lerp(Color.yellow, Color.red, (percent - 0.5f) / 0.5f);
		}

		private static string PaintText(string text, Color color)
		{
			string hex = ColorUtility.ToHtmlStringRGBA(color);
			return $"<color=#{hex}>{text}</color>";
		}

		internal static string PaintTextIfEnabled(string text, Color color, bool bold = false)
		{
			if (ConfigManager.EffectiveDetailedHoverInfoChoice != HoverInfoMode.ColoredText)
			{
				return bold ? $"<b>{text}</b>" : text;
			}

			string colored = PaintText(text, color);

			return bold
				? $"<b>{colored}</b>"
				: colored;
		}

		private static bool HasContainerAccess(Container container)
		{
			if (container == null || Player.m_localPlayer == null) return false;

			if (ContainerCheckAccessMethod == null)
			{
				log.Warn("Could not find Container.CheckAccess.");
				return false;
			}

			return (bool)ContainerCheckAccessMethod.Invoke(container, new object[] { Player.m_localPlayer.GetPlayerID() });
		}

		private static bool IsFrostFoundry(CookingStation station)
		{
			return station.m_useFuel &&
				!station.m_requireFire &&
				station.m_slots != null &&
				station.m_slots.Length == 1;
		}

		private static Func<TTarget, TResult> CreateGetter<TTarget, TResult>(MethodInfo method)
		{
			if (method == null) return null;

			try
			{
				Func<TTarget, TResult> getter = Delegate.CreateDelegate(typeof(Func<TTarget, TResult>), method, false) as Func<TTarget, TResult>;

				if (getter != null)
				{
					log.Info($"Created cached delegate for {method.DeclaringType.Name}.{method.Name}.");
					return getter;
				}

				log.Warn($"Could not create cached delegate for {method.DeclaringType.Name}.{method.Name}. Using reflection.");
			}
			catch (Exception ex)
			{
				log.Warn($"Failed to create cached delegate for {method.DeclaringType.Name}.{method.Name}: {ex.Message}. Using reflection.");
			}

			return null;
		}

		private static TResult InvokeGetter<TTarget, TResult>(TTarget target, Func<TTarget, TResult> getter, MethodInfo method)
		{
			return getter != null ? getter(target) : (TResult)method.Invoke(target, null);
		}

		private static string GetEggCreatureName(EggGrow egg)
		{
			GameObject prefab = egg.m_grownPrefab;

			if (prefab == null) return "Unknown";

			if (cachedEggPrefab != prefab)
			{
				cachedEggPrefab = prefab;
				cachedEggCharacter = prefab.GetComponent<Character>();
			}

			return (cachedEggCharacter != null ? cachedEggCharacter.m_name : null) ?? prefab.name ?? "Unknown";
		}
	}
}