using HarmonyLib;
using MarsarahUI.Managers;
using UnityEngine;

namespace MarsarahUI.Patches.UI
{
	internal class UIContainerSize
	{
		private static readonly LogManager log = new LogManager("UI Container Size", LogManager.LogLevel.Warning);

		private const float WardrobeGridScale = 0.75f;

		private static ContainerLayout originalLayout;
		private static RectTransform failedPanel;

		private class ContainerLayout
		{
			internal Container Container;
			internal RectTransform Panel;
			internal RectTransform TakeAll;
			internal RectTransform StackAll;
			internal RectTransform Sunken;
			internal InventoryGrid Grid;

			internal Vector2 PanelSize;
			internal Vector2 TakeAllPosition;
			internal Vector2 StackAllPosition;
			internal Vector2 SunkenSize;
			internal Vector2 PanelPosition;
			internal Vector3 GridScale;
			internal Vector2 GridPivot;
			internal float AdditionalHeight;
		}

		[HarmonyPatch(typeof(InventoryGui), "UpdateContainer")]
		private static class InventoryGuiUpdateContainerPatch
		{
			private static void Postfix(InventoryGui __instance, Container ___m_currentContainer)
			{
				float gridScale = GetContainerScale(___m_currentContainer);

				bool shouldExpand =
					gridScale > 0f &&
					__instance.m_container.gameObject.activeInHierarchy;

				if (!shouldExpand)
				{
					RestoreLayout();
					return;
				}

				if (originalLayout != null && (originalLayout.Panel != __instance.m_container || originalLayout.Container != ___m_currentContainer))
				{
					RestoreLayout();
				}

				if (originalLayout == null)
				{
					ExpandLayout(__instance, ___m_currentContainer, gridScale);
				}

				CorrectPanelPosition();
			}
		}

		[HarmonyPatch(typeof(InventoryGui), nameof(InventoryGui.Hide))]
		private static class InventoryGuiHidePatch
		{
			private static void Postfix()
			{
				RestoreLayout();
			}
		}

		[HarmonyPatch(typeof(InventoryGui), "CloseContainer")]
		private static class InventoryGuiCloseContainerPatch
		{
			private static void Postfix()
			{
				RestoreLayout();
			}
		}

		private static float GetContainerScale(Container container)
		{
			if (container == null) return 0f;

			Inventory inventory = container.GetInventory();

			if (inventory == null) return 0f;

			string prefabName = container.gameObject.name;

			switch (prefabName)
			{
				case "piece_chest_grausten":
				case "piece_chest_grausten(Clone)":
					if (ConfigManager.EffectiveExpandedGraustenChest && inventory.GetWidth() == 8 && inventory.GetHeight() == 5)
						return 1f;

					break;

				case "piece_chest_warderobe":
				case "piece_chest_warderobe(Clone)":
					if (ConfigManager.EffectiveCompactWardrobe && inventory.GetWidth() == 5 && inventory.GetHeight() == 10)
						return WardrobeGridScale;

					break;
			}

			return 0f;
		}

		private static void ExpandLayout(InventoryGui inventoryGui, Container container, float gridScale)
		{
			RectTransform panel = inventoryGui.m_container;
			InventoryGrid grid = inventoryGui.ContainerGrid;
			Inventory inventory = container.GetInventory();

			if (panel == null || grid == null || inventory == null) return;
			if (failedPanel == panel) return;

			RectTransform gridRect = grid.transform as RectTransform;
			RectTransform takeAll = panel.Find("TakeAll") as RectTransform;
			RectTransform stackAll = panel.Find("StackAll") as RectTransform;
			RectTransform sunken = panel.Find("sunken") as RectTransform;

			if (gridRect == null || grid.m_gridRoot == null || takeAll == null || stackAll == null || sunken == null)
			{
				failedPanel = panel;
				log.Warn("Could not resolve container inventory layout.");
				return;
			}

			float requiredHeight = inventory.GetHeight() * grid.m_elementSpace * gridScale;
			float additionalHeight = Mathf.Max(0f, requiredHeight - gridRect.rect.height);

			if (additionalHeight <= 0f && gridScale == 1f) return;

			originalLayout = new ContainerLayout
			{
				Container = container,
				Panel = panel,
				TakeAll = takeAll,
				StackAll = stackAll,
				Sunken = sunken,
				Grid = grid,

				PanelSize = panel.sizeDelta,
				TakeAllPosition = takeAll.anchoredPosition,
				StackAllPosition = stackAll.anchoredPosition,
				SunkenSize = sunken.sizeDelta,
				PanelPosition = panel.anchoredPosition,
				GridScale = grid.m_gridRoot.localScale,
				GridPivot = grid.m_gridRoot.pivot,
				AdditionalHeight = additionalHeight
			};

			panel.sizeDelta = originalLayout.PanelSize + new Vector2(0f, additionalHeight);

			takeAll.anchoredPosition = originalLayout.TakeAllPosition + new Vector2(0f, additionalHeight / 2f);
			stackAll.anchoredPosition = originalLayout.StackAllPosition + new Vector2(0f, additionalHeight / 2f);

			sunken.sizeDelta = originalLayout.SunkenSize + new Vector2(0f, additionalHeight);

			if (gridScale != 1f)
			{
				RectTransform gridRoot = grid.m_gridRoot;

				gridRoot.localScale = new Vector3(originalLayout.GridScale.x * gridScale, originalLayout.GridScale.y * gridScale, originalLayout.GridScale.z);
				gridRoot.pivot = new Vector2(0.5f, 1f);
			}

			RefreshGrid(grid);

			log.Info($"Expanded {container.gameObject.name} view by {additionalHeight:0.##} UI units | Grid scale: {gridScale * 100f:0.##}%.");
		}

		private static void RestoreLayout()
		{
			if (originalLayout == null) return;

			ContainerLayout layout = originalLayout;
			originalLayout = null;

			if (layout.Panel == null) return;

			layout.Panel.sizeDelta = layout.PanelSize;
			layout.TakeAll.anchoredPosition = layout.TakeAllPosition;
			layout.StackAll.anchoredPosition = layout.StackAllPosition;
			layout.Sunken.sizeDelta = layout.SunkenSize;
			layout.Panel.anchoredPosition = layout.PanelPosition;

			if (layout.Grid != null && layout.Grid.m_gridRoot != null)
			{
				layout.Grid.m_gridRoot.localScale = layout.GridScale;
				layout.Grid.m_gridRoot.pivot = layout.GridPivot;
			}

			RefreshGrid(layout.Grid);

			log.Info("Restored original container layout.");
		}

		private static void RefreshGrid(InventoryGrid grid)
		{
			if (grid == null || grid.m_gridRoot == null) return;

			grid.m_gridRoot.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, grid.GetWidgetSize().y);

			Canvas.ForceUpdateCanvases();

			grid.ResetView();
		}

		private static void CorrectPanelPosition()
		{
			if (originalLayout == null || originalLayout.Panel == null) return;

			RectTransform panel = originalLayout.Panel;

			float correction = (panel.pivot.y - 1f) * originalLayout.AdditionalHeight;

			panel.anchoredPosition = originalLayout.PanelPosition + new Vector2(0f, correction);
		}
	}
}