using TMPro;
using UnityEngine;

public class BookPageUI_Level : BookPageUI
{
	[SerializeField]
	private TextMeshProUGUI tm_levelName;

	[SerializeField]
	private TextMeshProUGUI tm_levelIndex;

	[SerializeField]
	private TextMeshProUGUI tm_levelIndex_ru;

	[SerializeField]
	private TextMeshProUGUI tm_statHeader;

	public TextMeshProUGUI tm_stat;

	[SerializeField]
	private GameObject demoInstructions;

	private int levelID;

	public int currentStatID = -1;

	public void DisplayLevel(int _levelID)
	{
		Display();
		levelID = _levelID;
		tm_levelName.text = "";
		tm_levelIndex.text = "";
		tm_levelIndex_ru.text = "";
		StopDisplayingStat();
		if (R.gs.gameMode == GameMode.demo)
		{
			demoInstructions.SetActive(value: true);
			return;
		}
		demoInstructions.SetActive(value: false);
		if (Data.saveFile.LevelStatsByLevelID(levelID).stats[0].Count() <= 0f)
		{
			tm_levelIndex.text = "???";
			tm_stat.text = R.TranslationFromKey("Enter this level to start drawing");
			return;
		}
		tm_levelName.text = R.TranslationFromKey("CityName_" + (levelID + 1));
		bool flag = false;
		switch (_levelID)
		{
		case 0:
			if (Data.saveFile.bookOrder[3] == 0)
			{
				flag = true;
			}
			break;
		case 1:
			if (Data.saveFile.bookOrder[0] == 1)
			{
				flag = true;
			}
			break;
		case 2:
			if (Data.saveFile.bookOrder[1] == 2)
			{
				flag = true;
			}
			break;
		case 3:
			if (Data.saveFile.bookOrder[4] == 3)
			{
				flag = true;
			}
			break;
		case 4:
			if (Data.saveFile.bookOrder[2] == 4)
			{
				flag = true;
			}
			break;
		}
		if (_levelID != 5)
		{
			if (Data.saveFile.language == Language.russian)
			{
				tm_levelIndex.text = R.TranslationFromKey("year");
				tm_levelIndex_ru.text = (flag ? R.ls.levels[levelID].historicalSequenceYear.ToString() : R.ls.levels[levelID].associatedYear.ToString());
			}
			else
			{
				tm_levelIndex.text = R.TranslationFromKey("year") + " " + (flag ? R.ls.levels[levelID].historicalSequenceYear : R.ls.levels[levelID].associatedYear);
			}
		}
	}

	public void StopDisplayingStat(int statID = -1)
	{
		if (statID < 0 || !(Data.saveFile.LevelStatsByLevelID(levelID).stats[statID].Count() <= 0f))
		{
			tm_statHeader.text = "";
			tm_stat.text = "";
			currentStatID = -1;
		}
	}

	public void DisplayStat(int statID)
	{
		LevelStatData levelStatData = Data.saveFile.LevelStatsByLevelID(levelID).stats[statID];
		if (!(levelStatData.Count() <= 0f))
		{
			SoundManager.PlaySound("Hover");
			if (!levelStatData.Drawn())
			{
				currentStatID = statID;
				tm_stat.text = R.TranslationFromKey("Click to draw");
			}
			else if (levelStatData.Count() >= (float)levelStatData.config.max && levelStatData.config.triviaName != "" && !Data.saveFile.unlockedTrivia.Contains(levelStatData.config.triviaName) && R.gs.gameMode != GameMode.demo)
			{
				currentStatID = statID;
				tm_stat.text = R.TranslationFromKey("Click to gain knowledge");
			}
			else
			{
				currentStatID = statID;
				tm_statHeader.text = R.TranslationFromKey("Level" + (levelID + 1) + "_Feat" + (currentStatID + 1));
				tm_stat.text = levelStatData.Count() + "/" + levelStatData.config.max;
			}
		}
	}
}
