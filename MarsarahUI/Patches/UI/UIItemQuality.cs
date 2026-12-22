using HarmonyLib;
using MarsarahUI.Managers;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static MarsarahUI.Managers.ConfigManager;

namespace MarsarahUI.Patches.UI
{
	internal class UIItemQuality : UIController
	{
		private static readonly LogManager log = new LogManager("UI Item Quality", LogManager.LogLevel.Warning);

		private class OriginalStyle
		{
			public InventoryGrid Grid;
			public InventoryElement Element;
			public RectTransform Rect;
			public Outline Outline;
			public bool OutlineEnabled;

			public float FontSize;
			public Color Color;
			public TextAlignmentOptions Alignment;
			public Vector2 Pivot;
			public float LineSpacing;
			public Vector2 SizeDelta;
			public Vector2 AnchoredPosition;
			public TextWrappingModes WrappingMode;

			public int LastQuality;
		}

		private static readonly Dictionary<TMP_Text, OriginalStyle> originalStyles = new Dictionary<TMP_Text, OriginalStyle>();
		private static readonly Dictionary<int, string> symbolTexts = new Dictionary<int, string>();
		private static readonly List<TMP_Text> destroyedTexts = new List<TMP_Text>();

		private static readonly FieldInfo elementsField = AccessTools.Field(typeof(InventoryGrid), "m_elements");

		private static ItemQualityMode cachedSymbolMode = ItemQualityMode.Off;
		private static ItemQualitySymbol cachedSymbolChoice;

		private const float CleanupInterval = 2f;
		private const int MaxCachedQuality = 100;
		private static float nextCleanupTime;

		[HarmonyPatch(typeof(InventoryGrid), "UpdateGui")]
		private static class ItemQuality_Patch
		{
			private static void Postfix(InventoryGrid __instance, Inventory ___m_inventory, List<InventoryElement> ___m_elements)
			{
				ItemQualityMode mode = ConfigManager.EffectiveItemQualityIndicatorChoice;

				if (mode == ItemQualityMode.Off)
				{
					if (originalStyles.Count > 0)
					{
						RestoreAllVanillaStyles();
					}

					return;
				}

				CleanupDestroyedStyles();

				ItemQualitySymbol symbolChoice = ConfigManager.EffectiveItemQualitySymbolChoice;
				Color color = GetSymbolColor();

				PrepareSymbolCache(mode, symbolChoice);

				UpdateGrid(__instance, ___m_inventory, ___m_elements, mode, GetSymbol(symbolChoice), color);
			}
		}

		[HarmonyPatch(typeof(Hud), "OnDestroy")]
		private static class Hud_OnDestroy_Patch
		{
			private static void Postfix()
			{
				if (originalStyles.Count > 0)
				{
					RestoreAllVanillaStyles();
				}

				symbolTexts.Clear();
				destroyedTexts.Clear();

				cachedSymbolMode = ItemQualityMode.Off;
				nextCleanupTime = 0f;

				log.Info("Cleared item quality indicator caches.");
			}
		}

		public static void UpdateSymbols()
		{
			ItemQualityMode mode = ConfigManager.EffectiveItemQualityIndicatorChoice;

			if (mode == ItemQualityMode.Off)
			{
				RestoreAllVanillaStyles();
				return;
			}

			if (elementsField == null)
			{
				log.Error("Failed to locate inventory grid elements.");
				return;
			}

			CleanupDestroyedStyles();

			ItemQualitySymbol symbolChoice = ConfigManager.EffectiveItemQualitySymbolChoice;
			char symbol = GetSymbol(symbolChoice);
			Color color = GetSymbolColor();

			PrepareSymbolCache(mode, symbolChoice);

			foreach (InventoryGrid grid in Object.FindObjectsByType<InventoryGrid>(FindObjectsSortMode.None))
			{
				if (grid == null) continue;

				Inventory inventory = grid.GetInventory();
				List<InventoryElement> elements = elementsField.GetValue(grid) as List<InventoryElement>;

				UpdateGrid(grid, inventory, elements, mode, symbol, color);
			}
		}

		private static void UpdateGrid(InventoryGrid grid, Inventory inventory, List<InventoryElement> elements, ItemQualityMode mode, char symbol, Color color)
		{
			if (grid == null || inventory == null || elements == null) return;

			int width = inventory.GetWidth();
			bool vertical = mode == ItemQualityMode.Vertical;

			foreach (ItemDrop.ItemData item in inventory.GetAllItems())
			{
				if (item == null || item.m_shared == null || item.m_shared.m_maxQuality <= 1) continue;

				int index = item.m_gridPos.y * width + item.m_gridPos.x;
				if (index < 0 || index >= elements.Count) continue;

				InventoryElement element = elements[index];
				if (element == null || element.m_quality == null) continue;

				DrawSymbols(grid, element, item.m_quality, vertical, symbol, color);
			}
		}

		private static void DrawSymbols(InventoryGrid grid, InventoryElement element, int quality, bool vertical, char symbol, Color color)
		{
			TMP_Text textComponent = element.m_quality;

			if (!originalStyles.TryGetValue(textComponent, out OriginalStyle originalStyle))
			{
				RectTransform rect = textComponent.rectTransform;
				Outline outline = textComponent.GetComponent<Outline>();

				originalStyle = new OriginalStyle
				{
					Grid = grid,
					Element = element,
					Rect = rect,
					Outline = outline,
					OutlineEnabled = outline != null && outline.enabled,

					FontSize = textComponent.fontSize,
					Color = textComponent.color,
					Alignment = textComponent.alignment,
					Pivot = rect.pivot,
					LineSpacing = textComponent.lineSpacing,
					SizeDelta = rect.sizeDelta,
					AnchoredPosition = rect.anchoredPosition,
					WrappingMode = textComponent.textWrappingMode
				};

				originalStyles.Add(textComponent, originalStyle);
			}

			originalStyle.LastQuality = quality;

			string symbolText = GetSymbolText(quality, vertical, symbol);

			const float characterSize = 7f;
			const float baseWidth = characterSize * 2f;
			const float baseHeight = characterSize * 2f;

			TextAlignmentOptions alignment = vertical ? TextAlignmentOptions.TopRight : TextAlignmentOptions.MidlineRight;
			Vector2 pivot = vertical ? new Vector2(1f, 1f) : new Vector2(1f, 0.5f);
			float lineSpacing = vertical ? -4f : 0f;

			float width = vertical ? baseWidth : Mathf.Max(quality * characterSize, baseWidth);
			float height = vertical ? Mathf.Max(quality * characterSize, baseHeight) : baseHeight;

			Vector2 sizeDelta = new Vector2(width, height);
			Vector2 anchoredPosition = new Vector2(-2f, vertical ? 0f : -9f);

			RectTransform rectTransform = originalStyle.Rect;

			if (textComponent.text != symbolText)
				textComponent.text = symbolText;

			if (textComponent.color != color)
				textComponent.color = color;

			if (textComponent.fontSize != characterSize)
				textComponent.fontSize = characterSize;

			if (textComponent.textWrappingMode != TextWrappingModes.PreserveWhitespaceNoWrap)
				textComponent.textWrappingMode = TextWrappingModes.PreserveWhitespaceNoWrap;

			if (textComponent.alignment != alignment)
				textComponent.alignment = alignment;

			if (rectTransform.pivot != pivot)
				rectTransform.pivot = pivot;

			if (textComponent.lineSpacing != lineSpacing)
				textComponent.lineSpacing = lineSpacing;

			if (rectTransform.sizeDelta != sizeDelta)
				rectTransform.sizeDelta = sizeDelta;

			if (rectTransform.anchoredPosition != anchoredPosition)
				rectTransform.anchoredPosition = anchoredPosition;

			if (originalStyle.Outline != null && originalStyle.Outline.enabled)
				originalStyle.Outline.enabled = false;
		}

		private static void PrepareSymbolCache(ItemQualityMode mode, ItemQualitySymbol symbolChoice)
		{
			if (cachedSymbolMode == mode && cachedSymbolChoice == symbolChoice) return;

			symbolTexts.Clear();

			cachedSymbolMode = mode;
			cachedSymbolChoice = symbolChoice;
		}

		private static string GetSymbolText(int quality, bool vertical, char symbol)
		{
			if (symbolTexts.TryGetValue(quality, out string symbolText))
				return symbolText;

			if (quality >= 5)
			{
				symbolText = $"{quality}x {symbol}";
			}
			else
			{
				int count = Mathf.Max(0, quality);

				symbolText = vertical
					? string.Join("\n", new string(symbol, count).ToCharArray())
					: new string(symbol, count);
			}

			if (quality >= 0 && quality <= MaxCachedQuality)
			{
				symbolTexts[quality] = symbolText;
			}

			return symbolText;
		}

		private static char GetSymbol(ItemQualitySymbol symbolChoice)
		{
			return symbolChoice switch
			{
				ItemQualitySymbol.Star => '★',
				ItemQualitySymbol.Circle => '●',
				ItemQualitySymbol.Diamond => '◆',
				ItemQualitySymbol.EmptyDiamond => '◇',
				_ => '★'
			};
		}

		private static Color GetSymbolColor()
		{
			return ConfigManager.EffectiveItemQualityColorChoice switch
			{
				ItemQualityColor.White => Color.white,
				ItemQualityColor.Yellow => Color.yellow,
				ItemQualityColor.Green => Color.green,
				ItemQualityColor.Red => Color.red,
				ItemQualityColor.Blue => Color.blue,
				ItemQualityColor.Cyan => Color.cyan,
				_ => Color.yellow
			};
		}

		private static void CleanupDestroyedStyles()
		{
			if (Time.unscaledTime < nextCleanupTime) return;

			nextCleanupTime = Time.unscaledTime + CleanupInterval;

			destroyedTexts.Clear();

			foreach (KeyValuePair<TMP_Text, OriginalStyle> pair in originalStyles)
			{
				if (pair.Key == null || pair.Value.Rect == null)
				{
					destroyedTexts.Add(pair.Key);
				}
			}

			foreach (TMP_Text textComponent in destroyedTexts)
			{
				originalStyles.Remove(textComponent);
			}

			destroyedTexts.Clear();
		}

		private static string GetVanillaQualityText(OriginalStyle originalStyle)
		{
			if (originalStyle.Grid == null || originalStyle.Element == null)
				return originalStyle.LastQuality.ToString();

			Inventory inventory = originalStyle.Grid.GetInventory();

			if (inventory == null)
				return originalStyle.LastQuality.ToString();

			Vector2i position = originalStyle.Element.Position;
			ItemDrop.ItemData item = inventory.GetItemAt(position.x, position.y);

			if (item == null || item.m_shared == null || item.m_shared.m_maxQuality <= 1)
				return string.Empty;

			return item.m_quality.ToString();
		}

		private static void RestoreAllVanillaStyles()
		{
			if (originalStyles.Count == 0) return;

			foreach (KeyValuePair<TMP_Text, OriginalStyle> pair in originalStyles)
			{
				TMP_Text textComponent = pair.Key;
				OriginalStyle originalStyle = pair.Value;

				if (textComponent == null || originalStyle.Rect == null) continue;

				textComponent.text = GetVanillaQualityText(originalStyle);
				textComponent.fontSize = originalStyle.FontSize;
				textComponent.color = originalStyle.Color;
				textComponent.alignment = originalStyle.Alignment;
				textComponent.lineSpacing = originalStyle.LineSpacing;
				textComponent.textWrappingMode = originalStyle.WrappingMode;

				originalStyle.Rect.pivot = originalStyle.Pivot;
				originalStyle.Rect.sizeDelta = originalStyle.SizeDelta;
				originalStyle.Rect.anchoredPosition = originalStyle.AnchoredPosition;

				if (originalStyle.Outline != null)
				{
					originalStyle.Outline.enabled = originalStyle.OutlineEnabled;
				}
			}

			originalStyles.Clear();

			log.Info("Restored vanilla item quality indicators.");
		}
	}
}