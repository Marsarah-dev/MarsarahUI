using HarmonyLib;
using MarsarahUI.Managers;
using UnityEngine;

namespace MarsarahUI.Patches.UI
{
	internal class UIContainerSize
	{
		private static readonly LogManager log = new LogManager("UI Container Size", LogManager.LogLevel.Info);

		private static ContainerLayout originalLayout;
		private static RectTransform failedPanel;

		private class ContainerLayout
		{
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
			internal float AdditionalHeight;
		}

		[HarmonyPatch(typeof(InventoryGui), "UpdateContainer")]
		private static class InventoryGuiUpdateContainerPatch
		{
			private static void Postfix(InventoryGui __instance, Container ___m_currentContainer)
			{
				bool shouldExpand =
					ConfigManager.EffectiveExpandedGraustenChest &&
					___m_currentContainer != null &&
					__instance.m_container.gameObject.activeInHierarchy &&
					IsGraustenChest(___m_currentContainer);

				if (!shouldExpand)
				{
					RestoreLayout();
					return;
				}

				if (originalLayout != null && originalLayout.Panel != __instance.m_container)
				{
					RestoreLayout();
				}

				if (originalLayout == null)
				{
					ExpandLayout(__instance, ___m_currentContainer);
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

		private static bool IsGraustenChest(Container container)
		{
			string prefabName = container.gameObject.name;

			return prefabName == "piece_chest_grausten(Clone)" || prefabName == "piece_chest_grausten";
		}

		private static void ExpandLayout(InventoryGui inventoryGui, Container container)
		{
			RectTransform panel = inventoryGui.m_container;
			InventoryGrid grid = inventoryGui.ContainerGrid;
			Inventory inventory = container.GetInventory();

			if (panel == null || grid == null || inventory == null) return;
			if (failedPanel == panel) return;

			if (inventory.GetWidth() != 8 || inventory.GetHeight() != 5) return;

			RectTransform gridRect = grid.transform as RectTransform;
			RectTransform takeAll = panel.Find("TakeAll") as RectTransform;
			RectTransform stackAll = panel.Find("StackAll") as RectTransform;
			RectTransform sunken = panel.Find("sunken") as RectTransform;

			if (gridRect == null || grid.m_gridRoot == null || takeAll == null || stackAll == null || sunken == null)
			{
				failedPanel = panel;
				log.Warn("Could not resolve Grausten Chest inventory layout.");
				return;
			}

			float requiredHeight = inventory.GetHeight() * grid.m_elementSpace;
			float additionalHeight = Mathf.Max(0f, requiredHeight - gridRect.rect.height);

			if (additionalHeight <= 0f) return;

			originalLayout = new ContainerLayout
			{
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
				AdditionalHeight = additionalHeight,
			};

			panel.sizeDelta = originalLayout.PanelSize + new Vector2(0f, additionalHeight);

			takeAll.anchoredPosition = originalLayout.TakeAllPosition + new Vector2(0f, additionalHeight / 2f);
			stackAll.anchoredPosition = originalLayout.StackAllPosition + new Vector2(0f, additionalHeight / 2f);

			sunken.sizeDelta = originalLayout.SunkenSize + new Vector2(0f, additionalHeight);

			RefreshGrid(grid);

			log.Info($"Expanded Grausten Chest view by {additionalHeight:0.##} UI units.");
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