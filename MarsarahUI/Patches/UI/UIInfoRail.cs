using HarmonyLib;
using MarsarahUI.Managers;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using MarsarahUI.Patches.Logic;

namespace MarsarahUI.Patches.UI
{
	internal class UIInfoRail : UIController
	{
		private static readonly LogManager log = new LogManager("UI Info Rail", LogManager.LogLevel.Warning);

		private static ConfigManager.InfoRailDisplayMode currentDisplayMode;
		private static ConfigManager.EnemyDetectorPosition currentEnemyDetectorPosition;

		internal enum ElementType
		{
			Weight,
			Slots,
			LesserEnemies,
			Enemies,
			ToughEnemies,
			Bosses,
			NeutralEnemies,
			Skill
		}

		private static readonly Dictionary<ElementType, RailSeparator> separators = new Dictionary<ElementType, RailSeparator>();

		private static readonly ElementType[] elementOrder =
		{
			ElementType.Weight,
			ElementType.Slots,
			ElementType.LesserEnemies,
			ElementType.Enemies,
			ElementType.ToughEnemies,
			ElementType.Bosses,
			ElementType.NeutralEnemies,
			ElementType.Skill
		};

		private class RailSeparator
		{
			internal GameObject Root;
			internal LayoutElement Layout;
			internal CanvasGroup CanvasGroup;
			internal RectTransform LineRect;
			internal Image LineImage;
			internal float Progress;
			internal bool TargetVisible;
			internal bool Animating;
			internal RectTransform EdgeRect;
			internal Image EdgeImage;
			internal RectTransform HighlightRect;
			internal Image HighlightImage;
		}

		// Weight and Slots
		private static Image weightBarFill;
		private static Text weightText;
		private static Image weightIcon;
		private static Text weightLabel;
		private static Text slotsText;
		private static Image slotsIcon;

		private static float lastFormattedWeight;
		private static float lastFormattedMaxWeight;
		private static string cachedWeightText;

		private static float lastFormattedFreeSlots;
		private static bool lastSlotsTextMode;
		private static Color lastSlotsValueColor;
		private static string cachedSlotsText;

		// Enemy Detector
		private static Text lesserEnemyText;
		private static Image lesserEnemyIcon;
		private static Text enemyText;
		private static Image enemyIcon;
		private static Text neutralEnemyText;
		private static Image neutralEnemyIcon;
		private static Text toughEnemyText;
		private static Image toughEnemyIcon;
		private static Text bossText;
		private static Image bossIcon;

		// Skill Progress
		private static Image skillIcon;
		private static Text skillText;

		// Rail Layout
		private const float WeightWidth = 136f;
		private const float WeightTextModeWidth = 162f;

		private static readonly Vector2 WeightBarIconModePosition = new Vector2(80f, 0f);
		private static readonly Vector2 WeightTextIconModePosition = new Vector2(15f, 0f);

		private const float SlotsWidth = 52f;
		private const float SlotsTextWidth = 70f;
		private const float CounterIconWidth = 52f;
		private const float SkillIconWidth = 100f;
		private const float SkillTextPadding = 16f;
		private const float LesserEnemyTextWidth = 72f;
		private const float EnemyTextWidth = 85f;
		private const float ToughEnemyTextWidth = 72f;
		private const float BossTextWidth = 65f;
		private const float NeutralEnemyTextWidth = 78f;

		private const float IconSize = 24f;
		private const float CounterIconX = -13f;
		private const float CounterTextX = 13f;

		private const float AnimationDuration = 0.2f;
		private const float SlideDistance = 8f;

		private static GameObject UIRail;
		private static RectTransform railRect;
		private static GameObject railBackground;
		private static GameObject railBorder;
		private static HorizontalLayoutGroup railLayoutGroup;
		private static RectTransform weightBarRect;

		private static GameObject UIEnemyRail;
		private static RectTransform enemyRailRect;
		private static GameObject enemyRailBackground;
		private static GameObject enemyRailBorder;
		private static HorizontalLayoutGroup enemyRailLayoutGroup;

		private static readonly Dictionary<ElementType, RailElement> elements = new Dictionary<ElementType, RailElement>();

		private class RailElement
		{
			internal GameObject Root;
			internal GameObject Content;
			internal RectTransform ContentRect;
			internal LayoutElement Layout;
			internal CanvasGroup CanvasGroup;
			internal float PreferredWidth;
			internal float Progress;
			internal bool TargetVisible;
			internal bool Animating;
		}

		[HarmonyPatch(typeof(Hud), "Awake")]
		private static class InfoRailHudAwakePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (__instance == null) return;
				if (!HasEnabledRailFeature()) return;

				CreateUI(__instance);
			}
		}

		[HarmonyPatch(typeof(Hud), "Update")]
		private static class InfoRailHudUpdatePatch
		{
			private static void Postfix(Hud __instance)
			{
				if (!HasEnabledRailFeature())
				{
					if (UIRail != null && UIRail.activeSelf)
					{
						UIRail.SetActive(false);
					}

					if (UIEnemyRail != null && UIEnemyRail.activeSelf)
					{
						UIEnemyRail.SetActive(false);
					}

					return;
				}

				if (UIRail == null)
				{
					CreateUI(__instance);
				}

				if (UIRail == null) return;

				if (!ShowUI)
				{
					if (UIRail.activeSelf)
					{
						UIRail.SetActive(false);
					}

					if (UIEnemyRail != null && UIEnemyRail.activeSelf)
					{
						UIEnemyRail.SetActive(false);
					}

					return;
				}

				UpdateInventoryElements();
				UpdateEnemyElements();
				UpdateSkillElements();
				UpdateDisplayMode();
				UpdateEnemyDetectorPosition();
				UpdateSeparatorTargets();
				UpdateAnimations();
				UpdateRailVisibility();
			}
		}
		private static Image CreateRailIcon(string objectName, GameObject parent, string iconName, Vector2 position)
		{
			Image icon = CreateUIImageObject(objectName, parent, position, new Vector2(IconSize, IconSize));
			icon.sprite = IconManager.LoadHudIcon(iconName);
			icon.preserveAspect = true;
			icon.color = Color.white;

			if (icon.sprite == null)
			{
				log.Warn($"Could not load HUD icon '{iconName}'.");
			}

			return icon;
		}

		private static Text CreateRailLabel(string objectName, GameObject parent, string label, Vector2 position, Vector2 size)
		{
			Text text = CreateTextObject(objectName, parent, UIStyleManager.Current.LabelTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, position, size);
			text.text = label;
			return text;
		}

		private static void CreateUI(Hud hud)
		{
			if (UIRail != null) return;

			UIStyleDefinition style = UIStyleManager.Current;

			// Info Rail
			UIRail = new GameObject("InfoRail");
			UIRail.layer = 5;
			UIRail.transform.SetParent(hud.m_healthPanel.transform, false);

			railRect = UIRail.AddComponent<RectTransform>();
			railRect.anchorMin = new Vector2(1f, 1f);
			railRect.anchorMax = new Vector2(1f, 1f);
			railRect.pivot = new Vector2(0f, 0.5f);
			railRect.sizeDelta = new Vector2(0f, style.RailHeight);

			ApplyInfoRailTransform();

			railBackground = CreateStyledBackground("RailBackground", UIRail, style.BackgroundType, style.BackgroundColor, style.VanillaBackgroundSprite, log);

			railBorder = CreateStyledBorder("RailBorder", UIRail, style.BorderType, style.BorderCapAsset, style.BorderColor, style.BorderCapSize, style.BorderOuterColor, style.BorderInnerColor, style.BorderOuterWidth, style.BorderInnerWidth, log);

			railLayoutGroup = UIRail.AddComponent<HorizontalLayoutGroup>();
			railLayoutGroup.padding = style.RailPadding;
			railLayoutGroup.spacing = 0f;
			railLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
			railLayoutGroup.childControlWidth = true;
			railLayoutGroup.childControlHeight = true;
			railLayoutGroup.childForceExpandWidth = false;
			railLayoutGroup.childForceExpandHeight = true;

			ContentSizeFitter sizeFitter = UIRail.AddComponent<ContentSizeFitter>();
			sizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			sizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

			// Enemy Rail
			UIEnemyRail = new GameObject("EnemyRail");
			UIEnemyRail.layer = 5;
			UIEnemyRail.transform.SetParent(hud.m_rootObject.transform, false);

			enemyRailRect = UIEnemyRail.AddComponent<RectTransform>();
			enemyRailRect.anchorMin = new Vector2(0.5f, 1f);
			enemyRailRect.anchorMax = new Vector2(0.5f, 1f);
			enemyRailRect.pivot = new Vector2(0.5f, 1f);
			enemyRailRect.sizeDelta = new Vector2(0f, style.RailHeight);

			ApplyEnemyRailTransform();

			enemyRailBackground = CreateStyledBackground("EnemyRailBackground", UIEnemyRail, style.BackgroundType, style.BackgroundColor, style.VanillaBackgroundSprite, log);

			enemyRailBorder = CreateStyledBorder("EnemyRailBorder", UIEnemyRail, style.BorderType, style.BorderCapAsset, style.BorderColor, style.BorderCapSize, style.BorderOuterColor, style.BorderInnerColor, style.BorderOuterWidth, style.BorderInnerWidth, log);

			enemyRailLayoutGroup = UIEnemyRail.AddComponent<HorizontalLayoutGroup>();
			enemyRailLayoutGroup.padding = style.RailPadding;
			enemyRailLayoutGroup.spacing = 0f;
			enemyRailLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
			enemyRailLayoutGroup.childControlWidth = true;
			enemyRailLayoutGroup.childControlHeight = true;
			enemyRailLayoutGroup.childForceExpandWidth = false;
			enemyRailLayoutGroup.childForceExpandHeight = true;

			ContentSizeFitter enemySizeFitter = UIEnemyRail.AddComponent<ContentSizeFitter>();
			enemySizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
			enemySizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;

			UIEnemyRail.SetActive(false);

			// Rail Elements
			CreateElement(ElementType.Weight, WeightWidth);
			CreateSeparator(ElementType.Weight);

			CreateElement(ElementType.Slots, SlotsWidth);
			CreateSeparator(ElementType.Slots);

			CreateElement(ElementType.LesserEnemies, CounterIconWidth);
			CreateSeparator(ElementType.LesserEnemies);

			CreateElement(ElementType.Enemies, CounterIconWidth);
			CreateSeparator(ElementType.Enemies);

			CreateElement(ElementType.ToughEnemies, CounterIconWidth);
			CreateSeparator(ElementType.ToughEnemies);

			CreateElement(ElementType.Bosses, CounterIconWidth);
			CreateSeparator(ElementType.Bosses);

			CreateElement(ElementType.NeutralEnemies, CounterIconWidth);
			CreateSeparator(ElementType.NeutralEnemies);

			CreateElement(ElementType.Skill, SkillIconWidth);

			CreateInventoryElements();
			CreateEnemyElements();
			CreateSkillElements();

			UIStyleManager.StyleChanged -= ApplyStyle;
			UIStyleManager.StyleChanged += ApplyStyle;

			ApplyStyle();
			ApplyDisplayMode();
			ApplyEnemyDetectorPosition();

			UIRail.SetActive(false);

			log.Info("Created information rail.");
		}

		internal static void ApplyInfoRailTransform()
		{
			if (railRect == null) return;

			float scale = ConfigManager.InfoRailScale.Value / 100f;

			railRect.anchoredPosition = ConfigManager.InfoRailPosition.Value;
			railRect.localScale = new Vector3(scale, scale, 1f);

			log.Info($"Applied information rail transform: position {ConfigManager.InfoRailPosition.Value}, scale {ConfigManager.InfoRailScale.Value}%.");
		}

		internal static void ApplyEnemyRailTransform()
		{
			if (enemyRailRect == null) return;

			float scale = ConfigManager.EnemyRailScale.Value / 100f;

			enemyRailRect.anchoredPosition = ConfigManager.EnemyRailPosition.Value;
			enemyRailRect.localScale = new Vector3(scale, scale, 1f);

			log.Info($"Applied enemy rail transform: position {ConfigManager.EnemyRailPosition.Value}, scale {ConfigManager.EnemyRailScale.Value}%.");
		}

		private static void CreateElement(ElementType type, float preferredWidth)
		{
			GameObject root = new GameObject($"{type}Element");
			root.layer = 5;
			root.transform.SetParent(UIRail.transform, false);

			RectTransform rootRect = root.AddComponent<RectTransform>();
			rootRect.localScale = Vector3.one;

			LayoutElement layout = root.AddComponent<LayoutElement>();
			layout.preferredWidth = 0f;
			layout.minWidth = 0f;
			layout.flexibleWidth = 0f;

			GameObject content = new GameObject("Content");
			content.layer = 5;
			content.transform.SetParent(root.transform, false);

			RectTransform contentRect = content.AddComponent<RectTransform>();
			contentRect.anchorMin = Vector2.zero;
			contentRect.anchorMax = Vector2.one;
			contentRect.offsetMin = Vector2.zero;
			contentRect.offsetMax = Vector2.zero;
			contentRect.localScale = Vector3.one;

			CanvasGroup canvasGroup = content.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;

			elements[type] = new RailElement
			{
				Root = root,
				Content = content,
				ContentRect = contentRect,
				Layout = layout,
				CanvasGroup = canvasGroup,
				PreferredWidth = preferredWidth,
				Progress = 0f,
				TargetVisible = false,
				Animating = false
			};

			root.SetActive(false);
		}

		private static void CreateSeparator(ElementType afterElement)
		{
			UIStyleDefinition style = UIStyleManager.Current;

			GameObject root = new GameObject($"{afterElement}Separator");
			root.layer = 5;
			root.transform.SetParent(UIRail.transform, false);

			RectTransform rootRect = root.AddComponent<RectTransform>();
			rootRect.localScale = Vector3.one;

			LayoutElement layout = root.AddComponent<LayoutElement>();
			layout.preferredWidth = 0f;
			layout.minWidth = 0f;
			layout.flexibleWidth = 0f;

			CanvasGroup canvasGroup = root.AddComponent<CanvasGroup>();
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;

			GameObject edgeObject = new GameObject("Edge");
			edgeObject.layer = 5;
			edgeObject.transform.SetParent(root.transform, false);

			RectTransform edgeRect = edgeObject.AddComponent<RectTransform>();
			edgeRect.anchorMin = new Vector2(0.5f, 0.5f);
			edgeRect.anchorMax = new Vector2(0.5f, 0.5f);
			edgeRect.pivot = new Vector2(0.5f, 0.5f);
			edgeRect.anchoredPosition = Vector2.zero;
			edgeRect.sizeDelta = new Vector2(style.SeparatorEdgeWidth, style.SeparatorHeight);

			Image edgeImage = edgeObject.AddComponent<Image>();
			edgeImage.color = style.SeparatorEdgeColor;
			edgeImage.raycastTarget = false;

			edgeObject.SetActive(style.UseSeparatorEdge);

			GameObject lineObject = new GameObject("Line");
			lineObject.layer = 5;
			lineObject.transform.SetParent(root.transform, false);

			RectTransform lineRect = lineObject.AddComponent<RectTransform>();
			lineRect.anchorMin = new Vector2(0.5f, 0.5f);
			lineRect.anchorMax = new Vector2(0.5f, 0.5f);
			lineRect.pivot = new Vector2(0.5f, 0.5f);
			lineRect.anchoredPosition = Vector2.zero;
			lineRect.sizeDelta = new Vector2(style.SeparatorLineWidth, style.SeparatorHeight);

			Image line = lineObject.AddComponent<Image>();
			line.color = style.SeparatorColor;

			GameObject highlightObject = new GameObject("Highlight");
			highlightObject.layer = 5;
			highlightObject.transform.SetParent(root.transform, false);

			RectTransform highlightRect = highlightObject.AddComponent<RectTransform>();
			highlightRect.anchorMin = new Vector2(0.5f, 0.5f);
			highlightRect.anchorMax = new Vector2(0.5f, 0.5f);
			highlightRect.pivot = new Vector2(0.5f, 0.5f);
			highlightRect.anchoredPosition = new Vector2(-0.5f, 0f);
			highlightRect.sizeDelta = new Vector2(style.SeparatorHighlightWidth, style.SeparatorHeight - 2f);

			Image highlightImage = highlightObject.AddComponent<Image>();
			highlightImage.color = style.SeparatorHighlightColor;
			highlightImage.raycastTarget = false;

			highlightObject.SetActive(style.UseSeparatorEdge);

			separators[afterElement] = new RailSeparator
			{
				Root = root,
				Layout = layout,
				CanvasGroup = canvasGroup,
				LineRect = lineRect,
				LineImage = line,
				EdgeRect = edgeRect,
				EdgeImage = edgeImage,
				HighlightRect = highlightRect,
				HighlightImage = highlightImage,
				Progress = 0f,
				TargetVisible = false,
				Animating = false
			};

			root.SetActive(false);
		}

		private static void UpdateSeparatorTargets()
		{
			for (int i = 0; i < elementOrder.Length - 1; i++)
			{
				ElementType currentType = elementOrder[i];

				if (!elements.TryGetValue(currentType, out RailElement currentElement))
				{
					continue;
				}

				bool hasVisibleElementAfter = false;

				for (int j = i + 1; j < elementOrder.Length; j++)
				{
					if (elements.TryGetValue(elementOrder[j], out RailElement laterElement) && laterElement.TargetVisible && laterElement.Root.transform.parent == currentElement.Root.transform.parent)
					{
						hasVisibleElementAfter = true;
						break;
					}
				}

				bool shouldShow = currentElement.TargetVisible && hasVisibleElementAfter;

				SetSeparatorVisible(currentType, shouldShow);
			}
		}

		private static void SetSeparatorVisible(ElementType afterElement, bool visible)
		{
			if (!separators.TryGetValue(afterElement, out RailSeparator separator)) return;
			if (separator.TargetVisible == visible) return;

			separator.TargetVisible = visible;

			if (!ConfigManager.EffectiveUIAnimations)
			{
				separator.Progress = visible ? 1f : 0f;
				separator.Layout.preferredWidth = visible ? UIStyleManager.Current.SeparatorWidth : 0f;
				separator.CanvasGroup.alpha = visible ? 1f : 0f;
				separator.Animating = false;
				separator.Root.SetActive(visible);

				RebuildLayout();
				return;
			}

			if (visible)
			{
				separator.Root.SetActive(true);
			}

			separator.Animating = true;
		}

		internal static GameObject GetElementContent(ElementType type)
		{
			if (!elements.TryGetValue(type, out RailElement element)) return null;

			return element.Content;
		}

		internal static void SetElementVisible(ElementType type, bool visible, bool animate = true)
		{
			if (!elements.TryGetValue(type, out RailElement element)) return;

			animate = animate && ConfigManager.EffectiveUIAnimations;

			if (element.TargetVisible == visible && (animate || !element.Animating)) return;

			element.TargetVisible = visible;

			if (!animate)
			{
				element.Progress = visible ? 1f : 0f;
				element.Layout.preferredWidth = visible ? element.PreferredWidth : 0f;
				element.CanvasGroup.alpha = visible ? 1f : 0f;
				element.ContentRect.anchoredPosition = Vector2.zero;
				element.Animating = false;
				element.Root.SetActive(visible);

				RebuildLayout();
				UpdateRailVisibility();
				return;
			}

			if (visible)
			{
				element.Root.SetActive(true);
			}

			element.Animating = true;
			UpdateRailVisibility();
		}

		private static void UpdateAnimations()
		{
			bool layoutChanged = false;

			foreach (RailElement element in elements.Values)
			{
				if (!element.Animating) continue;

				float target = element.TargetVisible ? 1f : 0f;
				element.Progress = Mathf.MoveTowards(element.Progress, target, Time.deltaTime / AnimationDuration);

				float easedProgress = Mathf.SmoothStep(0f, 1f, element.Progress);

				element.Layout.preferredWidth = element.PreferredWidth * easedProgress;
				element.CanvasGroup.alpha = easedProgress;
				element.ContentRect.anchoredPosition = new Vector2(Mathf.Lerp(-SlideDistance, 0f, easedProgress), 0f);

				layoutChanged = true;

				if (!Mathf.Approximately(element.Progress, target)) continue;

				element.Animating = false;

				if (!element.TargetVisible)
				{
					element.Root.SetActive(false);
				}
			}

			foreach (RailSeparator separator in separators.Values)
			{
				if (!separator.Animating) continue;

				float target = separator.TargetVisible ? 1f : 0f;

				separator.Progress = Mathf.MoveTowards(
					separator.Progress,
					target,
					Time.deltaTime / AnimationDuration);

				float easedProgress = Mathf.SmoothStep(0f, 1f, separator.Progress);

				separator.Layout.preferredWidth = UIStyleManager.Current.SeparatorWidth * easedProgress;
				separator.CanvasGroup.alpha = easedProgress;

				layoutChanged = true;

				if (!Mathf.Approximately(separator.Progress, target)) continue;

				separator.Animating = false;

				if (!separator.TargetVisible)
				{
					separator.Root.SetActive(false);
				}
			}

			if (layoutChanged)
			{
				RebuildLayout();
			}
		}

		private static void RebuildLayout()
		{
			if (railRect != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(railRect);
			}

			if (enemyRailRect != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(enemyRailRect);
			}
		}

		private static void UpdateRailVisibility()
		{
			if (UIRail == null || UIEnemyRail == null) return;

			bool infoRailVisible = ShowUI && HasVisibleElement(UIRail.transform);
			bool enemyRailVisible = ShowUI && HasVisibleElement(UIEnemyRail.transform);

			if (UIRail.activeSelf != infoRailVisible)
			{
				UIRail.SetActive(infoRailVisible);
			}

			if (UIEnemyRail.activeSelf != enemyRailVisible)
			{
				UIEnemyRail.SetActive(enemyRailVisible);
			}
		}

		private static bool HasVisibleElement(Transform rail)
		{
			foreach (RailElement element in elements.Values)
			{
				if (element.Root.transform.parent != rail) continue;
				if (!element.Root.activeSelf) continue;

				return true;
			}

			return false;
		}

		private static void CreateInventoryElements()
		{
			UIStyleDefinition style = UIStyleManager.Current;

			GameObject weightContent = GetElementContent(ElementType.Weight);

			if (weightContent != null)
			{
				GameObject fillArea = new GameObject("WeightBarFill");
				fillArea.layer = 5;
				fillArea.transform.SetParent(weightContent.transform, false);

				weightBarRect = fillArea.AddComponent<RectTransform>();
				weightBarRect.anchorMin = new Vector2(0f, 0.5f);
				weightBarRect.anchorMax = new Vector2(0f, 0.5f);
				weightBarRect.pivot = new Vector2(0.5f, 0.5f);
				weightBarRect.anchoredPosition = WeightBarIconModePosition;
				weightBarRect.sizeDelta = new Vector2(94f, 24f);

				weightBarFill = fillArea.AddComponent<Image>();
				weightBarFill.sprite = VanillaAssetManager.GetSprite("bar_monster_hp_5");
				weightBarFill.type = Image.Type.Filled;
				weightBarFill.fillMethod = Image.FillMethod.Horizontal;
				weightBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
				weightBarFill.fillAmount = 0f;

				weightIcon = CreateRailIcon("WeightIcon", weightContent, style.WeightIcon, new Vector2(-54f, 0f));
				weightLabel = CreateRailLabel("WeightLabel", weightContent, "Weight", new Vector2(-50f, 0f), new Vector2(50f, UIStyleManager.Current.RailHeight));
				weightText = CreateTextObject("WeightText", weightContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, WeightTextIconModePosition, new Vector2(100f, UIStyleManager.Current.RailHeight));
			}

			GameObject slotsContent = GetElementContent(ElementType.Slots);

			if (slotsContent != null)
			{
				slotsIcon = CreateRailIcon("SlotsIcon", slotsContent, style.SlotsIcon, new Vector2(CounterIconX, 0f));
				slotsText = CreateTextObject("SlotsText", slotsContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}
		}

		private static void CreateEnemyElements()
		{
			UIStyleDefinition style = UIStyleManager.Current;

			GameObject lesserEnemyContent = GetElementContent(ElementType.LesserEnemies);

			if (lesserEnemyContent != null)
			{
				lesserEnemyIcon = CreateRailIcon("LesserEnemyIcon", lesserEnemyContent, style.LesserEnemyIcon, new Vector2(CounterIconX, 0f));
				lesserEnemyText = CreateTextObject("LesserEnemyText", lesserEnemyContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}

			GameObject enemyContent = GetElementContent(ElementType.Enemies);

			if (enemyContent != null)
			{
				enemyIcon = CreateRailIcon("EnemyIcon", enemyContent, style.EnemyIcon, new Vector2(CounterIconX, 0f));
				enemyText = CreateTextObject("EnemyText", enemyContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}

			GameObject toughEnemyContent = GetElementContent(ElementType.ToughEnemies);

			if (toughEnemyContent != null)
			{
				toughEnemyIcon = CreateRailIcon("ToughEnemyIcon", toughEnemyContent, style.ToughEnemyIcon, new Vector2(CounterIconX, 0f));
				toughEnemyText = CreateTextObject("ToughEnemyText", toughEnemyContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}

			GameObject bossContent = GetElementContent(ElementType.Bosses);

			if (bossContent != null)
			{
				bossIcon = CreateRailIcon("BossIcon", bossContent, style.BossIcon, new Vector2(CounterIconX, 0f));
				bossText = CreateTextObject("BossText", bossContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}

			GameObject neutralContent = GetElementContent(ElementType.NeutralEnemies);

			if (neutralContent != null)
			{
				neutralEnemyIcon = CreateRailIcon("NeutralEnemyIcon", neutralContent, style.NeutralIcon, new Vector2(CounterIconX, 0f));
				neutralEnemyText = CreateTextObject("NeutralEnemyText", neutralContent, style.ValueTextColor, "AveriaSansLibre-Bold", 16, TextAnchor.MiddleCenter, new Vector2(CounterTextX, 0f), new Vector2(IconSize, UIStyleManager.Current.RailHeight));
			}
		}

		private static void UpdateInventoryElements()
		{
			ConfigManager.InventoryDisplayMode mode = ConfigManager.EffectiveInventoryDisplayChoice;

			bool showWeight =
				mode == ConfigManager.InventoryDisplayMode.WeightAndFreeSlots ||
				mode == ConfigManager.InventoryDisplayMode.WeightOnly;

			bool showSlots =
				mode == ConfigManager.InventoryDisplayMode.WeightAndFreeSlots ||
				mode == ConfigManager.InventoryDisplayMode.FreeSlotsOnly;

			SetElementVisible(ElementType.Weight, showWeight);
			SetElementVisible(ElementType.Slots, showSlots);

			if (showWeight)
			{
				float currentWeight = UIInventoryWeightAndSlots.CurrentWeight;
				float maxWeight = UIInventoryWeightAndSlots.MaxWeight;

				float weightPercent = maxWeight > 0f
					? Mathf.Clamp01(currentWeight / maxWeight)
					: 0f;

				if (weightBarFill != null)
				{
					SetFillAmountIfChanged(weightBarFill, weightPercent);
					SetColorIfChanged(weightBarFill, UIStyleManager.GetWeightFillColor(weightPercent));
				}

				if (weightText != null)
				{
					SetTextIfChanged(weightText, GetCachedWeightText(currentWeight, maxWeight));
					SetColorIfChanged(weightText, UIStyleManager.Current.ValueTextColor);
				}
			}

			if (showSlots)
			{
				if (slotsText != null)
				{
					bool useText = ConfigManager.EffectiveInfoRailDisplayModeChoice == ConfigManager.InfoRailDisplayMode.Text;
					Color valueColor = UIStyleManager.GetSlotsTextColor(UIInventoryWeightAndSlots.SlotsUsedPercent);

					string displayText = GetCachedSlotsText(UIInventoryWeightAndSlots.FreeSlots, useText, valueColor);
					Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

					SetTextIfChanged(slotsText, displayText);
					SetColorIfChanged(slotsText, displayColor);
				}
			}
		}

		private static string GetCachedWeightText(float currentWeight, float maxWeight)
		{
			if (cachedWeightText == null || lastFormattedWeight != currentWeight || lastFormattedMaxWeight != maxWeight)
			{
				lastFormattedWeight = currentWeight;
				lastFormattedMaxWeight = maxWeight;

				cachedWeightText = $"{currentWeight:0.0}/{maxWeight:0}";
			}

			return cachedWeightText;
		}

		private static string GetCachedSlotsText(float freeSlots, bool useText, Color valueColor)
		{
			if (cachedSlotsText == null || lastFormattedFreeSlots != freeSlots || lastSlotsTextMode != useText || (useText && !lastSlotsValueColor.Equals(valueColor)))
			{
				lastFormattedFreeSlots = freeSlots;
				lastSlotsTextMode = useText;
				lastSlotsValueColor = valueColor;

				string value = freeSlots.ToString();

				cachedSlotsText = useText ? CreateLabeledValue("Slots", value, valueColor) : value;
			}

			return cachedSlotsText;
		}

		private static void UpdateEnemyElements()
		{
			ConfigManager.EnemyDetectorMode mode = ConfigManager.EffectiveEnemyDetectorChoice;
			bool detectorEnabled = mode != ConfigManager.EnemyDetectorMode.Off;

			if (!detectorEnabled)
			{
				SetElementVisible(ElementType.LesserEnemies, false);
				SetElementVisible(ElementType.Enemies, false);
				SetElementVisible(ElementType.ToughEnemies, false);
				SetElementVisible(ElementType.Bosses, false);
				SetElementVisible(ElementType.NeutralEnemies, false);
				return;
			}

			bool splitEnemies = mode == ConfigManager.EnemyDetectorMode.Split || mode == ConfigManager.EnemyDetectorMode.SplitDeepNorth;
			bool splitLesserEnemies = mode == ConfigManager.EnemyDetectorMode.SplitDeepNorth;
			bool useText = ConfigManager.EffectiveInfoRailDisplayModeChoice == ConfigManager.InfoRailDisplayMode.Text;

			int lesserEnemies = EnemyDetectorLogic.NumLesserEnemies;
			int enemies = EnemyDetectorLogic.NumEnemies;
			int toughEnemies = EnemyDetectorLogic.NumToughEnemies;
			int bosses = EnemyDetectorLogic.NumBosses;
			int neutralEnemies = EnemyDetectorLogic.NumNeutralEnemies;

			SetElementVisible(ElementType.LesserEnemies, splitLesserEnemies && lesserEnemies > 0);
			SetElementVisible(ElementType.Enemies, enemies > 0);
			SetElementVisible(ElementType.ToughEnemies, splitEnemies && toughEnemies > 0);
			SetElementVisible(ElementType.Bosses, splitEnemies && bosses > 0);
			SetElementVisible(ElementType.NeutralEnemies, neutralEnemies > 0);

			if (splitLesserEnemies && lesserEnemies > 0 && lesserEnemyText != null)
			{
				Color valueColor = UIStyleManager.GetEnemyTextColor(lesserEnemies);
				string value = lesserEnemies.ToString();

				string displayText = useText ? CreateLabeledValue("Lesser", value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(lesserEnemyText, displayText);
				SetColorIfChanged(lesserEnemyText, displayColor);
			}

			if (enemyText != null)
			{
				Color valueColor = UIStyleManager.GetEnemyTextColor(enemies);
				string value = enemies.ToString();

				string displayText = useText ? CreateLabeledValue("Enemies", value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(enemyText, displayText);
				SetColorIfChanged(enemyText, displayColor);
			}

			if (splitEnemies && toughEnemies > 0 && toughEnemyText != null)
			{
				Color valueColor = UIStyleManager.Current.ToughEnemyTextColor;
				string value = toughEnemies.ToString();

				string displayText = useText ? CreateLabeledValue("Tough", value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(toughEnemyText, displayText);
				SetColorIfChanged(toughEnemyText, displayColor);
			}

			if (splitEnemies && bosses > 0 && bossText != null)
			{
				Color valueColor = UIStyleManager.Current.BossTextColor;
				string value = bosses.ToString();

				string displayText = useText ? CreateLabeledValue("Boss", value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(bossText, displayText);
				SetColorIfChanged(bossText, displayColor);
			}

			if (neutralEnemies > 0 && neutralEnemyText != null)
			{
				Color valueColor = UIStyleManager.Current.NeutralTextColor;
				string value = neutralEnemies.ToString();

				string displayText = useText ? CreateLabeledValue("Neutral", value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(neutralEnemyText, displayText);
				SetColorIfChanged(neutralEnemyText, displayColor);
			}
		}

		private static void CreateSkillElements()
		{
			UIStyleDefinition style = UIStyleManager.Current;

			GameObject skillContent = GetElementContent(ElementType.Skill);

			if (skillContent == null) return;

			skillIcon = CreateUIImageObject("SkillIcon", skillContent, new Vector2(-31f, 0f), new Vector2(24f, 24f));
			skillIcon.preserveAspect = true;

			skillText = CreateTextObject("SkillText", skillContent, style.ValueTextColor, "AveriaSansLibre-Bold", 13, TextAnchor.MiddleCenter, new Vector2(12f, 0f), new Vector2(64f, UIStyleManager.Current.RailHeight));
		}

		private static void UpdateSkillElements()
		{
			bool enabled = ConfigManager.EffectiveShowSkillProgress;
			bool useInfoRail = ConfigManager.EffectiveSkillProgressPercentageLocation == ConfigManager.SkillProgressPercentageLocation.InformationRail;
			bool visible = enabled && useInfoRail && UISkillProgress.IsDisplaying;

			SetElementVisible(ElementType.Skill, visible);

			if (!visible) return;

			bool useText = ConfigManager.EffectiveInfoRailDisplayModeChoice == ConfigManager.InfoRailDisplayMode.Text;

			if (skillIcon != null)
			{
				if (skillIcon.sprite != UISkillProgress.CurrentSkillIcon)
				{
					skillIcon.sprite = UISkillProgress.CurrentSkillIcon;
				}

				bool showIcon = !useText && UISkillProgress.CurrentSkillIcon != null;

				if (skillIcon.gameObject.activeSelf != showIcon)
				{
					skillIcon.gameObject.SetActive(showIcon);
				}
			}

			if (skillText != null)
			{
				Color valueColor = UIStyleManager.Current.SkillTextColor;
				string value = UISkillProgress.CurrentDisplayText;

				string displayText = useText ? CreateLabeledValue(UISkillProgress.CurrentSkillName, value, valueColor) : value;
				Color displayColor = useText ? UIStyleManager.Current.LabelTextColor : valueColor;

				SetTextIfChanged(skillText, displayText);
				SetColorIfChanged(skillText, displayColor);

				if (useText)
				{
					float textWidth = skillText.preferredWidth + SkillTextPadding;

					SetElementWidth(ElementType.Skill, textWidth);
					ApplySkillLayout(true, textWidth);
				}
			}
		}

		internal static void ApplyStyle()
		{
			if (UIRail == null) return;

			UIStyleDefinition style = UIStyleManager.Current;

			if (railRect != null)
			{
				railRect.sizeDelta = new Vector2(railRect.sizeDelta.x, style.RailHeight);
			}

			if (enemyRailRect != null)
			{
				enemyRailRect.sizeDelta = new Vector2(enemyRailRect.sizeDelta.x, style.RailHeight);
			}

			if (railLayoutGroup != null)
			{
				railLayoutGroup.padding = style.RailPadding;
			}

			if (enemyRailLayoutGroup != null)
			{
				enemyRailLayoutGroup.padding = style.RailPadding;
			}

			railBackground = ReplaceStyledBackground(railBackground, "RailBackground", UIRail, style.BackgroundType, style.BackgroundColor, style.VanillaBackgroundSprite, log);
			railBorder = ReplaceStyledBorder(railBorder, "RailBorder", UIRail, style.BorderType, style.BorderCapAsset, style.BorderColor, style.BorderCapSize, style.BorderOuterColor, style.BorderInnerColor, style.BorderOuterWidth, style.BorderInnerWidth, log);

			enemyRailBackground = ReplaceStyledBackground(enemyRailBackground, "EnemyRailBackground", UIEnemyRail, style.BackgroundType, style.BackgroundColor, style.VanillaBackgroundSprite, log);
			enemyRailBorder = ReplaceStyledBorder(enemyRailBorder, "EnemyRailBorder", UIEnemyRail, style.BorderType, style.BorderCapAsset, style.BorderColor, style.BorderCapSize, style.BorderOuterColor, style.BorderInnerColor, style.BorderOuterWidth, style.BorderInnerWidth, log);

			ApplyIconStyle(weightIcon, style.WeightIcon);
			ApplyIconStyle(slotsIcon, style.SlotsIcon);
			ApplyIconStyle(lesserEnemyIcon, style.LesserEnemyIcon);
			ApplyIconStyle(enemyIcon, style.EnemyIcon);
			ApplyIconStyle(toughEnemyIcon, style.ToughEnemyIcon);
			ApplyIconStyle(bossIcon, style.BossIcon);
			ApplyIconStyle(neutralEnemyIcon, style.NeutralIcon);

			if (weightText != null) weightText.color = style.ValueTextColor;
			if (slotsText != null) slotsText.color = UIStyleManager.GetSlotsTextColor(UIInventoryWeightAndSlots.SlotsUsedPercent);
			if (lesserEnemyText != null) lesserEnemyText.color = UIStyleManager.GetEnemyTextColor(EnemyDetectorLogic.NumLesserEnemies);
			if (enemyText != null) enemyText.color = UIStyleManager.GetEnemyTextColor(EnemyDetectorLogic.NumEnemies);
			if (toughEnemyText != null) toughEnemyText.color = style.ToughEnemyTextColor;
			if (bossText != null) bossText.color = style.BossTextColor;
			if (neutralEnemyText != null) neutralEnemyText.color = style.NeutralTextColor;
			if (skillText != null) skillText.color = style.SkillTextColor;
			if (weightLabel != null) weightLabel.color = style.LabelTextColor;

			if (weightBarFill != null)
			{
				float weightPercent = UIInventoryWeightAndSlots.MaxWeight > 0f ? Mathf.Clamp01(UIInventoryWeightAndSlots.CurrentWeight / UIInventoryWeightAndSlots.MaxWeight) : 0f;

				weightBarFill.color = UIStyleManager.GetWeightFillColor(weightPercent);
			}

			foreach (RailSeparator separator in separators.Values)
			{
				if (separator.LineRect != null)
				{
					separator.LineRect.sizeDelta = new Vector2(style.SeparatorLineWidth, style.SeparatorHeight);
				}

				if (separator.LineImage != null)
				{
					separator.LineImage.color = style.SeparatorColor;
				}

				if (!separator.Animating)
				{
					separator.Layout.preferredWidth = separator.TargetVisible ? style.SeparatorWidth : 0f;
				}

				if (separator.EdgeRect != null)
				{
					separator.EdgeRect.sizeDelta = new Vector2(style.SeparatorEdgeWidth, style.SeparatorHeight);
					separator.EdgeRect.gameObject.SetActive(style.UseSeparatorEdge);
				}

				if (separator.EdgeImage != null)
				{
					separator.EdgeImage.color = style.SeparatorEdgeColor;
				}

				if (separator.HighlightRect != null)
				{
					separator.HighlightRect.anchoredPosition = new Vector2(-0.5f, 0f);
					separator.HighlightRect.sizeDelta = new Vector2(style.SeparatorHighlightWidth, style.SeparatorHeight - 2f);
					separator.HighlightRect.gameObject.SetActive(style.UseSeparatorEdge);
				}

				if (separator.HighlightImage != null)
				{
					separator.HighlightImage.color = style.SeparatorHighlightColor;
				}
			}

			UpdateTextHeights(style.RailHeight);
			RebuildLayout();

			log.Info($"Applied UI style '{ConfigManager.UIStyleChoice.Value}' to information rail.");
		}

		private static void ApplyIconStyle(Image icon, string iconName)
		{
			if (icon == null) return;

			icon.sprite = IconManager.LoadHudIcon(iconName);
			icon.preserveAspect = true;

			if (icon.sprite == null)
			{
				log.Warn($"Could not load HUD icon '{iconName}'.");
			}
		}

		private static void UpdateTextHeights(float railHeight)
		{
			UpdateTextHeight(weightText, railHeight);
			UpdateTextHeight(slotsText, railHeight);
			UpdateTextHeight(lesserEnemyText, railHeight);
			UpdateTextHeight(enemyText, railHeight);
			UpdateTextHeight(toughEnemyText, railHeight);
			UpdateTextHeight(bossText, railHeight);
			UpdateTextHeight(neutralEnemyText, railHeight);
			UpdateTextHeight(skillText, railHeight);
			UpdateTextHeight(weightLabel, railHeight);
		}

		private static void UpdateTextHeight(Text text, float height)
		{
			if (text == null) return;

			RectTransform rect = text.rectTransform;
			rect.sizeDelta = new Vector2(rect.sizeDelta.x, height);
		}

		private static void ApplyDisplayMode()
		{
			bool useText = ConfigManager.EffectiveInfoRailDisplayModeChoice == ConfigManager.InfoRailDisplayMode.Text;

			SetDisplayMode(weightIcon, weightLabel, useText);
			ApplyWeightLayout(useText);

			if (slotsIcon != null) slotsIcon.gameObject.SetActive(!useText);
			if (lesserEnemyIcon != null) lesserEnemyIcon.gameObject.SetActive(!useText);
			if (enemyIcon != null) enemyIcon.gameObject.SetActive(!useText);
			if (toughEnemyIcon != null) toughEnemyIcon.gameObject.SetActive(!useText);
			if (bossIcon != null) bossIcon.gameObject.SetActive(!useText);
			if (neutralEnemyIcon != null) neutralEnemyIcon.gameObject.SetActive(!useText);

			SetElementWidth(ElementType.Slots, useText ? SlotsTextWidth : SlotsWidth);
			SetElementWidth(ElementType.LesserEnemies, useText ? LesserEnemyTextWidth : CounterIconWidth);
			SetElementWidth(ElementType.Enemies, useText ? EnemyTextWidth : CounterIconWidth);
			SetElementWidth(ElementType.ToughEnemies, useText ? ToughEnemyTextWidth : CounterIconWidth);
			SetElementWidth(ElementType.Bosses, useText ? BossTextWidth : CounterIconWidth);
			SetElementWidth(ElementType.NeutralEnemies, useText ? NeutralEnemyTextWidth : CounterIconWidth);

			if (useText)
			{
				float textWidth = skillText != null ? skillText.preferredWidth + SkillTextPadding : SkillIconWidth;

				SetElementWidth(ElementType.Skill, textWidth);
				ApplySkillLayout(true, textWidth);
			}
			else
			{
				SetElementWidth(ElementType.Skill, SkillIconWidth);
				ApplySkillLayout(false, SkillIconWidth);
			}

			SetCounterTextLayout(slotsText, useText, SlotsTextWidth);
			SetCounterTextLayout(lesserEnemyText, useText, LesserEnemyTextWidth);
			SetCounterTextLayout(enemyText, useText, EnemyTextWidth);
			SetCounterTextLayout(toughEnemyText, useText, ToughEnemyTextWidth);
			SetCounterTextLayout(bossText, useText, BossTextWidth);
			SetCounterTextLayout(neutralEnemyText, useText, NeutralEnemyTextWidth);

			RebuildLayout();
		}

		private static void SetDisplayMode(Image icon, Text label, bool useText)
		{
			if (icon != null)
			{
				icon.gameObject.SetActive(!useText);
			}

			if (label != null)
			{
				label.gameObject.SetActive(useText);
			}
		}

		private static void SetElementWidth(ElementType type, float width)
		{
			if (!elements.TryGetValue(type, out RailElement element)) return;

			element.PreferredWidth = width;

			if (!element.Animating && element.TargetVisible)
			{
				element.Layout.preferredWidth = width;
			}
		}

		private static void UpdateDisplayMode()
		{
			ConfigManager.InfoRailDisplayMode mode = ConfigManager.EffectiveInfoRailDisplayModeChoice;

			if (mode == currentDisplayMode) return;

			currentDisplayMode = mode;
			ApplyDisplayMode();
		}

		private static void SetCounterTextLayout(Text text, bool useText, float elementWidth)
		{
			if (text == null) return;

			RectTransform rect = text.rectTransform;

			if (useText)
			{
				rect.anchoredPosition = Vector2.zero;
				rect.sizeDelta = new Vector2(elementWidth, UIStyleManager.Current.RailHeight);
			}
			else
			{
				rect.anchoredPosition = new Vector2(CounterTextX, 0f);
				rect.sizeDelta = new Vector2(IconSize, UIStyleManager.Current.RailHeight);
			}
		}

		private static void ApplyWeightLayout(bool useText)
		{
			SetElementWidth(ElementType.Weight, useText ? WeightTextModeWidth : WeightWidth);

			if (weightBarRect != null)
			{
				if (useText)
				{
					weightBarRect.anchorMin = new Vector2(0f, 0.5f);
					weightBarRect.anchorMax = new Vector2(0f, 0.5f);
					weightBarRect.pivot = new Vector2(0f, 0.5f);
					weightBarRect.anchoredPosition = new Vector2(60f, 0f);
					weightBarRect.sizeDelta = new Vector2(102f, 24f);
				}
				else
				{
					weightBarRect.anchorMin = new Vector2(0f, 0.5f);
					weightBarRect.anchorMax = new Vector2(0f, 0.5f);
					weightBarRect.pivot = new Vector2(0.5f, 0.5f);
					weightBarRect.anchoredPosition = WeightBarIconModePosition;
					weightBarRect.sizeDelta = new Vector2(94f, 24f);
				}
			}

			if (weightLabel != null)
			{
				RectTransform labelRect = weightLabel.rectTransform;

				if (useText)
				{
					labelRect.anchorMin = new Vector2(0f, 0.5f);
					labelRect.anchorMax = new Vector2(0f, 0.5f);
					labelRect.pivot = new Vector2(0f, 0.5f);
					labelRect.anchoredPosition = Vector2.zero;
					labelRect.sizeDelta = new Vector2(55f, UIStyleManager.Current.RailHeight);
				}
			}

			if (weightText != null)
			{
				RectTransform textRect = weightText.rectTransform;

				if (useText)
				{
					textRect.anchorMin = new Vector2(0f, 0.5f);
					textRect.anchorMax = new Vector2(0f, 0.5f);
					textRect.pivot = new Vector2(0f, 0.5f);
					textRect.anchoredPosition = new Vector2(60f, 0f);
					textRect.sizeDelta = new Vector2(102f, UIStyleManager.Current.RailHeight);
				}
				else
				{
					textRect.anchorMin = new Vector2(0.5f, 0.5f);
					textRect.anchorMax = new Vector2(0.5f, 0.5f);
					textRect.pivot = new Vector2(0.5f, 0.5f);
					textRect.anchoredPosition = WeightTextIconModePosition;
					textRect.sizeDelta = new Vector2(100f, UIStyleManager.Current.RailHeight);
				}
			}
		}

		private static void ApplySkillLayout(bool useText, float textWidth)
		{
			if (skillIcon != null)
			{
				skillIcon.gameObject.SetActive(!useText && UISkillProgress.CurrentSkillIcon != null);
			}

			if (skillText == null) return;

			RectTransform rect = skillText.rectTransform;

			if (useText)
			{
				rect.anchoredPosition = Vector2.zero;
				rect.sizeDelta = new Vector2(textWidth, UIStyleManager.Current.RailHeight);
				skillText.alignment = TextAnchor.MiddleCenter;
			}
			else
			{
				rect.anchoredPosition = new Vector2(12f, 0f);
				rect.sizeDelta = new Vector2(64f, UIStyleManager.Current.RailHeight);
				skillText.alignment = TextAnchor.MiddleCenter;
			}
		}

		private static void ApplyEnemyDetectorPosition()
		{
			if (UIRail == null || UIEnemyRail == null) return;

			ConfigManager.EnemyDetectorPosition position = ConfigManager.EffectiveEnemyDetectorPositionChoice;
			Transform targetParent = position == ConfigManager.EnemyDetectorPosition.TopCenter ? UIEnemyRail.transform : UIRail.transform;

			MoveElementToRail(ElementType.LesserEnemies, targetParent);
			MoveElementToRail(ElementType.Enemies, targetParent);
			MoveElementToRail(ElementType.ToughEnemies, targetParent);
			MoveElementToRail(ElementType.Bosses, targetParent);
			MoveElementToRail(ElementType.NeutralEnemies, targetParent);

			ReorderRailChildren(UIRail.transform);
			ReorderRailChildren(UIEnemyRail.transform);

			currentEnemyDetectorPosition = position;

			UpdateSeparatorTargets();
			RebuildLayout();
			UpdateRailVisibility();

			log.Info($"Enemy detector position changed to {position}.");
		}

		private static void MoveElementToRail(ElementType type, Transform targetParent)
		{
			if (elements.TryGetValue(type, out RailElement element))
			{
				element.Root.transform.SetParent(targetParent, false);
			}

			if (separators.TryGetValue(type, out RailSeparator separator))
			{
				separator.Root.transform.SetParent(targetParent, false);
			}
		}

		private static void UpdateEnemyDetectorPosition()
		{
			ConfigManager.EnemyDetectorPosition position = ConfigManager.EffectiveEnemyDetectorPositionChoice;

			if (position == currentEnemyDetectorPosition) return;

			ApplyEnemyDetectorPosition();
		}

		private static void ReorderRailChildren(Transform rail)
		{
			foreach (ElementType type in elementOrder)
			{
				if (elements.TryGetValue(type, out RailElement element) &&
					element.Root.transform.parent == rail)
				{
					element.Root.transform.SetAsLastSibling();
				}

				if (separators.TryGetValue(type, out RailSeparator separator) &&
					separator.Root.transform.parent == rail)
				{
					separator.Root.transform.SetAsLastSibling();
				}
			}
		}

		private static void SetTextIfChanged(Text text, string value)
		{
			if (text == null || text.text == value) return;

			text.text = value;
		}

		private static void SetColorIfChanged(Graphic graphic, Color color)
		{
			if (graphic == null || graphic.color == color) return;

			graphic.color = color;
		}

		private static void SetFillAmountIfChanged(Image image, float value)
		{
			if (image == null || Mathf.Approximately(image.fillAmount, value)) return;

			image.fillAmount = value;
		}

		internal static void ApplyAnimationSetting()
		{
			if (ConfigManager.EffectiveUIAnimations) return;

			foreach (RailElement element in elements.Values)
			{
				element.Progress = element.TargetVisible ? 1f : 0f;
				element.Layout.preferredWidth = element.TargetVisible ? element.PreferredWidth : 0f;
				element.CanvasGroup.alpha = element.TargetVisible ? 1f : 0f;
				element.ContentRect.anchoredPosition = Vector2.zero;
				element.Animating = false;
				element.Root.SetActive(element.TargetVisible);
			}

			foreach (RailSeparator separator in separators.Values)
			{
				separator.Progress = separator.TargetVisible ? 1f : 0f;
				separator.Layout.preferredWidth = separator.TargetVisible ? UIStyleManager.Current.SeparatorWidth : 0f;
				separator.CanvasGroup.alpha = separator.TargetVisible ? 1f : 0f;
				separator.Animating = false;
				separator.Root.SetActive(separator.TargetVisible);
			}

			RebuildLayout();
			UpdateRailVisibility();

			log.Info("Information rail animations disabled and active animations finalized.");
		}

		private static bool HasEnabledRailFeature()
		{
			return ConfigManager.EffectiveInventoryDisplayChoice != ConfigManager.InventoryDisplayMode.Off ||
				ConfigManager.EffectiveEnemyDetectorChoice != ConfigManager.EnemyDetectorMode.Off ||
				(ConfigManager.EffectiveShowSkillProgress &&
				ConfigManager.EffectiveSkillProgressPercentageLocation == ConfigManager.SkillProgressPercentageLocation.InformationRail);
		}

		internal static void RefreshSkillProgressPercentageLocation()
		{
			if (UIRail == null) return;

			UpdateSkillElements();
			UpdateSeparatorTargets();
			RebuildLayout();
			UpdateRailVisibility();

			log.Info($"Skill progress location changed to {ConfigManager.EffectiveSkillProgressPercentageLocation}.");
		}
	}
} 