using HarmonyLib;
using MarsarahUI.Managers;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ZNet;

namespace MarsarahUI.Patches.UI
{
	internal class UIOnlinePlayers : UIController
	{
		private static readonly LogManager log = new LogManager("UI Online Players", LogManager.LogLevel.Warning);

		private const int NumOnlinePlayerSlots = 21;
		private const float UIPartyPlayerTextDistanceV = -25f;

		private const bool ShowSoloForTesting = false;

		private static GameObject UIPartyArea;
		private static readonly List<Text> UIPlayerTexts = new List<Text>();

		private static bool wasEnabled;

		private static int lastFormattedPlayerCount = -1;
		private static string cachedHeaderText;

		[HarmonyPatch(typeof(Hud), "Update")]
		private static class OnlinePlayers_HUDUpdatePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;

				if (!ConfigManager.EffectiveShowOnlinePlayers)
				{
					if (wasEnabled)
					{
						if (UIPartyArea != null && UIPartyArea.activeSelf)
						{
							UIPartyArea.SetActive(false);
						}

						HidePlayerTexts();
						wasEnabled = false;

						log.Info("Online players UI hidden.");
					}

					return;
				}

				wasEnabled = true;

				CreateUI(__instance);

				if (Player.m_localPlayer == null || UIPartyArea == null) return;

				List<PlayerInfo> playerInfoList = ZNet.instance != null ? ZNet.instance.GetPlayerList() : null;
				int numPlayersTotal = playerInfoList != null ? playerInfoList.Count : 0;

				bool isUIHidden = Hud.IsUserHidden();
				bool isLoadScreenActive = IsLoadScreenActive(__instance);
				bool chatVisible = Chat.instance != null && Chat.instance.IsChatDialogWindowVisible();

				bool shouldShowArea =
					ShowUI &&
					!isUIHidden &&
					!isLoadScreenActive &&
					(numPlayersTotal > 1 || (ShowSoloForTesting && numPlayersTotal == 1));

				if (UIPartyArea.activeSelf != shouldShowArea)
				{
					UIPartyArea.SetActive(shouldShowArea);
				}

				if (!shouldShowArea)
				{
					HidePlayerTexts();
					return;
				}

				int numPlayersToFit = Mathf.Min(numPlayersTotal, NumOnlinePlayerSlots - 1);

				bool shouldShowHeader = !chatVisible;
				bool shouldShowPlayerList = ShowPlayerList && !chatVisible;

				UpdatePlayerText(UIPlayerTexts[0], GetCachedHeaderText(numPlayersTotal), Color.green, shouldShowHeader);

				for (int i = 1; i < NumOnlinePlayerSlots; i++)
				{
					Text playerText = UIPlayerTexts[i];

					if (i <= numPlayersToFit)
					{
						UpdatePlayerText(playerText, playerInfoList[i - 1].m_name, Color.white, shouldShowPlayerList);
					}
					else
					{
						if (playerText.enabled)
							playerText.enabled = false;

						if (playerText.text != string.Empty)
							playerText.text = string.Empty;
					}
				}
			}
		}

		private static string GetCachedHeaderText(int playerCount)
		{
			if (cachedHeaderText == null || lastFormattedPlayerCount != playerCount)
			{
				lastFormattedPlayerCount = playerCount;
				cachedHeaderText = $"Online: {playerCount}";
			}

			return cachedHeaderText;
		}

		private static void UpdatePlayerText(Text playerText, string value, Color color, bool visible)
		{
			if (playerText == null) return;

			if (playerText.enabled != visible)
				playerText.enabled = visible;

			if (playerText.color != color)
				playerText.color = color;

			if (playerText.text != value)
				playerText.text = value;
		}

		private static bool HasValidUI()
		{
			if (UIPartyArea == null || UIPlayerTexts.Count != NumOnlinePlayerSlots)
				return false;

			foreach (Text playerText in UIPlayerTexts)
			{
				if (playerText == null)
					return false;
			}

			return true;
		}

		private static void CreateUI(Hud hud)
		{
			if (HasValidUI()) return;

			int UITextFontSize = 16;
			string UITextFontName = "AveriaSansLibre-Bold";
			Vector2 UIPartyAreaSize = new Vector2(120f, 30f);

			UIPartyArea = new GameObject("PartyArea");
			UIPartyArea.SetActive(false);
			UIPartyArea.layer = 5;
			UIPartyArea.transform.SetParent(hud.m_rootObject.transform.parent, false);

			RectTransform partyAreaTransform = UIPartyArea.AddComponent<RectTransform>();
			partyAreaTransform.anchorMin = new Vector2(1f, 0f);
			partyAreaTransform.anchorMax = new Vector2(1f, 0f);
			partyAreaTransform.pivot = new Vector2(1f, 0f);
			partyAreaTransform.anchoredPosition = new Vector2(-20f, 70f);
			partyAreaTransform.sizeDelta = UIPartyAreaSize;

			UIPartyArea.transform.localScale = Vector3.one;

			UIPlayerTexts.Clear();

			for (int i = 0; i < NumOnlinePlayerSlots; i++)
			{
				Vector2 anchoredPosition = new Vector2(0f, -UIPartyPlayerTextDistanceV * i);

				Text playerText = CreateTextObject($"PartyText_{i}", UIPartyArea, Color.white, UITextFontName, UITextFontSize, TextAnchor.MiddleRight, anchoredPosition, UIPartyAreaSize);

				playerText.enabled = false;
				UIPlayerTexts.Add(playerText);
			}
		}

		private static void HidePlayerTexts()
		{
			foreach (Text playerText in UIPlayerTexts)
			{
				if (playerText != null && playerText.enabled)
				{
					playerText.enabled = false;
				}
			}
		}

		private static bool IsLoadScreenActive(Hud hud)
		{
			return Hud.instance && hud.m_loadingScreen && hud.m_loadingScreen.gameObject.activeSelf;
		}
	}
}