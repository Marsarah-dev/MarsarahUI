using HarmonyLib;
using MarsarahUI.Managers;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace MarsarahUI.Patches.UI
{
	internal class UIItemDurability : UIController
	{
		private static readonly LogManager log = new LogManager("UI Item Durability", LogManager.LogLevel.Warning);

		private static readonly FieldInfo hotkeyItemsField;
		private static readonly FieldInfo hotkeyElementsField;
		private static readonly FieldInfo hotkeyDurabilityField;

		private static Sprite customSprite;
		private static bool spriteLookupAttempted;
		private static bool wasEnabled;

		private const float CacheCleanupInterval = 2f;
		private static float nextCacheCleanup;

		private class HotkeyData
		{
			public List<ItemDrop.ItemData> Items;
			public IList Elements;
		}

		private class HotkeyElementData
		{
			public GuiBar DurabilityBar;
		}

		private class DurabilityBarData
		{
			public Image Image;
			public Sprite OriginalSprite;
			public bool SpriteModified;
		}

		private static ConditionalWeakTable<HotkeyBar, HotkeyData> hotkeyCache = new ConditionalWeakTable<HotkeyBar, HotkeyData>();
		private static ConditionalWeakTable<object, HotkeyElementData> hotkeyElementCache = new ConditionalWeakTable<object, HotkeyElementData>();

		private static readonly Dictionary<GuiBar, DurabilityBarData> durabilityBarCache = new Dictionary<GuiBar, DurabilityBarData>();
		private static readonly List<GuiBar> destroyedBars = new List<GuiBar>();

		static UIItemDurability()
		{
			hotkeyItemsField = AccessTools.Field(typeof(HotkeyBar), "m_items");
			hotkeyElementsField = AccessTools.Field(typeof(HotkeyBar), "m_elements");

			var hotkeyElementType = typeof(HotkeyBar).GetNestedType("ElementData", BindingFlags.NonPublic);
			hotkeyDurabilityField = hotkeyElementType != null ? AccessTools.Field(hotkeyElementType, "m_durability") : null;

			if (hotkeyItemsField == null || hotkeyElementsField == null || hotkeyDurabilityField == null)
			{
				log.Error("Failed to locate one or more fields required for hotkey durability bars.");
			}
		}

		[HarmonyPatch(typeof(HotkeyBar), "UpdateIcons")]
		private static class ItemDurability_HotkeyBarPatch
		{
			private static void Prefix(out bool __state)
			{
				__state = BeginUpdate();
			}

			private static void Postfix(HotkeyBar __instance, Player player, bool __state)
			{
				if (!__state) return;
				if (!player || player.IsDead()) return;

				HotkeyData data = GetHotkeyData(__instance);

				if (data == null) return;

				foreach (ItemDrop.ItemData item in data.Items)
				{
					if (item?.m_shared == null || !item.m_shared.m_useDurability) continue;

					int index = item.m_gridPos.x;

					if (index < 0 || index >= data.Elements.Count) continue;

					object elementData = data.Elements[index];

					if (elementData == null) continue;

					GuiBar durabilityBar = GetHotkeyDurabilityBar(elementData);

					ApplyDurabilityStyle(durabilityBar, item);
				}
			}
		}

		[HarmonyPatch(typeof(InventoryGrid), "UpdateGui")]
		private static class ItemDurability_InventoryGridPatch
		{
			private static void Prefix(out bool __state)
			{
				__state = BeginUpdate();
			}

			private static void Postfix(Inventory ___m_inventory, List<InventoryElement> ___m_elements, bool __state)
			{
				if (!__state) return;
				if (___m_inventory == null || ___m_elements == null) return;

				int width = ___m_inventory.GetWidth();

				foreach (ItemDrop.ItemData item in ___m_inventory.GetAllItems())
				{
					if (item?.m_shared == null || !item.m_shared.m_useDurability) continue;

					int index = item.m_gridPos.y * width + item.m_gridPos.x;

					if (index < 0 || index >= ___m_elements.Count) continue;

					InventoryElement element = ___m_elements[index];

					if (element == null) continue;

					ApplyDurabilityStyle(element.m_durability, item);
				}
			}
		}

		[HarmonyPatch(typeof(Hud), "OnDestroy")]
		private static class ItemDurability_HudDestroyPatch
		{
			private static void Postfix()
			{
				RestoreOriginalStyles();

				hotkeyCache = new ConditionalWeakTable<HotkeyBar, HotkeyData>();
				hotkeyElementCache = new ConditionalWeakTable<object, HotkeyElementData>();

				customSprite = null;
				spriteLookupAttempted = false;
				wasEnabled = false;
				nextCacheCleanup = 0f;

				log.Info("Cleared item durability caches.");
			}
		}

		private static bool BeginUpdate()
		{
			bool enabled = ConfigManager.EffectiveColoredItemDurabilityBar;

			if (!enabled)
			{
				if (wasEnabled)
				{
					RestoreOriginalStyles();
					wasEnabled = false;
				}

				return false;
			}

			if (!wasEnabled)
			{
				wasEnabled = true;
				log.Info("Colored item durability bars enabled.");
			}

			PruneDestroyedBars();

			return true;
		}

		private static HotkeyData GetHotkeyData(HotkeyBar hotkeyBar)
		{
			if (hotkeyCache.TryGetValue(hotkeyBar, out HotkeyData cachedData))
			{
				return cachedData;
			}

			if (hotkeyItemsField == null || hotkeyElementsField == null) return null;

			HotkeyData data = new HotkeyData
			{
				Items = hotkeyItemsField.GetValue(hotkeyBar) as List<ItemDrop.ItemData>,
				Elements = hotkeyElementsField.GetValue(hotkeyBar) as IList
			};

			if (data.Items == null || data.Elements == null) return null;

			hotkeyCache.Add(hotkeyBar, data);

			return data;
		}

		private static GuiBar GetHotkeyDurabilityBar(object elementData)
		{
			if (hotkeyElementCache.TryGetValue(elementData, out HotkeyElementData cachedData))
			{
				return cachedData.DurabilityBar;
			}

			if (hotkeyDurabilityField == null) return null;

			HotkeyElementData data = new HotkeyElementData
			{
				DurabilityBar = hotkeyDurabilityField.GetValue(elementData) as GuiBar
			};

			hotkeyElementCache.Add(elementData, data);

			return data.DurabilityBar;
		}

		private static DurabilityBarData GetDurabilityBarData(GuiBar durabilityBar)
		{
			if (durabilityBarCache.TryGetValue(durabilityBar, out DurabilityBarData cachedData))
			{
				if (cachedData.Image != null)
				{
					return cachedData;
				}

				durabilityBarCache.Remove(durabilityBar);
			}

			if (durabilityBar.m_bar == null) return null;

			Image barImage = durabilityBar.m_bar.GetComponent<Image>();

			if (barImage == null) return null;

			DurabilityBarData data = new DurabilityBarData
			{
				Image = barImage,
				OriginalSprite = barImage.sprite
			};

			durabilityBarCache.Add(durabilityBar, data);

			return data;
		}

		private static void ApplyDurabilityStyle(GuiBar durabilityBar, ItemDrop.ItemData item)
		{
			if (durabilityBar == null || !durabilityBar.gameObject.activeInHierarchy) return;

			DurabilityBarData data = GetDurabilityBarData(durabilityBar);

			if (data == null) return;

			float durabilityPercent = item.GetDurabilityPercentage();

			durabilityBar.SetColor(GetDurabilityColor(durabilityPercent));

			Sprite sprite = GetCustomSprite();

			if (sprite != null && data.Image.sprite != sprite)
			{
				data.Image.sprite = sprite;
				data.SpriteModified = true;
			}

			if (durabilityPercent <= 0f)
			{
				Color color = data.Image.color;
				color.a = 0.5f + 0.5f * Mathf.Sin(Time.time * 10f);
				data.Image.color = color;
			}
		}

		private static Color GetDurabilityColor(float percent)
		{
			if (percent > 0.5f)
			{
				return Color.Lerp(Color.yellow, Color.green, (percent - 0.5f) * 2f);
			}

			return Color.Lerp(Color.red, Color.yellow, percent * 2f);
		}

		private static void PruneDestroyedBars()
		{
			if (Time.unscaledTime < nextCacheCleanup) return;

			nextCacheCleanup = Time.unscaledTime + CacheCleanupInterval;

			destroyedBars.Clear();

			foreach (KeyValuePair<GuiBar, DurabilityBarData> pair in durabilityBarCache)
			{
				if (pair.Key == null || pair.Value.Image == null)
				{
					destroyedBars.Add(pair.Key);
				}
			}

			foreach (GuiBar durabilityBar in destroyedBars)
			{
				durabilityBarCache.Remove(durabilityBar);
			}

			if (destroyedBars.Count > 0)
			{
				log.Info($"Removed {destroyedBars.Count} destroyed durability bars from cache.");
			}

			destroyedBars.Clear();
		}

		private static void RestoreOriginalStyles()
		{
			foreach (KeyValuePair<GuiBar, DurabilityBarData> pair in durabilityBarCache)
			{
				if (pair.Key == null || pair.Value.Image == null) continue;

				DurabilityBarData data = pair.Value;

				if (data.SpriteModified)
				{
					data.Image.sprite = data.OriginalSprite;
				}

				pair.Key.ResetColor();
			}

			durabilityBarCache.Clear();
			destroyedBars.Clear();

			log.Info("Restored vanilla durability bar styles.");
		}

		private static Sprite GetCustomSprite()
		{
			if (spriteLookupAttempted) return customSprite;

			spriteLookupAttempted = true;
			customSprite = VanillaAssetManager.GetSprite("bar_stagger");

			if (customSprite == null)
			{
				log.Warn("Could not find custom durability bar sprite.");
			}

			return customSprite;
		}
	}
}