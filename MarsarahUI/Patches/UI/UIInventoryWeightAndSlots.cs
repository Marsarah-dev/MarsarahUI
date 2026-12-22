using HarmonyLib;
using MarsarahUI.Managers;

namespace MarsarahUI.Patches.UI
{
	internal class UIInventoryWeightAndSlots
	{
		private static readonly LogManager log = new LogManager("UI Inventory", LogManager.LogLevel.Warning);

		internal static float CurrentWeight { get; private set; }
		internal static float MaxWeight { get; private set; }
		internal static float FreeSlots { get; private set; }
		internal static float SlotsUsedPercent { get; private set; }

		[HarmonyPatch(typeof(Player), "Update")]
		private static class InventoryWeightAndSlotsPlayerPatch
		{
			private static void Prefix(Player __instance)
			{
				if (__instance == null || __instance != Player.m_localPlayer) return;
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (!UIController.ShowUI) return;

				ConfigManager.InventoryDisplayMode mode = ConfigManager.EffectiveInventoryDisplayChoice;

				if (mode == ConfigManager.InventoryDisplayMode.Off) return;

				Inventory inventory = __instance.GetInventory();
				if (inventory == null) return;

				bool showWeight =
					mode == ConfigManager.InventoryDisplayMode.WeightAndFreeSlots ||
					mode == ConfigManager.InventoryDisplayMode.WeightOnly;

				bool showSlots =
					mode == ConfigManager.InventoryDisplayMode.WeightAndFreeSlots ||
					mode == ConfigManager.InventoryDisplayMode.FreeSlotsOnly;

				if (showWeight)
				{
					CurrentWeight = inventory.GetTotalWeight();
					MaxWeight = __instance.GetMaxCarryWeight();
				}

				if (showSlots)
				{
					FreeSlots = inventory.GetEmptySlots();
					SlotsUsedPercent = inventory.SlotsUsedPercentage();
				}
			}
		}
	}
}