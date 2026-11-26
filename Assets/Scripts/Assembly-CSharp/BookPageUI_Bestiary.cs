using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_Bestiary : BookPageUI
{
	[SerializeField]
	private float distance;

	[SerializeField]
	private float yDistance;

	[SerializeField]
	private GameObject bestiaryDisplayTemplate;

	[SerializeField]
	private GameObject bestiaryDisplayParent;

	private List<BestiaryDisplayUI> bestiaryDisplays = new List<BestiaryDisplayUI>();

	[SerializeField]
	private TextMeshProUGUI[] tm_mobName;

	[SerializeField]
	private TextMeshProUGUI[] tm_killedAmount;

	[SerializeField]
	private TextMeshProUGUI[] tm_latinName;

	[SerializeField]
	private TextMeshProUGUI[] tm_description;

	[SerializeField]
	private TextMeshProUGUI[] tm_killed;

	[SerializeField]
	private TextMeshProUGUI[] tm_goldValue;

	[SerializeField]
	private GameObject[] goldParent;

	[SerializeField]
	private RectTransform[] descriptionParent;

	[SerializeField]
	private Image image_frame;

	[SerializeField]
	private Image image_frame_line;

	[SerializeField]
	private Sprite mercBestiaryFrame;

	[SerializeField]
	private Sprite mercBestiaryFrame_line;

	private int currentLevel;

	private float baseY;

	private Tween frameFillTween;

	private void Awake()
	{
		baseY = bestiaryDisplayTemplate.GetComponent<RectTransform>().anchoredPosition.y;
	}

	public void DisplayLevel(int levelID)
	{
		Display();
		DisplayBestiary(R.ls.levels[levelID].bestiaryParameters, levelID);
		for (int i = 0; i < goldParent.Length; i++)
		{
			goldParent[i].SetActive(value: false);
		}
		for (int j = 0; j < descriptionParent.Length; j++)
		{
			descriptionParent[j].gameObject.SetActive(value: false);
		}
	}

	private int DescriptionType()
	{
		if (currentLevel == -1)
		{
			return 0;
		}
		return R.ls.levels[currentLevel].bestiaryDescriptionType;
	}

	public void DisplaySpecial()
	{
		Display();
		DisplayBestiary(R.gs.specialBestiaryParameters, -1, 2);
	}

	public override void DisplayUpdate()
	{
		base.DisplayUpdate();
		if (!parent.activeInHierarchy)
		{
			return;
		}
		if (currentLevel < 0)
		{
			descriptionParent[DescriptionType()].anchoredPosition = R.gs.specialBestiaryDescriptionPosition;
			for (int i = 0; i < bestiaryDisplays.Count; i++)
			{
				if (bestiaryDisplays[i].gameObject.activeInHierarchy)
				{
					bestiaryDisplays[i].rt.anchoredPosition = R.gs.specialBestiaryParameters[i].positionOnPage;
				}
			}
			return;
		}
		descriptionParent[DescriptionType()].anchoredPosition = R.ls.levels[currentLevel].bestiaryDescriptionPosition;
		for (int j = 0; j < bestiaryDisplays.Count; j++)
		{
			if (bestiaryDisplays[j].gameObject.activeInHierarchy)
			{
				bestiaryDisplays[j].rt.anchoredPosition = R.ls.levels[currentLevel].bestiaryParameters[j].positionOnPage;
			}
		}
	}

	public void RefreshBackground(bool sound = true)
	{
		float num = 0f;
		for (int i = 0; i < bestiaryDisplays.Count; i++)
		{
			if (currentLevel < 0)
			{
				if (Data.saveFile.unlockedTrivia.Contains(bestiaryDisplays[i].currentParameters.triviaName))
				{
					num += 1f / (float)R.gs.specialBestiaryParameters.Length;
				}
			}
			else if (Data.saveFile.unlockedTrivia.Contains(bestiaryDisplays[i].currentParameters.triviaName))
			{
				num += 1f / (float)R.ls.levels[currentLevel].bestiaryParameters.Length;
			}
		}
		frameFillTween.Kill();
		if (image_frame.fillAmount != num)
		{
			if (sound)
			{
				frameFillTween = image_frame.DOFillAmount(num, 0.5f);
				SoundManager.PlaySound("Draw_Fast");
			}
			else
			{
				image_frame.fillAmount = num;
			}
		}
	}

	private void DisplayBestiary(BestiaryParameters[] parameters, int levelID = -1, int max = -1)
	{
		currentLevel = levelID;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (bestiaryDisplays.Count <= i)
			{
				bestiaryDisplays.Add(Object.Instantiate(bestiaryDisplayTemplate, bestiaryDisplayParent.transform).GetComponent<BestiaryDisplayUI>());
			}
			bestiaryDisplays[i].gameObject.SetActive(value: true);
			bestiaryDisplays[i].Display(parameters[i], levelID);
		}
		if (bestiaryDisplays.Count > parameters.Length)
		{
			for (int j = parameters.Length; j < bestiaryDisplays.Count; j++)
			{
				bestiaryDisplays[j].gameObject.SetActive(value: false);
			}
		}
		bestiaryDisplayTemplate.SetActive(value: false);
		if (levelID < 0)
		{
			image_frame.sprite = mercBestiaryFrame;
			image_frame_line.sprite = mercBestiaryFrame_line;
		}
		else
		{
			image_frame.sprite = R.ls.levels[currentLevel].bestiaryFrame;
			image_frame_line.sprite = R.ls.levels[currentLevel].bestiaryFrame_line;
		}
		StopHighlighting();
		if (!parent.activeInHierarchy)
		{
			return;
		}
		if (currentLevel < 0)
		{
			descriptionParent[DescriptionType()].anchoredPosition = R.gs.specialBestiaryDescriptionPosition;
			for (int k = 0; k < bestiaryDisplays.Count; k++)
			{
				if (bestiaryDisplays[k].gameObject.activeInHierarchy)
				{
					bestiaryDisplays[k].rt.anchoredPosition = R.gs.specialBestiaryParameters[k].positionOnPage;
				}
			}
		}
		else
		{
			descriptionParent[DescriptionType()].anchoredPosition = R.ls.levels[currentLevel].bestiaryDescriptionPosition;
			for (int l = 0; l < bestiaryDisplays.Count; l++)
			{
				if (bestiaryDisplays[l].gameObject.activeInHierarchy)
				{
					bestiaryDisplays[l].rt.anchoredPosition = R.ls.levels[currentLevel].bestiaryParameters[l].positionOnPage;
				}
			}
		}
		for (int m = 0; m < descriptionParent.Length; m++)
		{
			descriptionParent[m].gameObject.SetActive(value: false);
		}
		RefreshBackground(sound: false);
	}

	public void HighlightMob(BestiaryParameters parameters)
	{
		for (int i = 0; i < bestiaryDisplays.Count; i++)
		{
			if (bestiaryDisplays[i].currentParameters == parameters)
			{
				bestiaryDisplays[i].FullOpacity();
			}
			else
			{
				bestiaryDisplays[i].HalfFade();
			}
		}
		SoundManager.PlaySound("Hover_Stronger");
		descriptionParent[DescriptionType()].gameObject.SetActive(value: true);
		float num = 0f;
		tm_mobName[DescriptionType()].text = "???";
		tm_description[DescriptionType()].text = R.TranslationFromKey("Kill this mob to add it here");
		tm_latinName[DescriptionType()].text = "";
		if (!Analytics.KilledEnemyList.ContainsKey(parameters.dataName))
		{
			return;
		}
		num = Analytics.KilledEnemyList[parameters.dataName];
		if (num <= 0f)
		{
			return;
		}
		if (!Data.saveFile.drawnBestiaryIcons.Contains(parameters.dataName))
		{
			tm_description[DescriptionType()].text = R.TranslationFromKey("Click to draw!");
			return;
		}
		tm_latinName[DescriptionType()].text = parameters.latinName;
		goldParent[DescriptionType()].SetActive((float)parameters.goldValue > 0f);
		tm_goldValue[DescriptionType()].text = parameters.goldValue.ToString();
		tm_mobName[DescriptionType()].text = R.TranslationFromKey(parameters.opponentName);
		tm_killed[DescriptionType()].gameObject.SetActive(value: true);
		if (R.gs.gameMode == GameMode.demo || num > (float)parameters.killGoal)
		{
			tm_killedAmount[DescriptionType()].text = Analytics.KilledEnemyList[parameters.dataName].ToString();
		}
		else
		{
			tm_killedAmount[DescriptionType()].text = Analytics.KilledEnemyList[parameters.dataName] + "/" + parameters.killGoal;
		}
		if (Analytics.KilledEnemyList[parameters.dataName] >= parameters.killGoal && !Data.saveFile.unlockedTrivia.Contains(parameters.triviaName) && R.gs.gameMode != GameMode.demo)
		{
			tm_description[DescriptionType()].text = R.TranslationFromKey("Click to gain knowledge!");
		}
		else if (parameters.opponentDescription != "")
		{
			tm_description[DescriptionType()].text = R.TranslationFromKey(parameters.opponentName + "_Description");
		}
		else
		{
			tm_description[DescriptionType()].text = "";
		}
	}

	public void StopHighlighting()
	{
		for (int i = 0; i < bestiaryDisplays.Count; i++)
		{
			bestiaryDisplays[i].FullOpacity();
		}
		tm_latinName[DescriptionType()].text = "";
		tm_mobName[DescriptionType()].text = "";
		tm_killedAmount[DescriptionType()].text = "";
		tm_description[DescriptionType()].text = "";
		tm_killed[DescriptionType()].gameObject.SetActive(value: false);
		goldParent[DescriptionType()].SetActive(value: false);
	}
}
