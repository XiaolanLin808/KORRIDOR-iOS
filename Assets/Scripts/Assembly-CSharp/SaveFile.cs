using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveFile
{
	public int version;

	public int majorPatch;

	public int minorPatch;

	public int sessionsCount;

	public bool playedOnce;

	public bool playedTutorial;

	public bool holyTutorial;

	public bool bloodlustTutorial;

	public bool revengeTutorial;

	public bool damoclesTutorial;

	public bool rerollTutorial;

	public bool pauseTutorial;

	public bool bulletTutorial;

	public bool holyCooldownTutorial;

	public bool bloodlustDurationTutorial;

	public bool sleeping;

	public bool sawLight;

	public int championTier;

	public List<CatacombsUniqueObjectName> obtainedUniqueObjects = new List<CatacombsUniqueObjectName>();

	public List<CatacombsUniqueObjectName> usedUniqueObjects = new List<CatacombsUniqueObjectName>();

	public List<string> unlockedItems = new List<string>();

	public List<string> itemsToUnlock = new List<string>();

	public List<string> unlockedItemIDsToDisplay = new List<string>();

	public List<string> forcedItemsInNextChoice = new List<string>();

	public List<string> collectionNewItems = new List<string>();

	public bool[] banPages = new bool[6] { false, false, false, false, false, true };

	public List<LevelStatsData> levelStats = new List<LevelStatsData>();

	public List<string> drawnBestiaryIcons = new List<string>();

	public List<string> unlockedTrivia = new List<string>();

	public List<string> drawnTrivia = new List<string>();

	public float bestGold;

	public int winStreak;

	public Language language;

	public ControlMode controlMode;

	public bool sfxMuted;

	public bool musicMuted;

	public float masterVolume = 0.8f;

	public float sfxVolume = 0.8f;

	public float musicVolume = 1f;

	public int qualityLevel = 2;

	public int targetFrameRate = 60;

	public float brightness;

	public float[] channelMixerValues = new float[9] { 100f, 0f, 0f, 0f, 100f, 0f, 0f, 0f, 100f };

	public int colorblindness;

	public FullScreenMode displayMode;

	public int vSyncCount;

	public bool blood = true;

	public bool postProcessing = true;

	public bool hdr;

	public bool alwaysDisplayInventory = true;

	// Port addition: rune gates also show the rune's description under its name.
	// Missing in older saves -> JsonUtility keeps this default.
	public bool alwaysShowRuneDescriptions = true;

	public bool readableFont;

	public bool screenshakes = true;

	public GameSave currentGameSave;

	public GameSave latestLevelSave;

	public int distanceRank;

	public int winStreakRank;

	public int scoreRank;

	public bool hasDiscoveredShop_Rome;

	public bool hasDiscoveredShop_Lisbon;

	public bool hasDiscoveredShop_Lyon;

	public bool hasDiscoveredShop_Naples;

	public bool hasDiscoveredShop_Carcassonne;

	public bool hasDiscoveredShop_Constantinople;

	public List<string> visitedCatacombRooms = new List<string>();

	public int defeat;

	public float TotalPlayTime;

	public int totalBossesKilled;

	public int totalEnemyKilled;

	public int totalMeleeKill;

	public int highestDamageDealt;

	public float bestDistanceTraveled;

	public int bestWinStreak;

	public int restartNumber;

	public int maxLevelBossKillCount;

	public string discoveredLevels = "";

	public List<StringIntPair> KilledByEnemyListString = new List<StringIntPair>();

	public List<float> sessionPlayTimes = new List<float>();

	public List<StringIntPair> Gates = new List<StringIntPair>();

	public List<StringIntPair> Runes = new List<StringIntPair>();

	public List<StringIntPair> BannedRunes = new List<StringIntPair>();

	public List<StringIntPair> GatesPopularity = new List<StringIntPair>();

	public List<StringIntPair> RunesPopularity = new List<StringIntPair>();

	public List<StringIntPair> KilledEnemyListString = new List<StringIntPair>();

	public bool bossPhilip;

	public bool bossHugh;

	public bool bossAmaury;

	public bool bossJoan;

	public bool bossBernard;

	public bool bossSloth;

	public List<StringInBool> PurchasedIn_Rome = new List<StringInBool>();

	public List<StringInBool> PurchasedIn_Lisbon = new List<StringInBool>();

	public List<StringInBool> PurchasedIn_Naples = new List<StringInBool>();

	public List<StringInBool> PurchasedIn_Lyon = new List<StringInBool>();

	public List<StringInBool> PurchasedIn_Carcassonne = new List<StringInBool>();

	public List<StringInBool> PurchasedIn_Constantinople = new List<StringInBool>();

	public int[] bookOrder = new int[6] { 0, 1, 2, 3, 4, 5 };

	public LevelStatsData LevelStatsByLevelID(int id)
	{
		LevelStatsData levelStatsData = null;
		for (int i = 0; i < levelStats.Count; i++)
		{
			if (levelStats[i].levelID == id)
			{
				levelStatsData = levelStats[i];
				break;
			}
		}
		if (levelStatsData == null)
		{
			levelStats.Add(new LevelStatsData(id, R.ls.levels[id].statConfigs));
			levelStatsData = levelStats[levelStats.Count - 1];
		}
		return levelStatsData;
	}

	public void RefreshBookOrder()
	{
		if (!playedOnce)
		{
			for (int i = 0; i < 6; i++)
			{
				bookOrder[i] = i;
			}
			return;
		}
		List<int> list = new List<int>();
		for (int j = 0; j < 6; j++)
		{
			list.Add(j);
		}
		for (int k = 0; k < 6; k++)
		{
			if (k >= currentGameSave.playedLevels.Count)
			{
				bookOrder[k] = list[0];
				list.RemoveAt(0);
				continue;
			}
			int num = currentGameSave.playedLevels[k];
			if (list.Contains(num))
			{
				bookOrder[k] = num;
				list.Remove(num);
			}
			else
			{
				bookOrder[k] = list[0];
				list.RemoveAt(0);
			}
		}
		if (list.Count > 0)
		{
			Debug.LogError("Should not have any levels left to place");
		}
	}

	public void UnlockItems()
	{
		for (int i = 0; i < itemsToUnlock.Count; i++)
		{
			unlockedItems.Add(itemsToUnlock[i]);
			if (itemsToUnlock[i] != "rune_radius")
			{
				unlockedItemIDsToDisplay.Add(itemsToUnlock[i]);
			}
			forcedItemsInNextChoice.Add(itemsToUnlock[i]);
			collectionNewItems.Add(itemsToUnlock[i]);
		}
		itemsToUnlock.Clear();
	}

	public void UnlockFromTrivia(string itemName)
	{
		Data.saveFile.itemsToUnlock.Add(itemName);
		Data.Save();
	}

	public bool HasNewItem()
	{
		if (collectionNewItems.Count > 0)
		{
			return true;
		}
		return false;
	}
}
