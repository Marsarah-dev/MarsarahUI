
using HarmonyLib;
using MarsarahUI.Managers;
using System;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using MarsarahUI.Patches.Logic;

namespace MarsarahUI.Patches.UI
{
	internal class UIAlternateBiomeNames
	{
		private static readonly LogManager log = new LogManager("UI Alternate Biome Names", LogManager.LogLevel.Warning);

		private static Minimap lastMinimap;
		private static TMP_Text lastBiomeText;

		private static BiomeSector lastSector;
		private static Heightmap.Biome lastBiome;
		private static bool hasBiomeData;

		private static readonly List<string> currentAlternateNames = new List<string>();
		private static string currentBaseBiome = string.Empty;

		internal static string CurrentAlternateSignature { get; private set; } = string.Empty;
		internal static bool HasAlternateBiomes => currentAlternateNames.Count > 0;

		private static bool hasMinimapLayout;
		private static bool hasAppliedOverride;
		private static string lastDisplayName = string.Empty;
		private static float lastTextWidth;
		private static float lastFontSize;
		private static TMP_FontAsset lastFont;
		private static ConfigManager.AlternateBiomeDisplayMode lastDisplayMode;

		[HarmonyPatch(typeof(Minimap), "UpdateBiome")]
		private static class AlternateBiome_MinimapPatch
		{
			private static void Postfix(Minimap __instance, Player player)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null || player == null || WorldGenerator.instance == null) return;

				TMP_Text biomeText = __instance.m_biomeNameSmall;
				if (biomeText == null) return;

				if (lastMinimap != __instance || lastBiomeText != biomeText)
				{
					ResetCache();

					lastMinimap = __instance;
					lastBiomeText = biomeText;
				}

				ConfigManager.AlternateBiomeDisplayMode mode = ConfigManager.EffectiveAlternateBiomeDisplayMode;

				if (mode == ConfigManager.AlternateBiomeDisplayMode.Off)
				{
					if (hasBiomeData || hasAppliedOverride)
					{
						RestoreVanillaText(player, biomeText);
						ClearBiomeData();
					}

					return;
				}

				Heightmap.Biome biome = player.GetCurrentBiome();
				BiomeSector sector = WorldGenerator.instance.GetBiomeSector(player.transform.position, true);

				if (!hasBiomeData || lastSector != sector || lastBiome != biome)
				{
					UpdateBiomeData(sector, biome);
				}

				// Smart Biome still needs the cached data, but the
				// hidden minimap text does not need layout calculations.
				if (!biomeText.isActiveAndEnabled) return;

				UpdateMinimapText(biomeText, mode);
			}
		}

		[HarmonyPatch(typeof(Minimap), "OnDestroy")]
		private static class AlternateBiome_MinimapDestroyPatch
		{
			private static void Postfix(Minimap __instance)
			{
				if (ReferenceEquals(lastMinimap, __instance))
				{
					ResetCache();
				}
			}
		}

		private static void UpdateBiomeData(BiomeSector sector, Heightmap.Biome biome)
		{
			string biomeName = biome.ToString();
			string baseBiome = GetBiomeDisplayName(biomeName);

			List<string> alternateNames = new List<string>();

			if (sector != null && sector.AltBiomes != null)
			{
				foreach (AltBiome alternate in sector.AltBiomes)
				{
					if (alternate == null || string.IsNullOrWhiteSpace(alternate.m_name)) continue;

					string shortName = GetShortAlternateName(alternate.m_name.Trim(), baseBiome);

					if (!alternateNames.Contains(shortName))
					{
						alternateNames.Add(shortName);
					}
				}
			}

			// Preserve the same priority ordering used by portal transition images.
			alternateNames = alternateNames.OrderBy(name => BiomePriority.GetAlternatePriority(biomeName, name)).ToList();

			string signature = baseBiome + "|" + string.Join("|", alternateNames);

			if (CurrentAlternateSignature != signature)
			{
				currentAlternateNames.Clear();
				currentAlternateNames.AddRange(alternateNames);

				currentBaseBiome = baseBiome;
				CurrentAlternateSignature = signature;

				hasMinimapLayout = false;

				log.Info($"Alternate biome data updated: {signature}.");
			}

			lastSector = sector;
			lastBiome = biome;
			hasBiomeData = true;
		}

		private static void UpdateMinimapText(TMP_Text biomeText, ConfigManager.AlternateBiomeDisplayMode mode)
		{
			float width = biomeText.rectTransform.rect.width;
			float fontSize = biomeText.fontSize;
			TMP_FontAsset font = biomeText.font;

			if (!hasMinimapLayout ||
				lastDisplayMode != mode ||
				lastTextWidth != width ||
				lastFontSize != fontSize ||
				lastFont != font)
			{
				bool oneRow = mode == ConfigManager.AlternateBiomeDisplayMode.OneRow;
				string referenceText = oneRow ? "Mg" : "Mg\nMg";
				float maximumHeight = biomeText.GetPreferredValues(referenceText, width, 10000f).y;

				lastDisplayName = GetLimitedDisplayName(currentBaseBiome, currentAlternateNames, candidate =>
				{
					if (oneRow && biomeText.GetPreferredValues(candidate, 10000f, 10000f).x > width + 0.5f)
						return false;

					return biomeText.GetPreferredValues(candidate, width, 10000f).y <= maximumHeight + 0.5f;
				});

				lastDisplayMode = mode;
				lastTextWidth = width;
				lastFontSize = fontSize;
				lastFont = font;

				hasMinimapLayout = true;

				log.Info($"Minimap biome text layout updated: {lastDisplayName}.");
			}

			// Vanilla may overwrite the text when its biome sector changes.
			if (biomeText.text != lastDisplayName)
			{
				biomeText.text = lastDisplayName;
			}

			hasAppliedOverride = true;
		}

		private static void RestoreVanillaText(Player player, TMP_Text biomeText)
		{
			if (!hasAppliedOverride) return;

			if (player != null && biomeText != null && biomeText.text == lastDisplayName)
			{
				biomeText.text = player.GetCurrentBiomeData().GetName();

				log.Info("Restored original vanilla biome text.");
			}

			hasAppliedOverride = false;
		}

		private static void ClearBiomeData()
		{
			currentAlternateNames.Clear();
			currentBaseBiome = string.Empty;
			CurrentAlternateSignature = string.Empty;

			lastSector = null;
			hasBiomeData = false;
			hasMinimapLayout = false;
		}

		private static void ResetCache()
		{
			ClearBiomeData();

			lastMinimap = null;
			lastBiomeText = null;
			lastFont = null;
			lastDisplayName = string.Empty;

			hasAppliedOverride = false;
		}

		private static string GetBiomeDisplayName(string biome)
		{
			switch (biome)
			{
				case "BlackForest": return "Black Forest";
				case "AshLands": return "Ashlands";
				case "DeepNorth": return "Deep North";
				default: return biome ?? string.Empty;
			}
		}

		private static string GetShortAlternateName(string name, string biome)
		{
			string suffix = " " + biome;

			if (name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
				return name.Substring(0, name.Length - suffix.Length).Trim();

			return name;
		}

		private static string GetLimitedDisplayName(string biome, List<string> alternates, Func<string, bool> fits)
		{
			if (alternates.Count == 0)
				return biome;

			if (alternates.Count == 1)
			{
				string fullName = alternates[0] + " " + biome;

				if (fits(fullName))
					return fullName;
			}
			else
			{
				for (int visible = alternates.Count; visible >= 1; visible--)
				{
					string candidate = biome + ": " + string.Join(", ", alternates.GetRange(0, visible));

					int hidden = alternates.Count - visible;

					if (hidden > 0)
						candidate += " +" + hidden;

					if (fits(candidate))
						return candidate;
				}
			}

			// Preserve the main biome and shorten the highest-priority alternate.
			string alternateName = alternates[0];
			string suffix = alternates.Count > 1 ? " +" + (alternates.Count - 1) : string.Empty;

			for (int length = alternateName.Length - 1; length >= 3; length--)
			{
				string shortenedName = alternateName.Substring(0, length).TrimEnd() + "…";
				string candidate = biome + ": " + shortenedName + suffix;

				if (fits(candidate))
					return candidate;
			}

			// Preserve the main biome and summarize all alternate biomes.
			string compactName = biome + " +" + alternates.Count;

			if (fits(compactName))
				return compactName;

			return biome;
		}

		internal static string GetSmartBiomeDisplayName(Func<string, bool> fits)
		{
			if (currentAlternateNames.Count == 0)
				return string.Empty;

			return GetLimitedDisplayName(currentBaseBiome, currentAlternateNames, fits);
		}

		internal static void RefreshFromConfig()
		{
			hasMinimapLayout = false;

			if (ConfigManager.EffectiveAlternateBiomeDisplayMode == ConfigManager.AlternateBiomeDisplayMode.Off)
			{
				if (lastMinimap == Minimap.instance)
				{
					RestoreVanillaText(Player.m_localPlayer, lastBiomeText);
				}

				ClearBiomeData();
			}

			// For enabled modes, the invalidated layout is automatically recalculated on the next normal minimap update.
		}
	}
}
