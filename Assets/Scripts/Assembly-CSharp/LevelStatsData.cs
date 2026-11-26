using System;

[Serializable]
public class LevelStatsData
{
	public int levelID;

	public bool titleRevealed;

	public LevelStatData[] stats;

	public LevelStatsData(int level, LevelStatConfig[] configs)
	{
		levelID = level;
		stats = new LevelStatData[configs.Length];
		for (int i = 0; i < configs.Length; i++)
		{
			stats[i] = new LevelStatData(level, configs[i]);
		}
	}

	public float GetStat(LevelStatType type)
	{
		for (int i = 0; i < stats.Length; i++)
		{
			if (stats[i].config.type == type)
			{
				return stats[i].count;
			}
		}
		return 0f;
	}

	public void TryGainStat(float amount, LevelStatType type)
	{
		for (int i = 0; i < stats.Length; i++)
		{
			if (stats[i].config.type == type)
			{
				stats[i].count += amount;
				break;
			}
		}
	}
}
