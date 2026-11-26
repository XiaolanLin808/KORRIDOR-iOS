using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_Trivia : BookPageUI
{
	[SerializeField]
	private RevealedContent revealedContent_simpleText;

	[SerializeField]
	private RevealedContent revealedContent_simplePicture;

	[SerializeField]
	private RevealedContent revealedContent_pt_text;

	[SerializeField]
	private RevealedContent revealedContent_pt_picture;

	[SerializeField]
	private GameObject[] parents;

	private string currentTriviaID;

	private int currentType;

	[SerializeField]
	private TextMeshProUGUI tm_instructions;

	[SerializeField]
	private GameObject hoverButton;

	private BookPageConfig currentConfig;

	[SerializeField]
	private Button button_bonus;

	[SerializeField]
	private Image image_bonus;

	[SerializeField]
	private TextMeshProUGUI tm_bonus;

	[SerializeField]
	private Sprite treasureSprite;

	[SerializeField]
	private Sprite coinSprite;

	[SerializeField]
	private Sprite lootSprite;

	[SerializeField]
	private Sprite enemySprite;

	[SerializeField]
	private Sprite joanSprite;

	private bool hoveredBonus;

	public override void DisplayUpdate()
	{
		base.DisplayUpdate();
		if (!parent.activeInHierarchy || !Data.saveFile.unlockedTrivia.Contains(currentTriviaID))
		{
			return;
		}
		if (Data.saveFile.drawnTrivia.Contains(currentTriviaID) || R.gs.unlockBook)
		{
			image_bonus.color = new Color(1f, 1f, 1f, hoveredBonus ? 1f : 0.7f);
			return;
		}
		switch (currentType)
		{
		case 0:
			if (revealedContent_simpleText.stage == 2)
			{
				Draw();
			}
			break;
		case 1:
			if (revealedContent_simplePicture.stage == 2)
			{
				Draw();
			}
			break;
		case 2:
			if (revealedContent_pt_picture.stage == 2 && revealedContent_pt_text.stage == 2)
			{
				Draw();
			}
			break;
		}
	}

	public void HoverBonusIcon()
	{
		hoveredBonus = true;
		tm_bonus.gameObject.SetActive(value: true);
		TextTyper.I.TypeText(tm_bonus);
	}

	public void StopHoverBonusIcon()
	{
		hoveredBonus = false;
		tm_bonus.gameObject.SetActive(value: false);
	}

	public void Hover()
	{
		if (!Data.saveFile.unlockedTrivia.Contains(currentConfig.triviaID))
		{
			tm_instructions.gameObject.SetActive(value: true);
			TextTyper.I.TypeText(tm_instructions);
		}
	}

	public void StopHovering()
	{
		tm_instructions.gameObject.SetActive(value: false);
	}

	private void Draw()
	{
		StopHovering();
		Data.saveFile.drawnTrivia.Add(currentTriviaID);
		BookManagerUI.I.RefreshNavigationElements();
		bool flag = false;
		for (int i = 0; i < R.ls.shops.Length; i++)
		{
			for (int j = 0; j < R.ls.shops[i].offeredItems.Length; j++)
			{
				if (R.ls.shops[i].offeredItems[j].requiredTrivia == currentTriviaID)
				{
					tm_bonus.text = R.TranslationFromKey("unlocked item:") + " " + R.ls.shops[i].offeredItems[j].ItemNameTranslated();
					image_bonus.sprite = R.ls.shops[i].offeredItems[j].sprite;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag)
		{
			switch (currentTriviaID)
			{
			case "A9":
			case "A1":
			case "A3":
			case "B1":
			case "B5":
			case "B4":
			case "C9":
			case "C12":
			case "C1":
			case "C8":
			case "D7":
			case "E1":
			case "E2":
			case "O11":
			case "O8":
			case "O7":
			case "O9":
			case "O4":
			case "010":
			case "S1":
			case "S2":
			case "S3":
			case "S4":
			case "S5":
			case "S6":
				tm_bonus.text = R.TranslationFromKey("New treasures can be found in the Catacombs");
				image_bonus.sprite = treasureSprite;
				break;
			case "O1":
			case "O3":
			case "A2":
			case "B8":
			case "C4":
			case "C6":
			case "D11":
			case "E3":
			case "E8":
			case "D6":
			case "D9":
			case "O2":
			case "A8":
			case "B7":
			case "C5":
			case "O6":
				tm_bonus.text = R.TranslationFromKey("Boss awards +100 gold");
				image_bonus.sprite = lootSprite;
				break;
			case "A6":
			case "B2":
			case "C3":
			case "D2":
			case "C11":
			case "O5":
				tm_bonus.text = R.TranslationFromKey("An enemy variant invades the level");
				image_bonus.sprite = enemySprite;
				break;
			case "M1":
				tm_bonus.text = R.TranslationFromKey("Mining Company Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[0].opponentSprite;
				break;
			case "M2":
				tm_bonus.text = R.TranslationFromKey("Great Company Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[1].opponentSprite;
				break;
			case "M3":
				tm_bonus.text = R.TranslationFromKey("Genoan Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[2].opponentSprite;
				break;
			case "M4":
				tm_bonus.text = R.TranslationFromKey("Indulged Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[3].opponentSprite;
				break;
			case "M5":
				tm_bonus.text = R.TranslationFromKey("Brabançon Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[4].opponentSprite;
				break;
			case "M6":
				tm_bonus.text = R.TranslationFromKey("Swiss Imp") + R.TranslationFromKey(" spawn chance x2");
				image_bonus.sprite = R.gs.specialBestiaryParameters[5].opponentSprite;
				break;
			case "A4":
				tm_bonus.text = R.TranslationFromKey("You may now find golden coins in the Catacombs");
				image_bonus.sprite = coinSprite;
				break;
			case "E6":
				tm_bonus.text = R.TranslationFromKey("Joan is worth 400g more and has more health");
				image_bonus.sprite = joanSprite;
				break;
			}
		}
		image_bonus.transform.localScale = Vector3.one * 2f;
		image_bonus.transform.DOScale(Vector3.one, 0.3f);
		SoundManager.PlaySound("Favor");
		Data.Save();
	}

	public void DisplayPage(BookPageConfig config)
	{
		Display();
		TextTyper.I.CancelTypeOperations();
		currentTriviaID = config.triviaID;
		currentType = config.id;
		if (config.sprite != null)
		{
			if (config.id == 1)
			{
				revealedContent_simplePicture.SetSprite(config.sprite);
			}
			else if (config.id == 2)
			{
				revealedContent_pt_picture.SetSprite(config.sprite);
			}
		}
		currentConfig = config;
		string text = R.TranslationFromKey("You do not know how to unlock this yet");
		switch (config.triviaID)
		{
		case "A8":
			if (Data.saveFile.LevelStatsByLevelID(0).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Philip the Fair") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		case "B7":
			if (Data.saveFile.LevelStatsByLevelID(1).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Hugh of Semur") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		case "C5":
			if (Data.saveFile.LevelStatsByLevelID(2).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Simon and Amaury") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		case "D6":
			if (Data.saveFile.LevelStatsByLevelID(4).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Bernard of Clairvaux") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		case "E9":
			if (Data.saveFile.LevelStatsByLevelID(3).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Philip and Joan") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		case "O2":
			if (Data.saveFile.LevelStatsByLevelID(5).GetStat(LevelStatType.bossGoldObtained) > 0f)
			{
				text = R.TranslationFromKey("Slay") + " " + R.TranslationFromKey("Sloth") + " x5 " + R.TranslationFromKey("to unlock this memory");
			}
			break;
		}
		if (config.triviaID.Contains("S"))
		{
			if (Data.saveFile.playedOnce)
			{
				text = R.TranslationFromKey("This painting is lost in the Catacombs");
			}
		}
		else if (config.triviaID.Contains("M"))
		{
			for (int i = 0; i < R.gs.specialBestiaryParameters.Length; i++)
			{
				if (R.gs.specialBestiaryParameters[i].triviaName == config.triviaID && Analytics.KilledEnemyList.ContainsKey(R.gs.specialBestiaryParameters[i].dataName))
				{
					text = R.TranslationFromKey("Slay") + " " + R.gs.specialBestiaryParameters[i].killGoal + " " + R.TranslationFromKey(R.gs.specialBestiaryParameters[i].opponentName) + " " + R.TranslationFromKey("to unlock this memory");
					break;
				}
			}
		}
		else
		{
			for (int j = 0; j < R.ls.levels.Length; j++)
			{
				bool flag = false;
				for (int k = 0; k < R.ls.levels[j].bestiaryParameters.Length; k++)
				{
					if (R.ls.levels[j].bestiaryParameters[k].triviaName == config.triviaID && Analytics.KilledEnemyList.ContainsKey(R.ls.levels[j].bestiaryParameters[k].dataName))
					{
						text = R.TranslationFromKey("Slay") + " " + R.ls.levels[j].bestiaryParameters[k].killGoal + " " + R.TranslationFromKey(R.ls.levels[j].bestiaryParameters[k].opponentName) + "s " + R.TranslationFromKey("to unlock this memory");
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
				for (int l = 0; l < R.ls.levels[j].statConfigs.Length; l++)
				{
					if (R.ls.levels[j].statConfigs[l].triviaName == config.triviaID && Data.saveFile.LevelStatsByLevelID(j).GetStat(R.ls.levels[j].statConfigs[l].type) > 0f)
					{
						string text2 = R.TranslationFromKey("Level" + (j + 1) + "_Feat" + (l + 1));
						text2 = text2.ToLower();
						text2 = text2.Remove(text2.Length - 1);
						text = R.TranslationFromKey("Get") + " " + R.ls.levels[j].statConfigs[l].max + " " + text2 + " " + R.TranslationFromKey("to unlock this memory");
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		if (Data.saveFile.language == Language.russian)
		{
			text = "";
		}
		tm_instructions.text = text;
		tm_instructions.gameObject.SetActive(value: false);
		revealedContent_simpleText.SetHidden();
		revealedContent_simplePicture.SetHidden();
		revealedContent_pt_text.SetHidden();
		revealedContent_pt_picture.SetHidden();
		revealedContent_simpleText.gameObject.SetActive(value: false);
		revealedContent_simplePicture.gameObject.SetActive(value: false);
		revealedContent_pt_text.gameObject.SetActive(value: false);
		revealedContent_pt_picture.gameObject.SetActive(value: false);
		for (int m = 0; m < parents.Length; m++)
		{
			parents[m].SetActive(value: false);
		}
		hoverButton.SetActive(value: true);
		switch (config.id)
		{
		case 0:
			parents[0].SetActive(value: true);
			revealedContent_simpleText.gameObject.SetActive(value: true);
			break;
		case 1:
			parents[1].SetActive(value: true);
			revealedContent_simplePicture.gameObject.SetActive(value: true);
			break;
		case 2:
			revealedContent_pt_text.gameObject.SetActive(value: true);
			revealedContent_pt_picture.gameObject.SetActive(value: true);
			parents[2].SetActive(value: true);
			break;
		}
		tm_bonus.text = "";
		tm_bonus.gameObject.SetActive(value: false);
		image_bonus.color = new Color(0f, 0f, 0f, 0f);
		if (!Data.saveFile.unlockedTrivia.Contains(config.triviaID) && !R.gs.unlockBook)
		{
			return;
		}
		hoverButton.SetActive(value: false);
		bool flag2 = Data.saveFile.drawnTrivia.Contains(config.triviaID) || R.gs.unlockBook;
		tm_bonus.text = "";
		if (flag2)
		{
			bool flag3 = false;
			for (int n = 0; n < R.ls.shops.Length; n++)
			{
				for (int num = 0; num < R.ls.shops[n].offeredItems.Length; num++)
				{
					if (R.ls.shops[n].offeredItems[num].requiredTrivia == config.triviaID)
					{
						tm_bonus.text = R.TranslationFromKey("Unlocked item:") + " " + R.ls.shops[n].offeredItems[num].ItemNameTranslated();
						image_bonus.sprite = R.ls.shops[n].offeredItems[num].sprite;
						flag3 = true;
						break;
					}
				}
				if (flag3)
				{
					break;
				}
			}
			if (!flag3)
			{
				switch (config.triviaID)
				{
				case "A9":
				case "A1":
				case "A3":
				case "B1":
				case "B5":
				case "B4":
				case "C9":
				case "C12":
				case "C1":
				case "C8":
				case "D7":
				case "E1":
				case "E2":
				case "O11":
				case "O8":
				case "O7":
				case "O9":
				case "O4":
				case "010":
				case "S1":
				case "S2":
				case "S3":
				case "S4":
				case "S5":
				case "S6":
					tm_bonus.text = R.TranslationFromKey("New treasures can be found in the Catacombs");
					image_bonus.sprite = treasureSprite;
					break;
				case "O1":
				case "O3":
				case "A2":
				case "B8":
				case "C4":
				case "C6":
				case "D11":
				case "E3":
				case "E8":
				case "D6":
				case "D9":
				case "O2":
				case "A8":
				case "B7":
				case "C5":
				case "O6":
					tm_bonus.text = R.TranslationFromKey("Boss awards +100 gold");
					image_bonus.sprite = lootSprite;
					break;
				case "A6":
				case "B2":
				case "C3":
				case "D2":
				case "C11":
				case "O5":
					tm_bonus.text = R.TranslationFromKey("An enemy variant invades the level");
					image_bonus.sprite = enemySprite;
					break;
				case "M1":
					tm_bonus.text = R.TranslationFromKey("Mining Company Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[0].opponentSprite;
					break;
				case "M2":
					tm_bonus.text = R.TranslationFromKey("Great Company Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[1].opponentSprite;
					break;
				case "M3":
					tm_bonus.text = R.TranslationFromKey("Genoan Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[2].opponentSprite;
					break;
				case "M4":
					tm_bonus.text = R.TranslationFromKey("Indulged Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[3].opponentSprite;
					break;
				case "M5":
					tm_bonus.text = R.TranslationFromKey("Brabançon Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[4].opponentSprite;
					break;
				case "M6":
					tm_bonus.text = R.TranslationFromKey("Swiss Imp") + R.TranslationFromKey(" spawn chance x2");
					image_bonus.sprite = R.gs.specialBestiaryParameters[5].opponentSprite;
					break;
				case "A4":
					tm_bonus.text = R.TranslationFromKey("You may now find golden coins in the Catacombs");
					image_bonus.sprite = coinSprite;
					break;
				case "E6":
					tm_bonus.text = R.TranslationFromKey("Joan is worth 400g more and has more health");
					image_bonus.sprite = joanSprite;
					break;
				}
			}
		}
		switch (config.id)
		{
		case 0:
			revealedContent_simpleText.tm_revealed.text = R.TranslationFromKey("Trivia" + config.triviaID);
			if (flag2 || R.gs.unlockBook)
			{
				revealedContent_simpleText.SetRevealed();
			}
			else
			{
				revealedContent_simpleText.SetAvailable();
			}
			break;
		case 1:
			revealedContent_simplePicture.tm_signature.text = R.TranslationFromKey("Title" + config.triviaID);
			if (flag2 || R.gs.unlockBook)
			{
				revealedContent_simplePicture.SetRevealed();
			}
			else
			{
				revealedContent_simplePicture.SetAvailable();
			}
			break;
		case 2:
			revealedContent_pt_text.tm_revealed.text = R.TranslationFromKey("Trivia" + config.triviaID);
			revealedContent_pt_picture.tm_signature.text = R.TranslationFromKey("Title" + config.triviaID);
			if (flag2 || R.gs.unlockBook)
			{
				revealedContent_pt_picture.SetRevealed();
				revealedContent_pt_text.SetRevealed();
			}
			else
			{
				revealedContent_pt_picture.SetAvailable();
				revealedContent_pt_text.SetAvailable();
			}
			break;
		}
	}
}
