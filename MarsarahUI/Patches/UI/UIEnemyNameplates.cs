using HarmonyLib;
using MarsarahUI.Managers;
using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using static MarsarahUI.Managers.ConfigManager;

namespace MarsarahUI.Patches.UI
{
	internal class UIEnemyNameplates : UIController
	{
		private static readonly LogManager log = new LogManager("UI Enemy Nameplates", LogManager.LogLevel.Warning);

		private const float BarHeight = 14f;
		private const float BarHeightBoss = 18f;

		private static EnemyHud lastEnemyHud;
		private static IDictionary cachedHuds;
		private static float defaultDistance = -1f;
		private static EnemyNameplateMode lastMode = EnemyNameplateMode.Off;

		private static readonly FieldInfo m_hudsField;
		private static readonly Type hudDataType;
		private static readonly FieldInfo hud_m_gui_Field;
		private static readonly FieldInfo hud_m_character_Field;
		private static readonly FieldInfo hud_m_healthFast_Field;
		private static readonly FieldInfo hud_m_healthSlow_Field;
		private static readonly FieldInfo hud_m_healthFastFriendly_Field;
		private static readonly FieldInfo hud_m_name_Field;
		private static readonly FieldInfo hud_m_alerted_Field;
		private static readonly FieldInfo hud_m_aware_Field;

		private static TMP_FontAsset hpFont;
		private static Material hpFontMaterial;

		private class NameplateData
		{
			public Character Character;
			public GameObject Gui;
			public RectTransform Health;

			public GuiBar FastBar;
			public GuiBar SlowBar;
			public GuiBar FriendlyBar;

			public TextMeshProUGUI Name;
			public RectTransform Alerted;
			public RectTransform Aware;

			public float OriginalHealthHeight;
			public float OriginalFastHeight;
			public float OriginalSlowHeight;
			public float OriginalFriendlyHeight;
			public Color OriginalNameColor;

			public TextMeshProUGUI HP;
			public TextMeshProUGUI HPPercent;

			public bool Modified;
			public bool HasTextMode;
			public EnemyNameplateMode LastTextMode;

			public int LastHealth = int.MinValue;
			public int LastMaxHealth = int.MinValue;
			public int LastPercent = int.MinValue;
		}

		private static ConditionalWeakTable<object, NameplateData> nameplateCache = new ConditionalWeakTable<object, NameplateData>();

		static UIEnemyNameplates()
		{
			m_hudsField = typeof(EnemyHud).GetField("m_huds", BindingFlags.NonPublic | BindingFlags.Instance);
			hudDataType = typeof(EnemyHud).GetNestedType("HudData", BindingFlags.NonPublic);

			if (m_hudsField == null || hudDataType == null)
			{
				log.Error("Failed to locate EnemyHud.m_huds or nested type HudData via reflection.");
				return;
			}

			hud_m_gui_Field = hudDataType.GetField("m_gui", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_character_Field = hudDataType.GetField("m_character", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_healthFast_Field = hudDataType.GetField("m_healthFast", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_healthSlow_Field = hudDataType.GetField("m_healthSlow", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_healthFastFriendly_Field = hudDataType.GetField("m_healthFastFriendly", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_name_Field = hudDataType.GetField("m_name", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_alerted_Field = hudDataType.GetField("m_alerted", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
			hud_m_aware_Field = hudDataType.GetField("m_aware", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

			if (hud_m_gui_Field == null ||
				hud_m_character_Field == null ||
				hud_m_healthFast_Field == null ||
				hud_m_healthSlow_Field == null ||
				hud_m_healthFastFriendly_Field == null ||
				hud_m_name_Field == null ||
				hud_m_alerted_Field == null ||
				hud_m_aware_Field == null)
			{
				log.Error("Failed to locate one or more EnemyHud.HudData fields required for enemy nameplates.");
			}
		}

		[HarmonyPatch(typeof(EnemyHud), "LateUpdate")]
		private static class EnemyHud_LateUpdate_Patch
		{
			private static void Prefix(EnemyHud __instance, out EnemyNameplateMode __state)
			{
				__state = ConfigManager.EffectiveEnemyNameplateChoice;

				if (lastEnemyHud != __instance)
				{
					lastEnemyHud = __instance;
					cachedHuds = m_hudsField?.GetValue(__instance) as IDictionary;

					nameplateCache = new ConditionalWeakTable<object, NameplateData>();

					defaultDistance = -1f;
					lastMode = EnemyNameplateMode.Off;
				}

				if (lastMode == __state) return;

				bool wasEnabled = lastMode != EnemyNameplateMode.Off;
				bool enabled = __state != EnemyNameplateMode.Off;

				if (!wasEnabled && enabled)
				{
					defaultDistance = __instance.m_maxShowDistance;
					ApplyDisplayDistance(__instance);
				}
				else if (wasEnabled && !enabled)
				{
					RestoreVanillaState(__instance);
				}

				lastMode = __state;

				log.Info($"Enemy nameplate mode updated: {__state}.");
			}

			private static void Postfix(EnemyNameplateMode __state)
			{
				if (__state == EnemyNameplateMode.Off || cachedHuds == null) return;

				foreach (DictionaryEntry entry in cachedHuds)
				{
					object hudData = entry.Value;
					if (hudData == null) continue;

					NameplateData data = GetNameplateData(hudData);

					if (data == null || data.Character == null || data.Gui == null) continue;
					if (!data.Gui.activeInHierarchy || data.Character.IsDead()) continue;

					ApplyBarSettings(data);
					UpdateHpText(data, __state);
					UpdateAlertAndName(data);
				}
			}
		}

		[HarmonyPatch(typeof(EnemyHud), "OnDestroy")]
		private static class EnemyHud_OnDestroy_Patch
		{
			private static void Postfix(EnemyHud __instance)
			{
				if (!ReferenceEquals(lastEnemyHud, __instance)) return;

				nameplateCache = new ConditionalWeakTable<object, NameplateData>();

				lastEnemyHud = null;
				cachedHuds = null;
				defaultDistance = -1f;
				lastMode = EnemyNameplateMode.Off;

				if (hpFontMaterial != null)
				{
					UnityEngine.Object.Destroy(hpFontMaterial);
				}

				hpFontMaterial = null;
				hpFont = null;

				log.Info("Cleared enemy nameplate cache.");
			}
		}

		private static NameplateData GetNameplateData(object hudData)
		{
			if (nameplateCache.TryGetValue(hudData, out NameplateData cachedData))
			{
				return cachedData;
			}

			GameObject guiObject = hud_m_gui_Field?.GetValue(hudData) as GameObject;
			Character character = hud_m_character_Field?.GetValue(hudData) as Character;

			if (guiObject == null || character == null) return null;

			NameplateData data = new NameplateData
			{
				Character = character,
				Gui = guiObject,
				Health = guiObject.transform.Find("Health") as RectTransform,

				FastBar = hud_m_healthFast_Field?.GetValue(hudData) as GuiBar,
				SlowBar = hud_m_healthSlow_Field?.GetValue(hudData) as GuiBar,
				FriendlyBar = hud_m_healthFastFriendly_Field?.GetValue(hudData) as GuiBar,

				Name = hud_m_name_Field?.GetValue(hudData) as TextMeshProUGUI,
				Alerted = hud_m_alerted_Field?.GetValue(hudData) as RectTransform,
				Aware = hud_m_aware_Field?.GetValue(hudData) as RectTransform
			};

			data.OriginalHealthHeight = GetHeight(data.Health);
			data.OriginalFastHeight = GetHeight(data.FastBar?.m_bar);
			data.OriginalSlowHeight = GetHeight(data.SlowBar?.m_bar);
			data.OriginalFriendlyHeight = GetHeight(data.FriendlyBar?.m_bar);

			data.OriginalNameColor = data.Name != null ? data.Name.color : Color.white;

			nameplateCache.Add(hudData, data);

			return data;
		}

		private static void ApplyDisplayDistance(EnemyHud enemyHud)
		{
			if (enemyHud == null || defaultDistance < 0f) return;

			float multiplier = ConfigManager.EffectiveEnemyNameplateDistance / 100f;
			float distance = defaultDistance * multiplier;

			if (enemyHud.m_maxShowDistance != distance)
			{
				enemyHud.m_maxShowDistance = distance;
			}

			log.Info($"Enemy nameplate distance updated: {distance:0.##}m ({ConfigManager.EffectiveEnemyNameplateDistance}%).");
		}

		internal static void RefreshDisplayDistance()
		{
			if (lastEnemyHud == null || lastMode == EnemyNameplateMode.Off) return;

			ApplyDisplayDistance(lastEnemyHud);
		}

		private static float GetHeight(RectTransform rect)
		{
			return rect != null ? rect.sizeDelta.y : -1f;
		}

		private static void SetHeight(RectTransform rect, float height)
		{
			if (rect == null || height < 0f) return;
			if (rect.sizeDelta.y == height) return;

			rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
		}

		private static void ApplyBarSettings(NameplateData data)
		{
			Character character = data.Character;

			bool isBoss = character.IsBoss();

			if (!data.Modified)
			{
				float targetHeight = isBoss ? BarHeightBoss : BarHeight;

				SetHeight(data.Health, targetHeight);
				SetHeight(data.FastBar?.m_bar, targetHeight);
				SetHeight(data.SlowBar?.m_bar, targetHeight);
				SetHeight(data.FriendlyBar?.m_bar, targetHeight);

				data.Modified = true;
			}

			if (isBoss)
			{
				data.FastBar?.SetColor(Color.magenta);
			}
			else if (character.IsTamed())
			{
				data.FastBar?.SetColor(Color.yellow);
				data.FriendlyBar?.SetColor(Color.yellow);
			}
			else if (character.IsPlayer())
			{
				Color color = character.IsPVPEnabled() ? Color.magenta : Color.green;

				data.FastBar?.SetColor(color);
				data.FriendlyBar?.SetColor(color);
			}
			else
			{
				data.FastBar?.SetColor(Color.red);
				data.FriendlyBar?.SetColor(Color.yellow);
			}
		}

		private static void UpdateHpText(NameplateData data, EnemyNameplateMode mode)
		{
			bool showHealth = mode == EnemyNameplateMode.BarsWithHealth || mode == EnemyNameplateMode.BarsWithBoth;
			bool showPercent = mode == EnemyNameplateMode.BarsWithPercent || mode == EnemyNameplateMode.BarsWithBoth;
			bool showBoth = mode == EnemyNameplateMode.BarsWithBoth;

			if (showHealth || showPercent)
			{
				if (data.Health == null) return;

				if (data.HP == null)
				{
					data.HP = CreateHpTextObject("HpText", data.Health.gameObject);
					data.HasTextMode = false;
				}

				if (data.HPPercent == null)
				{
					data.HPPercent = CreateHpTextObject("HpPercentText", data.Health.gameObject);
					data.HasTextMode = false;
				}
			}

			if (data.HP == null || data.HPPercent == null) return;

			if (!data.HasTextMode || data.LastTextMode != mode)
			{
				data.HP.gameObject.SetActive(showHealth);
				data.HPPercent.gameObject.SetActive(showPercent);

				if (showHealth || showPercent)
				{
					UpdateHpTextLayout(data, showBoth);
				}

				data.LastHealth = int.MinValue;
				data.LastMaxHealth = int.MinValue;
				data.LastPercent = int.MinValue;

				data.LastTextMode = mode;
				data.HasTextMode = true;
			}

			if (!showHealth && !showPercent) return;

			Character character = data.Character;

			float currentHealth = character.GetHealth();
			float maxHealth = character.GetMaxHealth();

			if (showHealth)
			{
				int health = Mathf.CeilToInt(currentHealth);
				int maximumHealth = Mathf.CeilToInt(maxHealth);

				if (data.LastHealth != health || data.LastMaxHealth != maximumHealth)
				{
					data.HP.text = $"{health} / {maximumHealth}";

					data.LastHealth = health;
					data.LastMaxHealth = maximumHealth;
				}
			}

			if (showPercent)
			{
				float healthFraction = Mathf.Clamp01(currentHealth / Math.Max(1f, maxHealth));
				int percent = Mathf.RoundToInt(healthFraction * 100f);

				if (data.LastPercent != percent)
				{
					data.HPPercent.text = $"{percent}%";

					data.LastPercent = percent;
				}
			}

			Color textColor = Color.white;

			if (character.IsTamed() || character.IsPlayer())
			{
				textColor = Color.black;
			}
			else
			{
				BaseAI characterAI = character.GetBaseAI();
				bool isEnemy = characterAI != null && Player.m_localPlayer != null && characterAI.IsEnemy(Player.m_localPlayer);

				if (!isEnemy)
				{
					textColor = Color.black;
				}
			}

			if (showHealth && data.HP.color != textColor)
			{
				data.HP.color = textColor;
			}

			if (showPercent && data.HPPercent.color != textColor)
			{
				data.HPPercent.color = textColor;
			}
		}

		private static void UpdateHpTextLayout(NameplateData hpTexts, bool showBoth)
		{
			RectTransform hpRect = hpTexts.HP.rectTransform;

			if (showBoth)
			{
				hpRect.anchorMin = hpRect.anchorMax = new Vector2(0f, 0.5f);
				hpRect.pivot = new Vector2(0f, 0.5f);
				hpRect.anchoredPosition = new Vector2(3f, 1f);
				hpTexts.HP.alignment = TextAlignmentOptions.Left;
			}
			else
			{
				hpRect.anchorMin = hpRect.anchorMax = new Vector2(0.5f, 0.5f);
				hpRect.pivot = new Vector2(0.5f, 0.5f);
				hpRect.anchoredPosition = new Vector2(0f, 1f);
				hpTexts.HP.alignment = TextAlignmentOptions.Center;
			}

			RectTransform percentRect = hpTexts.HPPercent.rectTransform;

			if (showBoth)
			{
				percentRect.anchorMin = percentRect.anchorMax = new Vector2(1f, 0.5f);
				percentRect.pivot = new Vector2(1f, 0.5f);
				percentRect.anchoredPosition = new Vector2(-3f, 1f);
				hpTexts.HPPercent.alignment = TextAlignmentOptions.Right;
			}
			else
			{
				percentRect.anchorMin = percentRect.anchorMax = new Vector2(0.5f, 0.5f);
				percentRect.pivot = new Vector2(0.5f, 0.5f);
				percentRect.anchoredPosition = new Vector2(0f, 1f);
				hpTexts.HPPercent.alignment = TextAlignmentOptions.Center;
			}
		}

		private static void UpdateAlertAndName(NameplateData data)
		{
			if (data.Alerted != null && data.Alerted.gameObject.activeSelf)
			{
				data.Alerted.gameObject.SetActive(false);
			}

			if (data.Aware != null && data.Aware.gameObject.activeSelf)
			{
				data.Aware.gameObject.SetActive(false);
			}

			if (data.Name == null) return;

			BaseAI ai = data.Character.GetBaseAI();

			bool isAlerted = ai?.IsAlerted() ?? false;
			bool hasTarget = ai?.HaveTarget() ?? false;

			Color nameColor = isAlerted ? Color.red : hasTarget ? Color.yellow : Color.white;

			if (data.Name.color != nameColor)
			{
				data.Name.color = nameColor;
			}
		}

		private static void RestoreVanillaState(EnemyHud enemyHud)
		{
			if (defaultDistance >= 0f)
			{
				enemyHud.m_maxShowDistance = defaultDistance;
			}

			if (cachedHuds == null) return;

			foreach (DictionaryEntry entry in cachedHuds)
			{
				object hudData = entry.Value;

				if (hudData == null || !nameplateCache.TryGetValue(hudData, out NameplateData data)) continue;
				if (data.Gui == null || !data.Modified) continue;

				SetHeight(data.Health, data.OriginalHealthHeight);
				SetHeight(data.FastBar?.m_bar, data.OriginalFastHeight);
				SetHeight(data.SlowBar?.m_bar, data.OriginalSlowHeight);
				SetHeight(data.FriendlyBar?.m_bar, data.OriginalFriendlyHeight);

				data.FastBar?.ResetColor();
				data.FriendlyBar?.ResetColor();

				if (data.Name != null)
				{
					data.Name.color = data.OriginalNameColor;
				}

				if (data.HP != null)
				{
					data.HP.gameObject.SetActive(false);
				}

				if (data.HPPercent != null)
				{
					data.HPPercent.gameObject.SetActive(false);
				}

				data.Modified = false;
				data.HasTextMode = false;
			}

			log.Info("Restored vanilla enemy nameplate state.");
		}

		private static TextMeshProUGUI CreateHpTextObject(string name, GameObject parent)
		{
			EnsureHpTextResources();

			GameObject textObject = new GameObject(name);
			textObject.layer = 5;
			textObject.transform.SetParent(parent.transform, false);

			RectTransform rectTransform = textObject.AddComponent<RectTransform>();
			rectTransform.anchoredPosition = Vector2.zero;
			rectTransform.sizeDelta = new Vector2(100f, 14f);
			rectTransform.localScale = Vector3.one;

			TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
			text.color = Color.white;
			text.font = hpFont;
			text.fontSize = 11;
			text.alignment = TextAlignmentOptions.Center;
			text.text = "";
			text.raycastTarget = false;

			if (hpFontMaterial != null)
			{
				text.fontSharedMaterial = hpFontMaterial;
			}

			return text;
		}

		private static void EnsureHpTextResources()
		{
			if (hpFont == null)
			{
				hpFont = VanillaAssetManager.GetTMPFont("Valheim-AveriaSansLibre");

				if (hpFont == null)
				{
					log.Warn("Could not find Valheim-AveriaSansLibre TMP font.");
					return;
				}
			}

			if (hpFontMaterial == null)
			{
				Material sourceMaterial = hpFont.material;

				if (sourceMaterial == null)
				{
					log.Warn("Could not find material for Valheim-AveriaSansLibre TMP font.");
					return;
				}

				hpFontMaterial = new Material(sourceMaterial);

				if (hpFontMaterial.HasProperty(ShaderUtilities.ID_OutlineWidth) &&
					hpFontMaterial.HasProperty(ShaderUtilities.ID_OutlineColor))
				{
					hpFontMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.125f);
					hpFontMaterial.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);
				}
			}
		}
	}
}