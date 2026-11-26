using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class R
{
	public static bool init;

	public static string toLoad;

	public static bool resetting;

	public static GameSettings gs;

	public static LevelSettings ls;

	public static PlayerSettings player;

	public static SoundSettings sound;

	public static MusicSettings music;

	public static FXSettings fx;

	public static GraphicSettings graphic;

	public static List<LocalizationData> localizationData;

	public static bool blackScreenFaded;

	public static bool failedAtTutorial;

	public static bool customStartedInCatacombs;

	public static LevelConfig CurrentLevelConfig()
	{
		if (InTutorial())
		{
			return ls.tutorialLevel;
		}
		return ls.levels[Data.saveFile.currentGameSave.currentLevel];
	}

	public static void SetupLocalization()
	{
		R.localizationData = new List<LocalizationData>();
		string[] array = gs.localizationSheet.ToString().Split(',', '\n');
		int num = Enum.GetNames(typeof(Language)).Length;
		int num2 = array.Length / (num + 1);
		for (int i = 0; i < num2; i++)
		{
			int num3 = i * (num + 1);
			LocalizationData localizationData = new LocalizationData();
			localizationData.key = array[num3];
			localizationData.translations = new string[num];
			for (int j = 0; j < num; j++)
			{
				localizationData.translations[j] = array[num3 + j + 1];
			}
			R.localizationData.Add(localizationData);
		}
		Debug.Log("Setup Localization - found " + num2 + " items translated in " + num + " languages");
	}

	public static string TranslationFromKey(string key, bool returnError = true)
	{
		string text = RemoveSpaces(key.ToLower());
		string text2 = "";
		for (int i = 0; i < localizationData.Count; i++)
		{
			text2 = RemoveSpaces(localizationData[i].key.ToLower());
			if (text == text2)
			{
				return localizationData[i].translations[(int)Data.saveFile.language];
			}
		}
		if (returnError)
		{
			return key;
		}
		return "";
	}

	private static string RemoveSpaces(string input)
	{
		return new string(input.Where((char c) => !char.IsWhiteSpace(c)).ToArray());
	}

	public static bool InTutorial()
	{
		if (gs.playTutorial && !Data.saveFile.playedTutorial)
		{
			return Data.saveFile.currentGameSave.currentStage <= 0;
		}
		return false;
	}

	public static ItemConfig ItemConfigByID(string itemID)
	{
		string text = "";
		if (itemID.Contains("-"))
		{
			for (int i = 0; i < itemID.Length && itemID[i] != '-'; i++)
			{
				text += itemID[i];
			}
		}
		else
		{
			text = itemID;
		}
		for (int j = 0; j < ls.gemItemPool.items.Length; j++)
		{
			if (ls.gemItemPool.items[j].ItemId == text)
			{
				return ls.gemItemPool.items[j];
			}
		}
		for (int k = 0; k < ls.runeItemPool.items.Length; k++)
		{
			if (ls.runeItemPool.items[k].ItemId == text)
			{
				return ls.runeItemPool.items[k];
			}
		}
		for (int l = 0; l < ls.shops.Length; l++)
		{
			for (int m = 0; m < ls.shops[l].offeredItems.Length; m++)
			{
				if (ls.shops[l].offeredItems[m].ItemId == text)
				{
					return ls.shops[l].offeredItems[m];
				}
			}
		}
		Debug.LogError("No item config by ID " + itemID);
		return null;
	}

	public static BonusTypeConfig BonusTypeConfigByType(BonusType type)
	{
		for (int i = 0; i < gs.bonusTypeConfigs.Length; i++)
		{
			if (gs.bonusTypeConfigs[i].type == type)
			{
				return gs.bonusTypeConfigs[i];
			}
		}
		Debug.LogError("No Bonus Type config for type " + type);
		return null;
	}

	public static string ItemDescription(string itemID, int amount = 1, bool doubleSpace = false)
	{
		ItemConfig itemConfig = ItemConfigByID(itemID);
		string text = "";
		for (int i = 0; i < itemConfig.bonuses.Length; i++)
		{
			float num = 0f;
			num = ((itemConfig.bonuses[i].type != BonusType.weight || amount <= 1) ? (itemConfig.bonuses[i].amount * (float)amount) : (itemConfig.bonuses[i].amount + itemConfig.bonuses[i].amount / 2f * (float)(amount - 1)));
			string text2 = num.ToString();
			BonusTypeConfig bonusTypeConfig = BonusTypeConfigByType(itemConfig.bonuses[i].type);
			string text3 = ((!bonusTypeConfig.canBePlural) ? "" : ((num > 1f) ? "s" : ""));
			if (bonusTypeConfig.hideValue)
			{
				text += bonusTypeConfig.DescriptionFromCurrentLanguage();
			}
			else if (!(num > 0f))
			{
				text = (bonusTypeConfig.cannotBeNegative ? (text + "Error! This effect cannot be negative") : ((!bonusTypeConfig.flip) ? (text + text2 + bonusTypeConfig.DescriptionFromCurrentLanguage()) : (text + (bonusTypeConfig.noPlus ? "" : "+") + num * -1f + bonusTypeConfig.DescriptionFromCurrentLanguage())));
			}
			else if (bonusTypeConfig.flip)
			{
				text = text + "-" + text2 + bonusTypeConfig.DescriptionFromCurrentLanguage();
			}
			else
			{
				text = text + (bonusTypeConfig.noPlus ? "" : "+") + text2 + bonusTypeConfig.DescriptionFromCurrentLanguage();
				if (gs.gameMode == GameMode.demo && itemConfig.bonuses[i].type == BonusType.maxHPPerLevel)
				{
					text = "+" + text2 + " max hp";
				}
			}
			text += text3;
			if (i < itemConfig.bonuses.Length - 1)
			{
				text += "\n";
				if (doubleSpace)
				{
					text += "\n";
				}
			}
		}
		return text;
	}

	public static string[] RandomItemIDsFromPool(ItemPool pool, int amount, string[] forbidden = null)
	{
		string[] array = new string[amount];
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (forbidden != null && forbidden.Length + Data.saveFile.currentGameSave.bannedItems.Count > Data.saveFile.unlockedItems.Count + amount)
		{
			forbidden = null;
		}
		for (int i = 0; i < pool.items.Length; i++)
		{
			if ((pool.items[i].unlockable && !Data.saveFile.unlockedItems.Contains(pool.items[i].ItemId)) || Data.saveFile.currentGameSave.bannedItems.Contains(pool.items[i].ItemId) || (pool.items[i].rare && UnityEngine.Random.Range(0, 2) == 0))
			{
				continue;
			}
			bool flag = false;
			if (forbidden != null)
			{
				for (int j = 0; j < forbidden.Length; j++)
				{
					if (forbidden[j] == pool.items[i].ItemId)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag || (gs.gameMode == GameMode.demo && pool.items[i].unlockable && !ls.unlockableItems_demo.Contains(pool.items[i].ItemId)) || flag)
			{
				continue;
			}
			if (pool.items[i].requirement == ItemRequirement.none)
			{
				list2.Add(i);
				if (Data.saveFile.currentGameSave.favoredItems.Contains(pool.items[i].ItemId))
				{
					list2.Add(i);
				}
			}
			else if (pool.items[i].requirement == ItemRequirement.holy)
			{
				if (Player.HasHoly())
				{
					list2.Add(i);
					if (Data.saveFile.currentGameSave.favoredItems.Contains(pool.items[i].ItemId))
					{
						list2.Add(i);
					}
				}
			}
			else if (pool.items[i].requirement == ItemRequirement.blood && Player.HasBloodEffect())
			{
				list2.Add(i);
				if (Data.saveFile.currentGameSave.favoredItems.Contains(pool.items[i].ItemId))
				{
					list2.Add(i);
				}
			}
		}
		int item = UnityEngine.Random.Range(0, list2.Count);
		list.Add(item);
		string itemId = pool.items[list2[list[0]]].ItemId;
		for (int k = 0; k < amount - 1; k++)
		{
			item = UnityEngine.Random.Range(0, list2.Count);
			while (list.Contains(item) || itemId == pool.items[list2[item]].ItemId)
			{
				item = UnityEngine.Random.Range(0, list2.Count);
			}
			list.Add(item);
		}
		if (Data.saveFile.forcedItemsInNextChoice.Count > 0)
		{
			string text = Data.saveFile.forcedItemsInNextChoice[0];
			bool flag2 = false;
			for (int l = 0; l < list.Count; l++)
			{
				if (pool.items[list2[list[l]]].ItemId == text)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				for (int m = 0; m < list2.Count; m++)
				{
					if (pool.items[list2[m]].ItemId == text)
					{
						list[0] = m;
						flag2 = true;
						break;
					}
				}
			}
			if (flag2)
			{
				Data.saveFile.forcedItemsInNextChoice.RemoveAt(0);
			}
		}
		for (int n = 0; n < array.Length; n++)
		{
			array[n] = pool.items[list2[list[n]]].ItemId;
		}
		return array;
	}

	public static string[] ItemIDsFromPool(ItemPool pool, int[] ids)
	{
		string[] array = new string[ids.Length];
		for (int i = 0; i < ids.Length; i++)
		{
			array[i] = pool.items[ids[0]].ItemId;
		}
		return array;
	}

	public static Vector2 HexAngle(int angleIndex)
	{
		float num = 90 + -angleIndex * 60;
		num *= MathF.PI / 180f;
		return new Vector2(Mathf.Cos(num), Mathf.Sin(num)).normalized;
	}

	public static float SpawnSlotSize()
	{
		return ls.opponentSpawnWidth / (float)ls.opponentSlotsAmount;
	}

	public static float SpawnSlotXPos(int slot)
	{
		return (0f - ls.opponentSpawnWidth) / 2f + SpawnSlotSize() * ((float)slot + 0.5f);
	}

	public static float TotalSpawnAreaLength()
	{
		return CurrentLevelConfig().segmentLength - ls.opponentDistanceFromSegmentStart - ls.opponentDistanceFromSegmentEnd;
	}

	public static float SpawnIncrementLength()
	{
		return TotalSpawnAreaLength() / (float)ls.opponentSpawnIncrementCount;
	}

	public static int Sum(List<int> list)
	{
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num += list[i];
		}
		return num;
	}

	public static float Sum(List<float> list)
	{
		float num = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			num += list[i];
		}
		return num;
	}

	public static float Average(List<float> list)
	{
		float num = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			num += list[i];
		}
		return num / (float)list.Count;
	}

	public static string ToTimeText(float timeInSeconds)
	{
		int num = 0;
		int num2 = 0;
		float num3;
		for (num3 = timeInSeconds; num3 >= 3600f; num3 -= 3600f)
		{
			num++;
		}
		while (num3 >= 60f)
		{
			num2++;
			num3 -= 60f;
		}
		if (num <= 0 && num2 <= 0)
		{
			return "Less than 1min";
		}
		return num + "h " + num2 + "min";
	}

	public static string OpponentLoreNameFromOpponentID(string opponentID)
	{
		for (int i = 0; i < ls.levels.Length; i++)
		{
			for (int j = 0; j < ls.levels[i].bestiaryParameters.Length; j++)
			{
				if (ls.levels[i].bestiaryParameters[j].dataName == opponentID)
				{
					return TranslationFromKey(ls.levels[i].bestiaryParameters[j].opponentName);
				}
			}
		}
		for (int k = 0; k < gs.specialBestiaryParameters.Length; k++)
		{
			if (gs.specialBestiaryParameters[k].dataName == opponentID)
			{
				return TranslationFromKey(gs.specialBestiaryParameters[k].opponentName);
			}
		}
		Console.I.LogError("No opponent found for id " + opponentID);
		return "NULL";
	}

	public static bool LevelIsInHistoricalOrder()
	{
		switch (Data.saveFile.currentGameSave.currentLevel)
		{
		case 0:
			if (Data.saveFile.currentGameSave.currentStage == 3)
			{
				return true;
			}
			return false;
		case 1:
			if (Data.saveFile.currentGameSave.currentStage == 0)
			{
				return true;
			}
			return false;
		case 2:
			if (Data.saveFile.currentGameSave.currentStage == 2)
			{
				return true;
			}
			return false;
		case 3:
			if (Data.saveFile.currentGameSave.currentStage == 4)
			{
				return true;
			}
			return false;
		case 4:
			if (Data.saveFile.currentGameSave.currentStage == 1)
			{
				return true;
			}
			return false;
		default:
			return false;
		}
	}

	public static bool InHistoricalSequence()
	{
		if (gs.customStart)
		{
			return false;
		}
		if (Data.saveFile.currentGameSave.currentStage == 5 && (bool)MainManager.I)
		{
			return false;
		}
		for (int i = 0; i < 5; i++)
		{
			if (i > Data.saveFile.currentGameSave.currentStage)
			{
				return true;
			}
			if (Data.saveFile.currentGameSave.playedLevels.Count <= i)
			{
				return false;
			}
			switch (i)
			{
			case 0:
				if (Data.saveFile.currentGameSave.playedLevels[i] != 1)
				{
					return false;
				}
				break;
			case 1:
				if (Data.saveFile.currentGameSave.playedLevels[i] != 4)
				{
					return false;
				}
				break;
			case 2:
				if (Data.saveFile.currentGameSave.playedLevels[i] != 2)
				{
					return false;
				}
				break;
			case 3:
				if (Data.saveFile.currentGameSave.playedLevels[i] != 0)
				{
					return false;
				}
				break;
			case 4:
				if (Data.saveFile.currentGameSave.playedLevels[i] != 3)
				{
					return false;
				}
				break;
			}
		}
		return true;
	}

	public static bool HistoricalSequenceComplete()
	{
		if (Data.saveFile.currentGameSave.currentStage == 5 && InHistoricalSequence())
		{
			return true;
		}
		return false;
	}
}
