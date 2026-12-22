using HarmonyLib;
using MarsarahUI.Managers;
using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace MarsarahUI.Patches.UI
{
	internal class UITamingProgress : UIController
	{
		private static readonly LogManager log = new LogManager("UI Taming Progress", LogManager.LogLevel.Warning);

		private static readonly FieldInfo hudsField;
		private static readonly Type hudDataType;
		private static readonly FieldInfo hudGuiField;
		private static readonly MethodInfo getTamenessMethod;

		private static EnemyHud lastEnemyHud;
		private static IDictionary cachedHuds;
		private static bool wasEnabled;

		private static TMP_FontAsset tamingFont;
		private static Material tamingFontMaterial;

		private class TamingData
		{
			public GameObject Gui;
			public Tameable Tameable;
			public TextMeshProUGUI Text;
			public int LastProgress = -1;
		}

		private static ConditionalWeakTable<object, TamingData> tamingCache = new ConditionalWeakTable<object, TamingData>();

		static UITamingProgress()
		{
			hudsField = typeof(EnemyHud).GetField("m_huds", BindingFlags.NonPublic | BindingFlags.Instance);
			hudDataType = typeof(EnemyHud).GetNestedType("HudData", BindingFlags.NonPublic);

			if (hudsField == null || hudDataType == null)
			{
				log.Error("Failed to locate EnemyHud.m_huds or nested type HudData via reflection.");
				return;
			}

			hudGuiField = hudDataType.GetField("m_gui", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			getTamenessMethod = typeof(Tameable).GetMethod("GetTameness", BindingFlags.NonPublic | BindingFlags.Instance);

			if (hudGuiField == null || getTamenessMethod == null)
			{
				log.Error("Failed to locate one or more fields or methods required for taming progress.");
			}
		}

		[HarmonyPatch(typeof(EnemyHud), "LateUpdate")]
		private static class EnemyHud_LateUpdate_Patch
		{
			private static void Postfix(EnemyHud __instance)
			{
				if (lastEnemyHud != __instance)
				{
					lastEnemyHud = __instance;
					cachedHuds = hudsField?.GetValue(__instance) as IDictionary;
					tamingCache = new ConditionalWeakTable<object, TamingData>();
					wasEnabled = false;
				}

				bool enabled = ConfigManager.EffectiveShowTamingProgress && ShowUI;

				if (!enabled)
				{
					if (wasEnabled)
					{
						HideAllTamingTexts();
						wasEnabled = false;
					}

					return;
				}

				if (!wasEnabled)
				{
					wasEnabled = true;
					log.Info("Taming progress UI enabled.");
				}

				if (cachedHuds == null || hudGuiField == null || getTamenessMethod == null) return;

				foreach (DictionaryEntry entry in cachedHuds)
				{
					object hudData = entry.Value;
					Character character = entry.Key as Character;

					if (hudData == null || character == null) continue;

					TamingData data = GetTamingData(hudData, character);

					if (data == null || data.Tameable == null || data.Gui == null) continue;

					UpdateTamingText(character, data);
				}
			}
		}

		[HarmonyPatch(typeof(EnemyHud), "OnDestroy")]
		private static class EnemyHud_OnDestroy_Patch
		{
			private static void Postfix(EnemyHud __instance)
			{
				if (!ReferenceEquals(lastEnemyHud, __instance)) return;

				tamingCache = new ConditionalWeakTable<object, TamingData>();

				lastEnemyHud = null;
				cachedHuds = null;
				wasEnabled = false;

				if (tamingFontMaterial != null)
				{
					UnityEngine.Object.Destroy(tamingFontMaterial);
				}

				tamingFontMaterial = null;
				tamingFont = null;

				log.Info("Cleared taming progress cache.");
			}
		}

		private static TamingData GetTamingData(object hudData, Character character)
		{
			if (tamingCache.TryGetValue(hudData, out TamingData cachedData))
			{
				return cachedData;
			}

			TamingData data = new TamingData();

			if (character.TryGetComponent(out Tameable tameable))
			{
				data.Tameable = tameable;
				data.Gui = hudGuiField.GetValue(hudData) as GameObject;
			}

			tamingCache.Add(hudData, data);

			return data;
		}

		private static void UpdateTamingText(Character character, TamingData data)
		{
			if (character.IsDead() || data.Tameable.IsTamed())
			{
				HideTamingText(data);
				return;
			}

			if (!data.Gui.activeInHierarchy) return;

			int tamingProgress = (int)getTamenessMethod.Invoke(data.Tameable, null);

			if (tamingProgress == 0)
			{
				HideTamingText(data);
				return;
			}

			if (data.Text == null)
			{
				RectTransform healthTransform = data.Gui.transform.Find("Health") as RectTransform;

				if (healthTransform == null) return;

				data.Text = CreateTamingText(healthTransform.gameObject);
				data.LastProgress = -1;
			}

			if (data.LastProgress != tamingProgress)
			{
				data.Text.text = $"Taming: {tamingProgress}%";
				data.LastProgress = tamingProgress;
			}

			string status = data.Tameable.GetStatusString();

			Color textColor = status switch
			{
				"$hud_tamehungry" => new Color(1f, 0.549f, 0f),
				"$hud_tamefrightened" => Color.red,
				_ => Color.cyan
			};

			if (data.Text.color != textColor)
			{
				data.Text.color = textColor;
			}

			if (!data.Text.gameObject.activeSelf)
			{
				data.Text.gameObject.SetActive(true);
			}
		}

		private static TextMeshProUGUI CreateTamingText(GameObject parent)
		{
			EnsureTamingTextResources();

			GameObject textObject = new GameObject("TamingText");
			textObject.layer = 5;
			textObject.SetActive(false);
			textObject.transform.SetParent(parent.transform, false);

			RectTransform rectTransform = textObject.AddComponent<RectTransform>();
			rectTransform.sizeDelta = new Vector2(100f, 14f);
			rectTransform.localScale = Vector3.one;
			rectTransform.anchorMin = new Vector2(1f, 0f);
			rectTransform.anchorMax = new Vector2(1f, 0f);
			rectTransform.pivot = new Vector2(1f, 0f);
			rectTransform.anchoredPosition = new Vector2(-3f, -14f);

			TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
			text.color = Color.white;
			text.fontSize = 11;
			text.alignment = TextAlignmentOptions.BottomRight;
			text.text = "";
			text.raycastTarget = false;

			if (tamingFont != null)
			{
				text.font = tamingFont;
			}

			if (tamingFontMaterial != null)
			{
				text.fontSharedMaterial = tamingFontMaterial;
			}

			return text;
		}

		private static void EnsureTamingTextResources()
		{
			if (tamingFont == null)
			{
				tamingFont = VanillaAssetManager.GetTMPFont("Valheim-AveriaSansLibre");

				if (tamingFont == null)
				{
					log.Warn("Could not find Valheim-AveriaSansLibre TMP font.");
					return;
				}
			}

			if (tamingFontMaterial == null)
			{
				Material sourceMaterial = tamingFont.material;

				if (sourceMaterial == null)
				{
					log.Warn("Could not find material for Valheim-AveriaSansLibre TMP font.");
					return;
				}

				tamingFontMaterial = new Material(sourceMaterial);

				if (tamingFontMaterial.HasProperty(ShaderUtilities.ID_OutlineWidth) &&
					tamingFontMaterial.HasProperty(ShaderUtilities.ID_OutlineColor))
				{
					tamingFontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.125f);
					tamingFontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);
				}
			}
		}

		private static void HideTamingText(TamingData data)
		{
			if (data.Text != null && data.Text.gameObject.activeSelf)
			{
				data.Text.gameObject.SetActive(false);
			}
		}

		private static void HideAllTamingTexts()
		{
			if (cachedHuds == null) return;

			foreach (DictionaryEntry entry in cachedHuds)
			{
				object hudData = entry.Value;

				if (hudData == null || !tamingCache.TryGetValue(hudData, out TamingData data)) continue;

				HideTamingText(data);
			}

			log.Info("Taming progress UI hidden.");
		}
	}
}