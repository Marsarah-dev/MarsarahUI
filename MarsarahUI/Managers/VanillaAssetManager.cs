using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MarsarahUI.Managers
{
	internal static class VanillaAssetManager
	{
		private static readonly LogManager log = new LogManager("Vanilla Asset Manager", LogManager.LogLevel.Warning);

		private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
		private static readonly Dictionary<string, Font> fonts = new Dictionary<string, Font>();
		private static readonly Dictionary<string, TMP_FontAsset> tmpFonts = new Dictionary<string, TMP_FontAsset>();

		internal static Sprite GetSprite(string assetName)
		{
			return GetAsset(assetName, sprites);
		}

		internal static Font GetFont(string assetName)
		{
			return GetAsset(assetName, fonts);
		}

		internal static TMP_FontAsset GetTMPFont(string assetName)
		{
			return GetAsset(assetName, tmpFonts);
		}

		private static T GetAsset<T>(string assetName, Dictionary<string, T> cache) where T : UnityEngine.Object
		{
			if (string.IsNullOrEmpty(assetName)) return null;

			if (cache.TryGetValue(assetName, out T cachedAsset))
			{
				if (cachedAsset != null) return cachedAsset;

				cache.Remove(assetName);
			}

			foreach (T asset in Resources.FindObjectsOfTypeAll<T>())
			{
				if (asset == null || asset.name != assetName) continue;

				cache[assetName] = asset;

				log.Info($"Cached vanilla {typeof(T).Name}: '{assetName}'.");

				return asset;
			}

			return null;
		}

		internal static void Clear()
		{
			log.Info($"Clearing vanilla asset cache. Sprites: {sprites.Count}, Fonts: {fonts.Count}, TMP Fonts: {tmpFonts.Count}.");

			sprites.Clear();
			fonts.Clear();
			tmpFonts.Clear();
		}
	}
}