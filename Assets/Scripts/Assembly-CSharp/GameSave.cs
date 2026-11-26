using System;
using System.Collections.Generic;

[Serializable]
public class GameSave
{
	public bool started;

	public int currentCatacombsMenu = -1;

	public int currentLevel;

	public int currentStage;

	public float hp;

	public float gold;

	public int totalGold;

	public int marks;

	public int rerolls;

	public int goldenImpsBonus;

	public int permanentGoldenImpBonus;

	public bool sleeping;

	public List<string> itemIDs = new List<string>();

	public List<string> mercenaries = new List<string>();

	public List<string> bannedItems = new List<string>();

	public List<string> favoredItems = new List<string>();

	public List<int> playedLevels = new List<int>();

	public List<CatacombsTreasureSpotData> treasureSpotData = new List<CatacombsTreasureSpotData>();

	public bool treasuresGenerated;

	public List<int> bossScrolls = new List<int>();

	public float totalDistance;

	public GameSave()
	{
		itemIDs = new List<string>();
	}

	public GameSave(GameSave copied)
	{
		currentCatacombsMenu = copied.currentCatacombsMenu;
		currentLevel = copied.currentLevel;
		currentStage = copied.currentStage;
		gold = copied.gold;
		marks = copied.marks;
		hp = copied.hp;
		totalGold = copied.totalGold;
		itemIDs = new List<string>();
		for (int i = 0; i < copied.itemIDs.Count; i++)
		{
			itemIDs.Add(copied.itemIDs[i]);
		}
		totalDistance = copied.totalDistance;
		mercenaries = new List<string>();
		for (int j = 0; j < copied.mercenaries.Count; j++)
		{
			mercenaries.Add(copied.mercenaries[j]);
		}
		goldenImpsBonus = copied.goldenImpsBonus;
		permanentGoldenImpBonus = copied.permanentGoldenImpBonus;
		started = copied.started;
		treasureSpotData = new List<CatacombsTreasureSpotData>();
		for (int k = 0; k < copied.treasureSpotData.Count; k++)
		{
			treasureSpotData.Add(new CatacombsTreasureSpotData(copied.treasureSpotData[k]));
		}
		treasuresGenerated = copied.treasuresGenerated;
		rerolls = copied.rerolls;
		bannedItems = new List<string>();
		for (int l = 0; l < copied.bannedItems.Count; l++)
		{
			bannedItems.Add(copied.bannedItems[l]);
		}
		favoredItems = new List<string>();
		for (int m = 0; m < copied.bannedItems.Count; m++)
		{
			favoredItems.Add(copied.bannedItems[m]);
		}
		playedLevels = new List<int>();
		for (int n = 0; n < copied.playedLevels.Count; n++)
		{
			playedLevels.Add(copied.playedLevels[n]);
		}
		bossScrolls = new List<int>();
		for (int num = 0; num < copied.bossScrolls.Count; num++)
		{
			bossScrolls.Add(copied.bossScrolls[num]);
		}
	}
}
