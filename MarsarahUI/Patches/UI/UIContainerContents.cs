using HarmonyLib;
using MarsarahUI.Managers;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using static MarsarahUI.Managers.ConfigManager;

namespace MarsarahUI.Patches.UI
{
	internal class UIContainerContents : UIController
	{
		private static readonly LogManager log = new LogManager("UI Container Contents", LogManager.LogLevel.Warning);

		private const int MaxDisplayedItems = 10;

		private const float IconSize = 32f;
		private const float IconSpacing = 3f;
		private const int CountFontSize = 12;
		private const int OthersFontSize = 11;

		private const int HorizontalColumns = 5;
		private const int VerticalRows = 5;

		private const float DefaultGridLeftOffset = -1f;
		private const float DefaultGridTopOffset = 20f;
		private const float OthersGap = 7f;

		private static GameObject containerContentsArea;
		private static RectTransform areaTransform;
		private static RectTransform hoverTransform;
		private static RectTransform othersTransform;

		private static readonly List<Image> itemIcons = new List<Image>();
		private static readonly List<Text> itemCounts = new List<Text>();
		private static Text othersText;

		private static bool updatingCrosshair;
		private static bool contentsRequested;
		private static ContainerContentsMode requestedIconMode = ContainerContentsMode.Off;

		private static Inventory cachedInventory;

		private static readonly List<ItemSnapshot> cachedSnapshot = new List<ItemSnapshot>();
		private static readonly List<ItemSnapshot> currentSnapshot = new List<ItemSnapshot>();

		private static readonly List<ContainerItemEntry> items = new List<ContainerItemEntry>();
		private static readonly Dictionary<string, int> itemLookup = new Dictionary<string, int>();
		private static readonly StringBuilder textBuilder = new StringBuilder();

		private static string cachedText;
		private static string cachedLanguage;
		private static HoverInfoMode cachedHoverMode = HoverInfoMode.Off;

		private static bool iconsDirty = true;

		private static ContainerContentsMode layoutMode = ContainerContentsMode.Off;
		private static Vector2 layoutOffset;
		private static float layoutScale = -1f;
		private static float layoutHoverWidth = -1f;

		private struct ItemSnapshot
		{
			public string Name;
			public int Count;
			public Sprite Icon;

			public ItemSnapshot(string name, int count, Sprite icon)
			{
				Name = name;
				Count = count;
				Icon = icon;
			}
		}

		private struct ContainerItemEntry
		{
			public string Name;
			public Sprite Icon;
			public int Count;

			public ContainerItemEntry(string name, Sprite icon, int count)
			{
				Name = name;
				Icon = icon;
				Count = count;
			}
		}

		[HarmonyPatch(typeof(Hud), "UpdateCrosshair")]
		private static class HudUpdateCrosshairPatch
		{
			private static void Prefix()
			{
				updatingCrosshair = true;
				contentsRequested = false;
				requestedIconMode = ContainerContentsMode.Off;
			}

			private static void Postfix()
			{
				updatingCrosshair = false;

				if (requestedIconMode == ContainerContentsMode.IconsHorizontal ||
					requestedIconMode == ContainerContentsMode.IconsVertical)
				{
					ShowIcons(requestedIconMode);
				}
				else
				{
					HideIcons();
				}

				if (!contentsRequested && cachedInventory != null)
				{
					ClearContentsCache();
				}
			}
		}

		[HarmonyPatch(typeof(Hud), "OnDestroy")]
		private static class HudDestroyPatch
		{
			private static void Postfix()
			{
				ClearContentsCache();

				containerContentsArea = null;
				areaTransform = null;
				hoverTransform = null;
				othersTransform = null;
				othersText = null;

				itemIcons.Clear();
				itemCounts.Clear();

				updatingCrosshair = false;
				contentsRequested = false;
				requestedIconMode = ContainerContentsMode.Off;

				layoutMode = ContainerContentsMode.Off;
				layoutOffset = Vector2.zero;
				layoutScale = -1f;
				layoutHoverWidth = -1f;

				log.Info("Cleared container contents UI and caches.");
			}
		}

		internal static string GetContainerInventoryList(Container container, Inventory inventory)
		{
			ContainerContentsMode mode = ConfigManager.EffectiveContainerContentsChoice;

			if (mode == ContainerContentsMode.Off || inventory == null) return "";
			if (CompatibilityManager.TweaksIsContainerSealed(container)) return "This chest is sealed.";

			bool iconMode = mode == ContainerContentsMode.IconsHorizontal || mode == ContainerContentsMode.IconsVertical;

			if (iconMode && !updatingCrosshair) return "";

			RefreshContainerContents(inventory, iconMode);

			if (updatingCrosshair)
			{
				contentsRequested = true;
			}

			if (items.Count == 0) return "";

			if (iconMode)
			{
				requestedIconMode = mode;
				return "";
			}

			if (mode != ContainerContentsMode.Text) return "";

			return GetCachedText();
		}

		private static void RefreshContainerContents(Inventory inventory, bool includeIcons)
		{
			currentSnapshot.Clear();

			foreach (ItemDrop.ItemData item in inventory.GetAllItems())
			{
				if (item?.m_shared == null || item.m_shared.m_name == null) continue;

				Sprite icon = includeIcons ? item.GetIcon() : null;

				currentSnapshot.Add(new ItemSnapshot(item.m_shared.m_name, item.m_stack, icon));
			}

			bool changed = !ReferenceEquals(cachedInventory, inventory) || cachedSnapshot.Count != currentSnapshot.Count;

			if (!changed)
			{
				for (int i = 0; i < currentSnapshot.Count; i++)
				{
					ItemSnapshot current = currentSnapshot[i];
					ItemSnapshot cached = cachedSnapshot[i];

					if (current.Name != cached.Name ||
						current.Count != cached.Count ||
						current.Icon != cached.Icon)
					{
						changed = true;
						break;
					}
				}
			}

			if (!changed) return;

			cachedInventory = inventory;

			cachedSnapshot.Clear();
			cachedSnapshot.AddRange(currentSnapshot);

			RebuildGroupedItems();

			cachedText = null;
			iconsDirty = true;
		}

		private static void RebuildGroupedItems()
		{
			items.Clear();
			itemLookup.Clear();

			foreach (ItemSnapshot item in cachedSnapshot)
			{
				if (itemLookup.TryGetValue(item.Name, out int index))
				{
					ContainerItemEntry entry = items[index];
					entry.Count += item.Count;
					items[index] = entry;
				}
				else
				{
					itemLookup.Add(item.Name, items.Count);
					items.Add(new ContainerItemEntry(item.Name, item.Icon, item.Count));
				}
			}
		}

		private static string GetCachedText()
		{
			string language = Localization.instance.GetSelectedLanguage();
			HoverInfoMode hoverMode = ConfigManager.EffectiveDetailedHoverInfoChoice;

			if (cachedText != null && cachedLanguage == language && cachedHoverMode == hoverMode)
			{
				return cachedText;
			}

			cachedLanguage = language;
			cachedHoverMode = hoverMode;

			textBuilder.Clear();

			int shown = Mathf.Min(items.Count, MaxDisplayedItems);
			int remaining = items.Count - shown;
			int maxCountLength = 2;

			for (int i = 0; i < shown; i++)
			{
				maxCountLength = Mathf.Max(maxCountLength, items[i].Count.ToString().Length);
			}

			if (remaining > 0)
			{
				maxCountLength = Mathf.Max(maxCountLength, $"+{remaining}".Length);
			}

			int namePosition = 25 + Mathf.Max(0, maxCountLength - 2) * 10;

			for (int i = 0; i < shown; i++)
			{
				ContainerItemEntry item = items[i];

				string localizedName = Localization.instance.Localize(item.Name);
				string countColored = UIDetailedHovers.PaintTextIfEnabled(item.Count.ToString(), Color.yellow);
				string nameColored = UIDetailedHovers.PaintTextIfEnabled(localizedName, Color.gray);

				textBuilder.AppendLine($"{countColored}<pos={namePosition}>{nameColored}");
			}

			if (remaining > 0)
			{
				string number = UIDetailedHovers.PaintTextIfEnabled($"+{remaining}", Color.yellow);
				string others = UIDetailedHovers.PaintTextIfEnabled("Others", Color.gray);

				textBuilder.AppendLine($"{number}<pos={namePosition}>{others}");
			}

			cachedText = textBuilder.ToString().TrimEnd();

			return cachedText;
		}

		private static void ShowIcons(ContainerContentsMode mode)
		{
			if (Hud.instance == null || Hud.instance.m_hoverName == null) return;

			EnsureIconUI();

			if (containerContentsArea == null) return;

			ConfigureIconLayout(mode);

			if (iconsDirty)
			{
				UpdateIcons();
				iconsDirty = false;
			}

			if (!containerContentsArea.activeSelf)
			{
				containerContentsArea.SetActive(true);
			}
		}

		private static void EnsureIconUI()
		{
			if (containerContentsArea != null) return;
			if (Hud.instance == null || Hud.instance.m_hoverName == null) return;

			hoverTransform = Hud.instance.m_hoverName.rectTransform;

			containerContentsArea = new GameObject("ContainerContentsArea");
			containerContentsArea.layer = 5;
			containerContentsArea.SetActive(false);
			containerContentsArea.transform.SetParent(hoverTransform, false);

			areaTransform = containerContentsArea.AddComponent<RectTransform>();
			areaTransform.anchorMin = new Vector2(0.5f, 0.5f);
			areaTransform.anchorMax = new Vector2(0.5f, 0.5f);
			areaTransform.pivot = new Vector2(0.5f, 1f);
			areaTransform.anchoredPosition = Vector2.zero;
			areaTransform.sizeDelta = Vector2.zero;

			itemIcons.Clear();
			itemCounts.Clear();

			for (int i = 0; i < MaxDisplayedItems; i++)
			{
				CreateIconSlot(i);
			}

			othersText = CreateTextObject("ContainerContentsOthers", containerContentsArea, Color.white, "AveriaSansLibre-Bold", OthersFontSize, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(220f, 25f));
			othersText.raycastTarget = false;

			othersTransform = othersText.rectTransform;
			othersTransform.anchorMin = new Vector2(0.5f, 1f);
			othersTransform.anchorMax = new Vector2(0.5f, 1f);
			othersTransform.pivot = new Vector2(0f, 1f);

			othersText.gameObject.SetActive(false);

			layoutMode = ContainerContentsMode.Off;
			iconsDirty = true;

			log.Info("Created container contents icon UI.");
		}

		private static void CreateIconSlot(int index)
		{
			Image icon = CreateUIImageObject($"ContainerItemIcon_{index}", containerContentsArea, Vector2.zero, new Vector2(IconSize, IconSize));

			RectTransform iconTransform = icon.rectTransform;
			iconTransform.anchorMin = new Vector2(0.5f, 1f);
			iconTransform.anchorMax = new Vector2(0.5f, 1f);
			iconTransform.pivot = new Vector2(0.5f, 1f);

			icon.preserveAspect = true;
			icon.raycastTarget = false;

			Text countText = CreateTextObject($"ContainerItemCount_{index}", icon.gameObject, Color.white, "AveriaSansLibre-Bold", CountFontSize, TextAnchor.LowerRight, Vector2.zero, new Vector2(IconSize, IconSize));

			RectTransform countTransform = countText.rectTransform;
			countTransform.anchorMin = Vector2.zero;
			countTransform.anchorMax = Vector2.one;
			countTransform.offsetMin = Vector2.zero;
			countTransform.offsetMax = Vector2.zero;

			countText.raycastTarget = false;

			itemIcons.Add(icon);
			itemCounts.Add(countText);

			icon.gameObject.SetActive(false);
		}

		private static void ConfigureIconLayout(ContainerContentsMode mode)
		{
			float scale = Mathf.Max(1, ConfigManager.ContainerContentsScale.Value) / 100f;
			float hoverWidth = hoverTransform != null ? hoverTransform.rect.width : 350f;
			Vector2 configuredOffset = ConfigManager.ContainerContentsOffset.Value;

			bool modeChanged = layoutMode != mode;

			if (!modeChanged &&
				layoutScale == scale &&
				layoutHoverWidth == hoverWidth &&
				layoutOffset == configuredOffset)
			{
				return;
			}

			layoutMode = mode;
			layoutScale = scale;
			layoutHoverWidth = hoverWidth;
			layoutOffset = configuredOffset;

			bool vertical = mode == ContainerContentsMode.IconsVertical;

			int columns = vertical ? 2 : HorizontalColumns;
			int rows = vertical ? VerticalRows : 2;

			float gridWidth = columns * IconSize + (columns - 1) * IconSpacing;
			float gridHeight = rows * IconSize + (rows - 1) * IconSpacing;

			float xPosition = -hoverWidth / 2f + gridWidth / 2f + DefaultGridLeftOffset + configuredOffset.x;
			float yPosition = DefaultGridTopOffset + configuredOffset.y;

			areaTransform.localScale = Vector3.one * scale;
			areaTransform.anchoredPosition = new Vector2(xPosition, yPosition);
			areaTransform.sizeDelta = new Vector2(gridWidth, gridHeight);

			othersTransform.anchoredPosition = new Vector2(-gridWidth / 2f, -(gridHeight + OthersGap));

			if (modeChanged)
			{
				PositionIcons(mode);
			}
		}

		private static void PositionIcons(ContainerContentsMode mode)
		{
			bool vertical = mode == ContainerContentsMode.IconsVertical;

			int columns = vertical ? 2 : HorizontalColumns;
			float gridWidth = columns * IconSize + (columns - 1) * IconSpacing;

			for (int i = 0; i < itemIcons.Count; i++)
			{
				int row;
				int column;

				if (vertical)
				{
					row = i % VerticalRows;
					column = i / VerticalRows;
				}
				else
				{
					row = i / HorizontalColumns;
					column = i % HorizontalColumns;
				}

				float x = -gridWidth / 2f + IconSize / 2f + column * (IconSize + IconSpacing);
				float y = -row * (IconSize + IconSpacing);

				itemIcons[i].rectTransform.anchoredPosition = new Vector2(x, y);
			}
		}

		private static void UpdateIcons()
		{
			int shown = Mathf.Min(items.Count, MaxDisplayedItems);

			for (int i = 0; i < MaxDisplayedItems; i++)
			{
				bool visible = i < shown;

				if (visible)
				{
					UpdateItemIcon(items[i], i);
				}
				else
				{
					itemIcons[i].sprite = null;
					itemCounts[i].text = "";
				}

				if (itemIcons[i].gameObject.activeSelf != visible)
				{
					itemIcons[i].gameObject.SetActive(visible);
				}
			}

			int remaining = items.Count - shown;
			bool showOthers = remaining > 0;

			if (showOthers)
			{
				string text = $"+{remaining} Others";

				if (othersText.text != text)
				{
					othersText.text = text;
				}
			}

			if (othersText.gameObject.activeSelf != showOthers)
			{
				othersText.gameObject.SetActive(showOthers);
			}
		}

		private static void UpdateItemIcon(ContainerItemEntry entry, int index)
		{
			if (entry.Icon == null)
			{
				log.Warn($"No icon found for container item '{entry.Name}'.");
				itemIcons[index].sprite = null;
				itemCounts[index].text = "";
				return;
			}

			if (itemIcons[index].sprite != entry.Icon)
			{
				itemIcons[index].sprite = entry.Icon;
			}

			string count = entry.Count > 1 ? entry.Count.ToString() : "";

			if (itemCounts[index].text != count)
			{
				itemCounts[index].text = count;
			}
		}

		private static void ClearContentsCache()
		{
			cachedInventory = null;

			cachedSnapshot.Clear();
			currentSnapshot.Clear();

			items.Clear();
			itemLookup.Clear();
			textBuilder.Clear();

			cachedText = null;
			cachedLanguage = null;
			cachedHoverMode = HoverInfoMode.Off;

			iconsDirty = true;
		}

		private static void HideIcons()
		{
			if (containerContentsArea != null && containerContentsArea.activeSelf)
			{
				containerContentsArea.SetActive(false);
			}
		}

		internal static void HideContainerContents()
		{
			HideIcons();
			ClearContentsCache();

			contentsRequested = false;
			requestedIconMode = ContainerContentsMode.Off;
		}
	}
}