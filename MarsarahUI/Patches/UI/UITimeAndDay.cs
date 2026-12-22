using HarmonyLib;
using MarsarahUI.Managers;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using static MarsarahUI.Managers.ConfigManager;

namespace MarsarahUI.Patches.UI
{
	internal class UITimeAndDay : UIController
	{
		private static readonly LogManager log = new LogManager("UI Time And Day", LogManager.LogLevel.Warning);

		public static string TimeString;
		public static int CurrentDay;

		private static Text UITimeText;
		private static Text UIDayText;

		private static readonly MethodInfo getCurrentDayMethod = AccessTools.Method(typeof(EnvMan), "GetCurrentDay");
		private static readonly Func<EnvMan, int> getCurrentDay = CreateCurrentDayGetter();

		private static TimeMode lastClockMode = TimeMode.Off;
		private static int lastClockHours = -1;
		private static int lastClockMinutes = -1;

		private static int lastFormattedDay = -1;
		private static string dayString;

		private static Func<EnvMan, int> CreateCurrentDayGetter()
		{
			if (getCurrentDayMethod == null)
			{
				log.Warn("Failed to locate EnvMan.GetCurrentDay.");
				return null;
			}

			try
			{
				return (Func<EnvMan, int>)Delegate.CreateDelegate(typeof(Func<EnvMan, int>), getCurrentDayMethod);
			}
			catch (Exception ex)
			{
				log.Warn($"Failed to create current day delegate. Falling back to reflection: {ex.Message}");
				return null;
			}
		}

		[HarmonyPatch(typeof(EnvMan), "Update")]
		private static class TimeAndDay_EnvManPatch
		{
			private static void Prefix(EnvMan __instance, ref float ___m_smoothDayFraction)
			{
				bool dayEnabled = ConfigManager.EffectiveShowCurrentDay;
				TimeMode timeMode = ConfigManager.EffectiveTimeChoice;
				bool timeEnabled = timeMode != TimeMode.Off;

				if (!dayEnabled && !timeEnabled) return;

				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;

				if (dayEnabled)
				{
					if (getCurrentDay != null)
					{
						CurrentDay = getCurrentDay(__instance);
					}
					else if (getCurrentDayMethod != null)
					{
						CurrentDay = (int)getCurrentDayMethod.Invoke(__instance, null);
					}
				}

				if (!timeEnabled) return;

				if (timeMode == TimeMode.DayPhases)
				{
					TimeString = GetStringFromFraction(___m_smoothDayFraction);
					lastClockMode = timeMode;

					return;
				}

				int hours = (int)(___m_smoothDayFraction * 24f);
				int minutes = (int)((___m_smoothDayFraction * 24f - hours) * 60f);

				if (lastClockMode == timeMode && lastClockHours == hours && lastClockMinutes == minutes && TimeString != null)
					return;

				lastClockMode = timeMode;
				lastClockHours = hours;
				lastClockMinutes = minutes;

				string minutesString = minutes < 10 ? "0" + minutes : minutes.ToString();

				if (timeMode == TimeMode.DigitalClock12Hour)
				{
					string period = hours >= 12 ? "PM" : "AM";
					int displayHours = hours % 12;

					if (displayHours == 0)
					{
						displayHours = 12;
					}

					TimeString = displayHours + ":" + minutesString + " " + period;
				}
				else
				{
					string hoursString = hours < 10 ? "0" + hours : hours.ToString();
					TimeString = hoursString + ":" + minutesString;
				}
			}

			private static string GetStringFromFraction(float dayFraction)
			{
				if (dayFraction < 0.20f) return "Night";
				if (dayFraction < 0.25f) return "Dawn";
				if (dayFraction < 0.33f) return "Morning";
				if (dayFraction < 0.50f) return "Day";
				if (dayFraction < 0.66f) return "Afternoon";
				if (dayFraction < 0.75f) return "Evening";
				if (dayFraction < 0.80f) return "Dusk";

				return "Night";
			}
		}

		[HarmonyPatch(typeof(Hud), "Awake")]
		private static class TimeAndDay_HUDAwakePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;

				if (ConfigManager.EffectiveTimeChoice != TimeMode.Off || ConfigManager.EffectiveShowCurrentDay)
				{
					CreateUI(__instance);
				}
			}
		}

		[HarmonyPatch(typeof(Hud), "Update")]
		private static class TimeAndDay_HUDUpdatePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;

				TimeMode timeMode = ConfigManager.EffectiveTimeChoice;
				bool timeEnabled = timeMode != TimeMode.Off;
				bool dayEnabled = ConfigManager.EffectiveShowCurrentDay;

				if (timeEnabled || dayEnabled)
				{
					CreateUI(__instance);

					bool showTimeAndDayUI = Game.m_noMap ? ShowUI : ShowUI && Minimap.instance != null && Minimap.instance.m_mapSmall != null && Minimap.instance.m_mapSmall.activeInHierarchy;

					bool showTime = showTimeAndDayUI && timeEnabled;
					bool showDay = showTimeAndDayUI && dayEnabled;

					if (UITimeText.enabled != showTime)
						UITimeText.enabled = showTime;

					if (UIDayText.enabled != showDay)
						UIDayText.enabled = showDay;

					if (showTimeAndDayUI)
					{
						Color timeColor = timeMode == TimeMode.DayPhases && ConfigManager.EffectiveColorDayPhases ? GetColorFromString(TimeString) : Color.white;

						if (UITimeText.color != timeColor)
							UITimeText.color = timeColor;

						if (UIDayText.color != Color.white)
							UIDayText.color = Color.white;

						if (UITimeText.text != TimeString)
							UITimeText.text = TimeString;

						if (lastFormattedDay != CurrentDay || dayString == null)
						{
							lastFormattedDay = CurrentDay;
							dayString = "Day " + CurrentDay;
						}

						if (UIDayText.text != dayString)
							UIDayText.text = dayString;
					}
				}
				else
				{
					if (UITimeText != null && UITimeText.enabled)
						UITimeText.enabled = false;

					if (UIDayText != null && UIDayText.enabled)
						UIDayText.enabled = false;
				}
			}

			private static Color GetColorFromString(string word)
			{
				if (word == "Night") return Color.red;
				if (word == "Dawn") return new Color(1f, 0.549019f, 0f);
				if (word == "Dusk") return new Color(1f, 0.549019f, 0f);
				if (word == "Morning") return Color.yellow;
				if (word == "Evening") return Color.yellow;
				if (word == "Day") return Color.green;
				if (word == "Afternoon") return Color.green;

				return Color.white;
			}
		}

		private static void CreateUI(Hud hud)
		{
			if (UITimeText != null && UIDayText != null) return;

			int UITextFontSize = 16;
			string UITextFontName = "AveriaSansLibre-Bold";
			Vector2 UITimeAreaSize = new Vector2(200f, 30f);

			GameObject UITimeArea = new GameObject("TimeArea");
			UITimeArea.layer = 5;
			UITimeArea.transform.SetParent(hud.m_rootObject.transform);

			RectTransform timeAreaTransform = UITimeArea.AddComponent<RectTransform>();
			timeAreaTransform.anchorMin = new Vector2(1f, 1f);
			timeAreaTransform.anchorMax = new Vector2(1f, 1f);
			timeAreaTransform.anchoredPosition = new Vector2(-140f, -25f);
			timeAreaTransform.sizeDelta = UITimeAreaSize;
			UITimeArea.transform.localScale = Vector3.one;

			UITimeAreaSize.x /= 2f;

			UITimeText = CreateTextObject("TimeText", UITimeArea, Color.white, UITextFontName, UITextFontSize, TextAnchor.MiddleRight, new Vector2(40f, 0f), UITimeAreaSize);
			UIDayText = CreateTextObject("DayText", UITimeArea, Color.white, UITextFontName, UITextFontSize, TextAnchor.MiddleLeft, new Vector2(-40f, 0f), UITimeAreaSize);

			UpdatePositions();
		}

		public static void UpdatePositions()
		{
			if (UITimeText == null || UIDayText == null) return;

			bool timeEnabled = ConfigManager.EffectiveTimeChoice != TimeMode.Off;
			bool dayEnabled = ConfigManager.EffectiveShowCurrentDay;

			RectTransform timeTransform = UITimeText.rectTransform;
			RectTransform dayTransform = UIDayText.rectTransform;

			Vector2 timePosition = timeTransform.anchoredPosition;
			Vector2 dayPosition = dayTransform.anchoredPosition;

			if (timeEnabled && dayEnabled)
			{
				timePosition.x = 40f;
				dayPosition.x = -40f;

				UITimeText.alignment = TextAnchor.MiddleRight;
				UIDayText.alignment = TextAnchor.MiddleLeft;
			}
			else
			{
				timePosition.x = 0f;
				dayPosition.x = 0f;

				UITimeText.alignment = TextAnchor.MiddleCenter;
				UIDayText.alignment = TextAnchor.MiddleCenter;
			}

			timeTransform.anchoredPosition = timePosition;
			dayTransform.anchoredPosition = dayPosition;
		}
	}
}