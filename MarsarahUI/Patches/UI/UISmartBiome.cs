using HarmonyLib;
using MarsarahUI.Managers;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MarsarahUI.Patches.Logic;

namespace MarsarahUI.Patches.UI
{
	internal class UISmartBiome : UIController
	{
		private static readonly LogManager log = new LogManager("UI Smart Biome", LogManager.LogLevel.Warning);

		private static int playerArmorWeight;
		private static Heightmap.Biome currentBiomeType;
		private static string currentBiome;

		private static Text UIBiomeText;

		private const float ArmorUpdateInterval = 0.5f;
		private static float nextArmorUpdateTime;

		private const float BiomeTextWidth = 150f;
		private const float AlternateBiomeTextWidth = 185f;
		private const float BiomeTextHeight = 30f;

		private static float singleLinePreferredHeight;
		private static bool hasBiomeTextLayout;
		private static string lastDisplayedBiome;
		private static string lastAlternateSignature;
		private static ConfigManager.AlternateBiomeDisplayMode lastDisplayMode;

		[HarmonyPatch(typeof(Player), "Update")]
		private static class SmartBiome_PlayerPatch
		{
			private static void Prefix(Player __instance)
			{
				if (__instance != Player.m_localPlayer) return;
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (!ConfigManager.EffectiveShowSmartBiome || !ShowUI) return;
				if (Time.unscaledTime < nextArmorUpdateTime) return;

				nextArmorUpdateTime = Time.unscaledTime + ArmorUpdateInterval;

				playerArmorWeight = SmartBiomeLogic.GetEquippedArmorWeight(__instance);
			}
		}

		[HarmonyPatch(typeof(Minimap), "UpdateBiome")]
		private static class MoveBiomeMinimapText_Patch
		{
			private static void Prefix(TMP_Text ___m_biomeNameSmall, Player player)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (!ConfigManager.EffectiveShowSmartBiome)
				{
					if (___m_biomeNameSmall != null && !___m_biomeNameSmall.enabled)
					{
						___m_biomeNameSmall.enabled = true;
					}

					return;
				}

				if (___m_biomeNameSmall == null || player == null) return;

				___m_biomeNameSmall.enabled = !ShowUI;
			}
		}

		[HarmonyPatch(typeof(Hud), "Update")]
		private static class SmartBiome_HUDUpdatePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;

				if (!ConfigManager.EffectiveShowSmartBiome)
				{
					if (UIBiomeText != null)
					{
						UIBiomeText.enabled = false;
					}

					return;
				}

				CreateUI(__instance);

				bool minimapVisible =
					Minimap.instance != null &&
					Minimap.instance.m_mapSmall.activeInHierarchy;

				UIBiomeText.enabled = ShowUI && minimapVisible;

				if (!UIBiomeText.enabled) return;

				Player player = Player.m_localPlayer;
				if (player == null) return;

				Heightmap.Biome biome = player.GetCurrentBiome();

				if (currentBiome == null || currentBiomeType != biome)
				{
					currentBiomeType = biome;
					currentBiome = biome.ToString();
				}

				bool crownMode = player.InCrownMode();

				UIBiomeText.color = SmartBiomeLogic.GetBiomeColor(playerArmorWeight, currentBiome, crownMode);

				UpdateBiomeText();
			}
		}

		private static void CreateUI(Hud hud)
		{
			if (UIBiomeText != null) return;

			int UITextFontSize = 16;
			string UITextFontName = "AveriaSansLibre-Bold";
			Vector2 UIBiomeAreaSize = new Vector2(150f, 30f);

			GameObject UIBiomeArea = new GameObject("BiomeArea");
			UIBiomeArea.layer = 5;
			UIBiomeArea.transform.SetParent(hud.m_rootObject.transform);

			RectTransform biomeAreaTransform = UIBiomeArea.AddComponent<RectTransform>();
			biomeAreaTransform.anchorMin = new Vector2(1f, 1f);
			biomeAreaTransform.anchorMax = new Vector2(1f, 1f);
			biomeAreaTransform.anchoredPosition = new Vector2(-125f, -55f);
			biomeAreaTransform.sizeDelta = UIBiomeAreaSize;

			UIBiomeArea.transform.localScale = Vector3.one;

			UIBiomeText = CreateTextObject("BiomeText", UIBiomeArea, Color.white, UITextFontName, UITextFontSize, TextAnchor.MiddleRight, Vector2.zero, UIBiomeAreaSize);

			RectTransform textTransform = UIBiomeText.rectTransform;
			textTransform.anchorMin = Vector2.one;
			textTransform.anchorMax = Vector2.one;
			textTransform.pivot = Vector2.one;
			textTransform.anchoredPosition = Vector2.zero;

			UIBiomeText.text = "Meadows";
			singleLinePreferredHeight = UIBiomeText.preferredHeight;
			UIBiomeText.text = string.Empty;

			hasBiomeTextLayout = false;
		}

		private static void UpdateBiomeText()
		{
			if (UIBiomeText == null) return;

			ConfigManager.AlternateBiomeDisplayMode mode = ConfigManager.EffectiveAlternateBiomeDisplayMode;

			bool showAlternate = mode != ConfigManager.AlternateBiomeDisplayMode.Off && UIAlternateBiomeNames.HasAlternateBiomes;

			string alternateSignature = showAlternate ? UIAlternateBiomeNames.CurrentAlternateSignature : string.Empty;

			if (hasBiomeTextLayout && lastDisplayedBiome == currentBiome && lastDisplayMode == mode && lastAlternateSignature == alternateSignature)
			{
				return;
			}

			RectTransform textTransform = UIBiomeText.rectTransform;
			float width = showAlternate ? AlternateBiomeTextWidth : BiomeTextWidth;

			textTransform.sizeDelta = new Vector2(width, BiomeTextHeight);

			string displayName = GetBiomeDisplayName(currentBiome);

			if (showAlternate)
			{
				bool oneRow = mode == ConfigManager.AlternateBiomeDisplayMode.OneRow;

				UIBiomeText.text = oneRow ? "Mg" : "Mg\nMg";
				float maximumHeight = UIBiomeText.preferredHeight;

				displayName = UIAlternateBiomeNames.GetSmartBiomeDisplayName(candidate =>
				{
					UIBiomeText.text = candidate;

					if (oneRow && UIBiomeText.preferredWidth > width + 0.5f)
						return false;

					return UIBiomeText.preferredHeight <= maximumHeight + 0.5f;
				});
			}

			UIBiomeText.text = displayName;

			if (showAlternate)
			{
				float additionalHeight = Mathf.Max(0f, UIBiomeText.preferredHeight - singleLinePreferredHeight);
				textTransform.sizeDelta = new Vector2(width, BiomeTextHeight + additionalHeight);
			}

			lastDisplayedBiome = currentBiome;
			lastDisplayMode = mode;
			lastAlternateSignature = alternateSignature;
			hasBiomeTextLayout = true;

			log.Info($"Smart Biome text layout updated: {displayName}.");
		}

		private static string GetBiomeDisplayName(string biome)
		{
			switch (biome)
			{
				case "BlackForest":
					return "Black Forest";

				case "AshLands":
					return "Ashlands";

				case "DeepNorth":
					return "Deep North";

				default:
					return biome ?? "";
			}
		}
	}
}