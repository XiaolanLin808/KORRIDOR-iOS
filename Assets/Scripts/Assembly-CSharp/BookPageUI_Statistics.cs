using System.Globalization;
using TMPro;
using UnityEngine;

public class BookPageUI_Statistics : BookPageUI
{
	[SerializeField]
	private TextMeshProUGUI tm_statistics;

	[SerializeField]
	private TextMeshProUGUI tm_values;

	public override void Display()
	{
		base.Display();
		tm_statistics.text = "";
		tm_values.text = "";
		tm_statistics.text += R.TranslationFromKey("Play time: ");
		tm_statistics.text += "\n";
		if (Data.saveFile.TotalPlayTime > 0f)
		{
			tm_values.text += R.ToTimeText(Data.saveFile.TotalPlayTime);
		}
		else
		{
			tm_values.text += "N/A";
		}
		tm_values.text += "\n";
		if (R.gs.gameMode != GameMode.demo)
		{
			tm_statistics.text += R.TranslationFromKey("Best distance: ");
			tm_statistics.text += "\n";
			TextMeshProUGUI textMeshProUGUI = tm_values;
			textMeshProUGUI.text = textMeshProUGUI.text + Data.saveFile.bestDistanceTraveled.ToString("F0", CultureInfo.InvariantCulture) + " meters";
			tm_values.text += "\n";
		}
		tm_statistics.text += R.TranslationFromKey("Highest win streak: ");
		tm_statistics.text += "\n";
		tm_values.text += Data.saveFile.bestWinStreak;
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Deaths: ");
		tm_statistics.text += "\n";
		tm_values.text += Data.saveFile.defeat;
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Most lethal enemy: ");
		tm_statistics.text += "\n";
		if (Analytics.GetMostLethalEnemy() == "None")
		{
			tm_values.text += "none";
		}
		else
		{
			tm_values.text += R.OpponentLoreNameFromOpponentID(Analytics.GetMostLethalEnemy());
		}
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Total enemies killed: ");
		tm_statistics.text += "\n";
		tm_values.text += Data.saveFile.totalEnemyKilled;
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Highest damage dealt: ");
		tm_statistics.text += "\n";
		tm_values.text += Data.saveFile.highestDamageDealt;
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Favorite gem: ");
		tm_statistics.text += "\n";
		tm_values.text += Analytics.GetMostPopularGemDesc();
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Most banned rune: ");
		tm_statistics.text += "\n";
		tm_values.text += Analytics.GetTopBannedRunesNames();
		tm_values.text += "\n";
		tm_statistics.text += R.TranslationFromKey("Favorite runes: ");
		tm_statistics.text += "\n";
		tm_values.text += Analytics.GetTop3RunesNames();
		tm_values.text += "\n";
	}
}
