using System;

[Serializable]
public class LevelStatData
{
	public int levelID;

	public LevelStatConfig config;

	public float count;

	public bool drawn;

	public bool Drawn()
	{
		if (R.gs.unlockBook)
		{
			return true;
		}
		return drawn;
	}

	public float Count()
	{
		if (R.gs.unlockBook)
		{
			return config.max;
		}
		if (config.type == LevelStatType.itemsUnlocked)
		{
			int num = 0;
			for (int i = 0; i < R.ls.levels[levelID].UnlockableItems().Length; i++)
			{
				for (int j = 0; j < Data.saveFile.unlockedItems.Count; j++)
				{
					if (Data.saveFile.unlockedItems[j] == R.ls.levels[levelID].UnlockableItems()[i])
					{
						num++;
					}
				}
			}
			return num;
		}
		return count;
	}

	public LevelStatData(int level, LevelStatConfig _config)
	{
		levelID = level;
		config = _config;
	}
}
