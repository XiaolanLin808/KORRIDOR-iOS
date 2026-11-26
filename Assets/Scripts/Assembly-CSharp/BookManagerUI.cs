using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BookManagerUI : MonoBehaviour
{
	public static BookManagerUI I;

	[SerializeField]
	private BookPageConfig[] pages_demo;

	[SerializeField]
	private BookPageConfig[] pages_intro;

	[SerializeField]
	private BookPageConfig[] pages_anagni;

	[SerializeField]
	private BookPageConfig[] pages_cluny;

	[SerializeField]
	private BookPageConfig[] pages_toulouse;

	[SerializeField]
	private BookPageConfig[] pages_marseille;

	[SerializeField]
	private BookPageConfig[] pages_inab;

	[SerializeField]
	private BookPageConfig[] pages_sorbonne;

	[SerializeField]
	private BookPageConfig[] pages_statistics;

	private BookPageConfig[] pages;

	public GameObject parent;

	[SerializeField]
	private BookPageUI_Intro page_intro;

	[SerializeField]
	private BookPageUI_Progression page_progression;

	[SerializeField]
	private BookPageUI_Collection page_collection;

	[SerializeField]
	private BookPageUI_Effects page_effects;

	[SerializeField]
	private BookPageUI_Trivia page_trivia_left;

	[SerializeField]
	private BookPageUI_Trivia page_trivia_right;

	public BookPageUI_Level page_level;

	public BookPageUI_Bestiary page_bestiary;

	[SerializeField]
	private BookPageUI_BossBestiary[] pages_bossBestiary;

	[SerializeField]
	private BookPageUI_Statistics page_statistics;

	[SerializeField]
	private BookPageUI_Drawing page_drawing;

	[SerializeField]
	private BookPageUI page_demoOutro;

	[SerializeField]
	private GameObject nextButton;

	[SerializeField]
	private GameObject previousButton;

	[SerializeField]
	private BookShortcutUI shortcutTemplate;

	public Transform shortcutParent;

	private List<BookShortcutUI> shortcuts;

	[SerializeField]
	private Image image_pages;

	[SerializeField]
	private GameObject leftNew;

	[SerializeField]
	private GameObject rightNew;

	[SerializeField]
	private float shortcutDistance;

	[SerializeField]
	private Color color_pages;

	public Color color_specialBestiaryFrame;

	private int pageCount;

	[SerializeField]
	private Image image_page_left;

	[SerializeField]
	private Image image_page_right;

	[SerializeField]
	private Sprite[] sprites_page_left;

	[SerializeField]
	private Sprite[] sprites_page_right;

	private bool leftCornerHovered;

	private bool rightCornerHovered;

	private float pageTutorialT;

	private bool flip;

	private bool neverDisplayed;

	private List<int> newPages = new List<int>();

	private void Awake()
	{
		I = this;
	}

	public void Initialize()
	{
		SetPages();
		CreateShortcuts();
		RefreshShortcutNovelty();
		leftNew.SetActive(value: false);
		rightNew.SetActive(value: false);
		if (!Data.saveFile.playedOnce && !R.gs.customStart)
		{
			neverDisplayed = true;
		}
		pageCount = 0;
		Hide(sound: false);
	}

	private void Update()
	{
		if (!parent.activeInHierarchy)
		{
			return;
		}
		if (!CanGoToPreviousPage())
		{
			image_page_left.sprite = sprites_page_left[0];
		}
		else
		{
			if (leftCornerHovered)
			{
				image_page_left.sprite = sprites_page_left[2];
			}
			else
			{
				image_page_left.sprite = sprites_page_left[1];
			}
			if (In.LeftPressed())
			{
				ClickPreviousPage();
			}
		}
		if (!CanGoToNextPage())
		{
			image_page_right.sprite = sprites_page_right[0];
		}
		else
		{
			if (rightCornerHovered)
			{
				image_page_right.sprite = sprites_page_right[2];
			}
			else if (!Data.saveFile.playedOnce && pageCount < 2)
			{
				pageTutorialT -= Time.deltaTime;
				if (pageTutorialT <= 0f)
				{
					pageTutorialT++;
					image_page_right.sprite = sprites_page_right[flip ? 1 : 2];
					flip = !flip;
				}
			}
			else
			{
				image_page_right.sprite = sprites_page_right[1];
			}
			if (In.RightPressed())
			{
				ClickNextPage();
			}
		}
		RefreshPageButtons();
		if (pageCount == 0)
		{
			page_progression.DisplayUpdate();
			return;
		}
		page_bestiary.DisplayUpdate();
		pages_bossBestiary[0].DisplayUpdate();
		pages_bossBestiary[1].DisplayUpdate();
		pages_bossBestiary[2].DisplayUpdate();
		pages_bossBestiary[3].DisplayUpdate();
		pages_bossBestiary[4].DisplayUpdate();
		pages_bossBestiary[5].DisplayUpdate();
		page_trivia_left.DisplayUpdate();
		page_trivia_right.DisplayUpdate();
		page_drawing.DisplayUpdate();
	}

	private BookPageConfig[] CurrentPages()
	{
		if (R.gs.gameMode == GameMode.demo)
		{
			return pages_demo;
		}
		return pages;
	}

	private void CreateShortcuts()
	{
		shortcutTemplate.gameObject.SetActive(value: false);
		if (R.gs.gameMode == GameMode.demo || (!Data.saveFile.playedOnce && !R.gs.unlockBook))
		{
			return;
		}
		shortcutTemplate.gameObject.SetActive(value: true);
		shortcuts = new List<BookShortcutUI>();
		int num = 0;
		for (int i = 0; i < CurrentPages().Length; i++)
		{
			string text = "";
			if (!CurrentPages()[i].shortcut)
			{
				continue;
			}
			Color color = new Color(0.65f, 0.55f, 0.4f, 1f);
			int levelID = -1;
			if (CurrentPages()[i].type == BookPageType.level)
			{
				if (Data.saveFile.LevelStatsByLevelID(CurrentPages()[i].id).stats[0].Count() <= 0f && !R.gs.unlockBook)
				{
					continue;
				}
				color = R.ls.levels[CurrentPages()[i].id].shortcutColor_progression;
				levelID = CurrentPages()[i].id;
				text = "CityName_" + (CurrentPages()[i].id + 1);
			}
			else
			{
				text = CurrentPages()[i].title;
			}
			BookShortcutUI component = Object.Instantiate(shortcutTemplate, shortcutParent).GetComponent<BookShortcutUI>();
			component.levelID = levelID;
			component.pageCount = i;
			component.tm_level.text = R.TranslationFromKey(text);
			component.RemoveNew();
			component.image_color.color = color;
			component.gameObject.SetActive(value: true);
			component.rt.anchoredPosition = new Vector2(0f, (float)num * -60f);
			component.SetBasePos();
			shortcuts.Add(component);
			num++;
		}
		shortcutTemplate.gameObject.SetActive(value: false);
	}

	public void Display()
	{
		parent.SetActive(value: true);
		SoundManager.PlaySound("Book_Open");
		page_progression.Display();
		page_progression.Hide();
		if (!Data.saveFile.playedOnce)
		{
			if (neverDisplayed)
			{
				neverDisplayed = false;
				MenuManager.I.waitingForTutorialBookClosing = true;
				pageCount = 0;
			}
			else
			{
				pageCount = 2;
			}
		}
		else
		{
			pageCount = 2;
		}
		SetPages();
		PickDisplay();
	}

	private void SetPages()
	{
		List<BookPageConfig> list = new List<BookPageConfig>();
		for (int i = 0; i < pages_intro.Length; i++)
		{
			list.Add(pages_intro[i]);
		}
		for (int j = 0; j < 6; j++)
		{
			switch (Data.saveFile.bookOrder[j])
			{
			case 0:
			{
				for (int n = 0; n < pages_anagni.Length; n++)
				{
					list.Add(pages_anagni[n]);
				}
				break;
			}
			case 1:
			{
				for (int num2 = 0; num2 < pages_cluny.Length; num2++)
				{
					list.Add(pages_cluny[num2]);
				}
				break;
			}
			case 2:
			{
				for (int l = 0; l < pages_toulouse.Length; l++)
				{
					list.Add(pages_toulouse[l]);
				}
				break;
			}
			case 3:
			{
				for (int num = 0; num < pages_marseille.Length; num++)
				{
					list.Add(pages_marseille[num]);
				}
				break;
			}
			case 4:
			{
				for (int m = 0; m < pages_inab.Length; m++)
				{
					list.Add(pages_inab[m]);
				}
				break;
			}
			case 5:
			{
				for (int k = 0; k < pages_sorbonne.Length; k++)
				{
					list.Add(pages_sorbonne[k]);
				}
				break;
			}
			}
		}
		for (int num3 = 0; num3 < pages_statistics.Length; num3++)
		{
			list.Add(pages_statistics[num3]);
		}
		pages = list.ToArray();
	}

	public void Hide(bool sound = true)
	{
		if (sound && parent.activeInHierarchy)
		{
			SoundManager.PlaySound("Book_Close");
		}
		parent.SetActive(value: false);
		if ((bool)CatacombsManager.I)
		{
			PlayerDisplay.I.RefreshNewNotification();
		}
	}

	public void HoverLeftCorner()
	{
		leftCornerHovered = true;
		rightCornerHovered = false;
		SoundManager.PlaySound("Hover");
	}

	public void HoverRightCorner()
	{
		if (pageCount != 0 || page_progression.FullyRevealed())
		{
			leftCornerHovered = false;
			rightCornerHovered = true;
			SoundManager.PlaySound("Hover");
		}
	}

	public void StopHovering()
	{
		leftCornerHovered = false;
		rightCornerHovered = false;
	}

	private bool CanGoToPreviousPage()
	{
		if (pageCount >= 2)
		{
			return true;
		}
		return false;
	}

	private bool CanGoToNextPage()
	{
		if (pageCount >= CurrentPages().Length - 2)
		{
			return false;
		}
		if (R.gs.debugCommands)
		{
			return true;
		}
		if (pageCount == 0 && !page_progression.FullyRevealed())
		{
			return false;
		}
		if (!Data.saveFile.playedOnce && pageCount >= 4 && R.gs.gameMode == GameMode.demo)
		{
			return false;
		}
		return true;
	}

	public void ClickNextPage()
	{
		if (CanGoToNextPage())
		{
			pageCount += 2;
			TextTyper.I.CancelTypeOperations();
			PickDisplay();
			SoundManager.PlaySound("TurnPage");
		}
	}

	public void ClickPreviousPage()
	{
		if (CanGoToPreviousPage())
		{
			pageCount -= 2;
			TextTyper.I.CancelTypeOperations();
			PickDisplay();
			SoundManager.PlaySound("TurnPage");
		}
	}

	private void HideAllPages()
	{
		page_intro.Hide();
		page_progression.Hide();
		page_collection.Hide();
		page_effects.Hide();
		page_level.Hide();
		page_bestiary.Hide();
		page_trivia_left.Hide();
		page_trivia_right.Hide();
		page_statistics.Hide();
		for (int i = 0; i < pages_bossBestiary.Length; i++)
		{
			pages_bossBestiary[i].Hide();
		}
		page_drawing.Hide();
		page_demoOutro.Hide();
	}

	private void PickDisplay()
	{
		HideAllPages();
		BookPageConfig config = CurrentPages()[pageCount];
		BookPageConfig config2 = CurrentPages()[pageCount + 1];
		DisplayPage(config, pageCount, left: true);
		DisplayPage(config2, pageCount + 1, left: false);
		RefreshNavigationElements();
	}

	private void DisplayPage(BookPageConfig config, int _pageCount, bool left)
	{
		switch (config.type)
		{
		case BookPageType.lore:
			page_intro.Display();
			break;
		case BookPageType.collection:
			page_collection.Display();
			break;
		case BookPageType.progression:
			page_progression.Display();
			break;
		case BookPageType.itemDescription:
			page_effects.Display();
			break;
		case BookPageType.statistics:
			page_statistics.Display();
			break;
		case BookPageType.bestiary:
			if (config.id == -1)
			{
				page_bestiary.DisplaySpecial();
			}
			else
			{
				page_bestiary.DisplayLevel(config.id);
			}
			break;
		case BookPageType.bossBestiary:
			pages_bossBestiary[config.id].DisplayLevel(config.id);
			break;
		case BookPageType.trivia:
			if (left)
			{
				page_trivia_left.DisplayPage(config);
			}
			else
			{
				page_trivia_right.DisplayPage(config);
			}
			break;
		case BookPageType.triviaEnd:
			break;
		case BookPageType.level:
			page_level.DisplayLevel(config.id);
			break;
		case BookPageType.drawing:
			page_drawing.DisplayLevel(config.id);
			break;
		case BookPageType.demoOutro:
			page_demoOutro.Display();
			break;
		case BookPageType.triviaHeader:
			break;
		}
	}

	public void ClickShortcut(int _pageCount)
	{
		if (R.gs.gameMode != GameMode.demo)
		{
			pageCount = _pageCount;
			PickDisplay();
		}
	}

	public void RefreshNavigationElements()
	{
		if (R.gs.gameMode != GameMode.demo)
		{
			RefreshShortcutNovelty();
			RefreshShortcutSelection();
		}
	}

	private void RefreshShortcutSelection()
	{
		if ((!Data.saveFile.playedOnce && !R.gs.unlockBook) || R.gs.gameMode == GameMode.demo)
		{
			return;
		}
		for (int i = 0; i < shortcuts.Count; i++)
		{
			shortcuts[i].Unselect(0f);
			if (pageCount == shortcuts[i].pageCount)
			{
				shortcuts[i].Select();
			}
		}
	}

	public bool HasNewTrivia(int levelID)
	{
		if (levelID == -1)
		{
			for (int i = 0; i < Data.saveFile.unlockedTrivia.Count; i++)
			{
				if ((!Data.saveFile.unlockedTrivia[i].Contains("S") && !Data.saveFile.unlockedTrivia[i].Contains("M")) || Data.saveFile.drawnTrivia.Contains(Data.saveFile.unlockedTrivia[i]))
				{
					continue;
				}
				for (int j = 0; j < pages.Length; j++)
				{
					if (pages[j].triviaID == Data.saveFile.unlockedTrivia[i])
					{
						newPages.Add(j);
						break;
					}
				}
				return true;
			}
			return false;
		}
		for (int k = 0; k < Data.saveFile.LevelStatsByLevelID(levelID).stats.Length; k++)
		{
			if ((levelID == 5 && k == 2) || ((!(Data.saveFile.LevelStatsByLevelID(levelID).stats[k].Count() > 0f) || Data.saveFile.LevelStatsByLevelID(levelID).stats[k].drawn) && (!(Data.saveFile.LevelStatsByLevelID(levelID).stats[k].Count() >= (float)Data.saveFile.LevelStatsByLevelID(levelID).stats[k].config.max) || Data.saveFile.unlockedTrivia.Contains(Data.saveFile.LevelStatsByLevelID(levelID).stats[k].config.triviaName))))
			{
				continue;
			}
			for (int l = 0; l < pages.Length; l++)
			{
				if (pages[l].type == BookPageType.drawing && pages[l].id == levelID)
				{
					newPages.Add(l);
					break;
				}
			}
			return true;
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			return false;
		}
		if ((Analytics.KilledEnemyList.ContainsKey(R.ls.levels[levelID].bossName) ? ((float)Analytics.KilledEnemyList[R.ls.levels[levelID].bossName]) : 0f) >= 5f && !R.gs.unlockBook && !Data.saveFile.drawnBestiaryIcons.Contains(R.ls.levels[levelID].bossName))
		{
			for (int m = 0; m < pages.Length; m++)
			{
				if (pages[m].type == BookPageType.bossBestiary && pages[m].id == levelID)
				{
					newPages.Add(m);
					break;
				}
			}
			return true;
		}
		for (int n = 0; n < Data.saveFile.unlockedTrivia.Count; n++)
		{
			switch (levelID)
			{
			case 0:
				if (!Data.saveFile.unlockedTrivia[n].Contains("A"))
				{
					continue;
				}
				break;
			case 1:
				if (!Data.saveFile.unlockedTrivia[n].Contains("B"))
				{
					continue;
				}
				break;
			case 2:
				if (!Data.saveFile.unlockedTrivia[n].Contains("C"))
				{
					continue;
				}
				break;
			case 3:
				if (!Data.saveFile.unlockedTrivia[n].Contains("E"))
				{
					continue;
				}
				break;
			case 4:
				if (!Data.saveFile.unlockedTrivia[n].Contains("D"))
				{
					continue;
				}
				break;
			case 5:
				if (!Data.saveFile.unlockedTrivia[n].Contains("O"))
				{
					continue;
				}
				break;
			}
			if (Data.saveFile.drawnTrivia.Contains(Data.saveFile.unlockedTrivia[n]))
			{
				continue;
			}
			for (int num = 0; num < pages.Length; num++)
			{
				if (pages[num].triviaID == Data.saveFile.unlockedTrivia[n])
				{
					newPages.Add(num);
					break;
				}
			}
			return true;
		}
		for (int num2 = 0; num2 < R.ls.levels[levelID].bestiaryParameters.Length; num2++)
		{
			string dataName = R.ls.levels[levelID].bestiaryParameters[num2].dataName;
			if (!Analytics.KilledEnemyList.ContainsKey(dataName) || (float)Analytics.KilledEnemyList[dataName] <= 0f)
			{
				continue;
			}
			if (!Data.saveFile.drawnBestiaryIcons.Contains(dataName))
			{
				for (int num3 = 0; num3 < CurrentPages().Length; num3++)
				{
					if (CurrentPages()[num3].type == BookPageType.bestiary && CurrentPages()[num3].id == levelID)
					{
						newPages.Add(num3);
						break;
					}
				}
				return true;
			}
			if (Analytics.KilledEnemyList[dataName] < R.ls.levels[levelID].bestiaryParameters[num2].killGoal || Data.saveFile.unlockedTrivia.Contains(R.ls.levels[levelID].bestiaryParameters[num2].triviaName) || R.gs.gameMode == GameMode.demo)
			{
				continue;
			}
			for (int num4 = 0; num4 < CurrentPages().Length; num4++)
			{
				if (CurrentPages()[num4].type == BookPageType.bestiary && CurrentPages()[num4].id == levelID)
				{
					newPages.Add(num4);
					break;
				}
			}
			return true;
		}
		return false;
	}

	private void RefreshShortcutNovelty()
	{
		if ((!Data.saveFile.playedOnce && !R.gs.unlockBook) || R.gs.gameMode == GameMode.demo)
		{
			return;
		}
		newPages.Clear();
		for (int i = 0; i < shortcuts.Count; i++)
		{
			if (shortcuts[i].levelID < 0)
			{
				if (shortcuts[i].pageCount == 2)
				{
					if (Data.saveFile.HasNewItem())
					{
						newPages.Add(2);
						shortcuts[i].SetNew();
					}
					else
					{
						shortcuts[i].RemoveNew();
					}
				}
				else if (HasNewTrivia(-1))
				{
					shortcuts[i].SetNew();
				}
				else
				{
					shortcuts[i].RemoveNew();
				}
			}
			else if (HasNewTrivia(shortcuts[i].levelID))
			{
				shortcuts[i].SetNew();
			}
			else
			{
				shortcuts[i].RemoveNew();
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (newPages.Count > 0)
		{
			for (int j = 0; j < newPages.Count; j++)
			{
				if (newPages[j] % 2 == 0)
				{
					if (pageCount < newPages[j])
					{
						flag2 = true;
						if (!rightNew.activeInHierarchy)
						{
							rightNew.SetActive(value: true);
						}
					}
					if (pageCount > newPages[j] + 1)
					{
						flag = true;
						if (!leftNew.activeInHierarchy)
						{
							leftNew.SetActive(value: true);
						}
					}
					continue;
				}
				if (pageCount < newPages[j] - 1)
				{
					flag2 = true;
					if (!rightNew.activeInHierarchy)
					{
						rightNew.SetActive(value: true);
					}
				}
				if (pageCount > newPages[j])
				{
					flag = true;
					if (!leftNew.activeInHierarchy)
					{
						leftNew.SetActive(value: true);
					}
				}
			}
		}
		if (!flag)
		{
			leftNew.SetActive(value: false);
		}
		if (!flag2)
		{
			rightNew.SetActive(value: false);
		}
	}

	private void RefreshPageButtons()
	{
		nextButton.SetActive(CanGoToNextPage());
		previousButton.SetActive(pageCount > 1);
	}
}
