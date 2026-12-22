using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;
using MarsarahUI.Managers;
using MarsarahUI.Patches.UI;

namespace MarsarahUI.Patches.Logic
{
	internal static class SummonCounterLogic
	{
		private static readonly LogManager log = new LogManager("Summon Counter Logic", LogManager.LogLevel.Warning);

		private const float UpdateInterval = 0.2f;
		private static float nextUpdateTime;

		internal static int NumSummons { get; private set; }
		internal static int NumAnimalSummons { get; private set; }

		[HarmonyPatch(typeof(Player), "Update")]
		private static class SummonCounterPlayerPatch
		{
			private static void Prefix(Player __instance)
			{
				if (__instance != Player.m_localPlayer) return;
				if (ZNet.instance != null && ZNet.instance.IsDedicated()) return;
				if (!ConfigManager.EffectiveShowSummonCounter) return;
				if (!UIController.ShowUI) return;

				if (Time.unscaledTime < nextUpdateTime) return;
				nextUpdateTime = Time.unscaledTime + UpdateInterval;

				List<Character> allCharacters = Character.GetAllCharacters();
				GameObject localPlayerObject = __instance.gameObject;

				int numSummonedSkeletons = 0;
				int numSummonedAnimals = 0;

				foreach (Character character in allCharacters)
				{
					if (character == null) continue;

					MonsterAI monsterAI = character.GetBaseAI() as MonsterAI;
					if (monsterAI == null) continue;

					if (monsterAI.GetFollowTarget() != localPlayerObject) continue;

					string characterName = character.name;

					bool isSkeleton = characterName.Contains("Skeleton_Friendly");
					bool isAnimal = characterName.Contains("_spiritcaller");

					if (!isSkeleton && !isAnimal) continue;
					if (isSkeleton && !character.IsTamed()) continue;

					if (isSkeleton)
					{
						numSummonedSkeletons++;
					}
					else if (isAnimal)
					{
						numSummonedAnimals++;
					}
				}

				if (log.ShouldLog(LogManager.LogLevel.Info) && (NumSummons != numSummonedSkeletons || NumAnimalSummons != numSummonedAnimals))
				{
					log.Info($"Summon counts updated. Skeletons: {numSummonedSkeletons}, Animals: {numSummonedAnimals}.");
				}

				NumSummons = numSummonedSkeletons;
				NumAnimalSummons = numSummonedAnimals;
			}
		}
	}
}