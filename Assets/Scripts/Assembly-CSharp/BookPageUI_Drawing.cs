using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_Drawing : BookPageUI
{
	[SerializeField]
	private Image image_plan;

	[SerializeField]
	private Image[] images_lines;

	[SerializeField]
	private Image[] images_shape;

	[SerializeField]
	private Image[] images_color;

	[SerializeField]
	private Image[] images_button;

	[SerializeField]
	private RevealedContent revealedPaintingTitle;

	[SerializeField]
	private AudioSource escapeAudio;

	private LevelStatsData currentStats;

	[SerializeField]
	private Color color_shape;

	private int currentLevelID;

	[SerializeField]
	private Image image_happyMonk;

	[SerializeField]
	private Image image_lightinwards;

	[SerializeField]
	private TextMeshProUGUI tm_thankyou;

	private int highlightingIndex = -1;

	private float o;

	private float escapeT;

	private float lightInwardsT;

	private float notmovingT;

	private bool escape;

	private void SetLineFill(int id, float amount)
	{
		images_lines[id].fillAmount = amount;
		if (id > 0)
		{
			images_shape[id].fillAmount = amount;
		}
	}

	private void SetColorFill(int id, float amount)
	{
		images_color[id].fillAmount = amount;
		images_color[id].color = new Color(1f, 1f, 1f, 0.6f + 0.4f * amount);
	}

	private void HideAll()
	{
		for (int i = 0; i < images_lines.Length; i++)
		{
			SetLineFill(i, 0f);
			SetColorFill(i, 0f);
			images_button[i].DOFade(0f, 0f);
		}
		highlightingIndex = -1;
	}

	public void DisplayLevel(int id)
	{
		Display();
		HideAll();
		currentLevelID = id;
		currentStats = Data.saveFile.LevelStatsByLevelID(currentLevelID);
		image_lightinwards.color = new Color(1f, 1f, 1f, 0f);
		image_happyMonk.color = new Color(1f, 1f, 1f, 0f);
		tm_thankyou.color = new Color(1f, 1f, 1f, 0f);
		escapeAudio.Stop();
		escapeAudio.volume = 0f;
		revealedPaintingTitle.tm_revealed.text = R.TranslationFromKey("Level" + (currentLevelID + 1) + "_DrawingTitle");
		image_plan.sprite = R.ls.levels[currentLevelID].drawing_plan;
		image_plan.gameObject.SetActive(value: true);
		for (int i = 0; i < images_lines.Length; i++)
		{
			images_lines[i].sprite = R.ls.levels[id].drawings_line[i];
			images_color[i].sprite = R.ls.levels[id].drawings_color[i];
			if (i != 0)
			{
				images_shape[i].sprite = R.ls.levels[id].drawings_shape[i];
			}
			images_button[i].sprite = R.ls.levels[id].drawings_shape[i];
		}
		bool flag = true;
		for (int j = 0; j < images_lines.Length; j++)
		{
			if (currentStats.stats.Length <= j)
			{
				Debug.LogError("Should not have more images than stats");
				continue;
			}
			LevelStatData levelStatData = currentStats.stats[j];
			if (levelStatData.Count() > 0f && levelStatData.Drawn())
			{
				DrawStat(j);
			}
			if (levelStatData.Count() < (float)levelStatData.config.max)
			{
				flag = false;
			}
		}
		if (!flag)
		{
			revealedPaintingTitle.SetHidden();
		}
		else if (currentStats.titleRevealed)
		{
			revealedPaintingTitle.SetRevealed();
		}
		else
		{
			revealedPaintingTitle.SetAvailable();
		}
	}

	public override void DisplayUpdate()
	{
		if (!parent.activeInHierarchy)
		{
			return;
		}
		if (revealedPaintingTitle.stage == 2 && !currentStats.titleRevealed)
		{
			currentStats.titleRevealed = true;
			Data.Save();
		}
		if (currentLevelID == 5 && Data.saveFile.LevelStatsByLevelID(currentLevelID).stats[2].drawn)
		{
			if (Input.mousePositionDelta == Vector3.zero)
			{
				notmovingT += Time.deltaTime;
				if (notmovingT > 2f)
				{
					if (lightInwardsT == 0f)
					{
						for (int i = 0; i < images_button.Length; i++)
						{
							images_button[i].DOFade(0f, 0.1f);
						}
					}
					LightInwardsUpdate();
					return;
				}
			}
			else
			{
				notmovingT = 0f;
			}
		}
		if (lightInwardsT > 0f)
		{
			BreakLightInwards();
		}
		CursorUI.I.StopHovering();
		if (BookManagerUI.I.page_level.tm_stat.text != "")
		{
			if (highlightingIndex < 0 || BookManagerUI.I.page_level.currentStatID != highlightingIndex)
			{
				highlightingIndex = BookManagerUI.I.page_level.currentStatID;
				for (int j = 0; j < images_button.Length; j++)
				{
					if (j == highlightingIndex)
					{
						images_button[j].DOFade(0f, 0.15f);
					}
					else if (Data.saveFile.LevelStatsByLevelID(currentLevelID).stats[j].Count() > 0f)
					{
						images_button[j].DOFade(0.4f, 0.15f);
					}
				}
			}
		}
		else if (highlightingIndex >= 0)
		{
			highlightingIndex = -1;
			for (int k = 0; k < images_button.Length; k++)
			{
				LevelStatData levelStatData = currentStats.stats[k];
				if (levelStatData.Count() > 0f && levelStatData.Drawn())
				{
					images_button[k].DOFade(0f, 0.15f);
				}
			}
		}
		for (int l = 0; l < images_button.Length; l++)
		{
			LevelStatData levelStatData2 = Data.saveFile.LevelStatsByLevelID(currentLevelID).stats[l];
			if (levelStatData2.Count() > 0f || R.gs.unlockBook)
			{
				images_button[l].gameObject.SetActive(value: true);
				images_button[l].raycastPadding = levelStatData2.config.padding;
				if (!levelStatData2.Drawn())
				{
					if (l == highlightingIndex)
					{
						CursorUI.I.StartHoveringWriteElement();
					}
					o = Mathf.PingPong(Time.time, 1f);
					images_button[l].color = new Color(1f, 0.7f, 0.2f, o);
				}
				else if (levelStatData2.Count() >= (float)levelStatData2.config.max && levelStatData2.config.triviaName != "" && !Data.saveFile.unlockedTrivia.Contains(levelStatData2.config.triviaName) && R.gs.gameMode != GameMode.demo)
				{
					o = Mathf.PingPong(Time.time * 1.8f, 1f);
					images_button[l].color = new Color(0.3f, 0.3f, 1f, o);
				}
			}
			else
			{
				images_button[l].gameObject.SetActive(value: false);
				images_button[l].raycastPadding = Vector4.zero;
			}
		}
	}

	private void DrawStat(int id)
	{
		LevelStatData levelStatData = currentStats.stats[id];
		float num = levelStatData.Count() / (float)levelStatData.config.max;
		float amount = ((num > 0f) ? 1f : 0f);
		float amount2 = num;
		SetLineFill(id, amount);
		SetColorFill(id, amount2);
		float a = 1f;
		images_lines[id].color = new Color(1f, 1f, 1f, a);
		images_button[id].raycastPadding = levelStatData.config.padding;
	}

	public void ClickDrawingElement(int id)
	{
		LevelStatData levelStatData = currentStats.stats[id];
		if (levelStatData.Count() <= 0f)
		{
			return;
		}
		if (!levelStatData.Drawn())
		{
			levelStatData.drawn = true;
			float num = levelStatData.Count() / (float)levelStatData.config.max;
			float endValue = ((num > 0f) ? 1f : 0f);
			float colorRatio = num;
			float a = 1f;
			images_lines[id].color = new Color(1f, 1f, 1f, a);
			images_button[id].raycastPadding = levelStatData.config.padding;
			CursorUI.I.Write();
			SoundManager.PlaySound("Draw");
			images_shape[id].DOFillAmount(endValue, 1.5f);
			images_lines[id].DOFillAmount(endValue, 1.5f).OnComplete(() =>
			{
				images_color[id].DOFillAmount(colorRatio, 0.4f);
				images_color[id].color = new Color(1f, 1f, 1f, 0.8f + 0.2f * colorRatio);
			});
			images_button[id].color = new Color(0.875f, 0.8f, 0.6f, 1f);
			images_button[id].DOFade(0f, 0.05f);
			BookManagerUI.I.page_level.DisplayStat(id);
			BookManagerUI.I.RefreshNavigationElements();
			Data.Save();
		}
		else if (levelStatData.Count() >= (float)levelStatData.config.max && levelStatData.config.triviaName != "" && !Data.saveFile.unlockedTrivia.Contains(levelStatData.config.triviaName) && R.gs.gameMode != GameMode.demo)
		{
			Data.saveFile.unlockedTrivia.Add(levelStatData.config.triviaName);
			BookManagerUI.I.page_level.DisplayStat(id);
			MessageUI.I.BookNotification();
			images_button[id].color = new Color(0.875f, 0.8f, 0.6f, 1f);
			images_button[id].DOFade(0f, 0.05f);
			BookManagerUI.I.RefreshNavigationElements();
			Data.Save();
		}
	}

	public void LightInwardsUpdate()
	{
		lightInwardsT += Time.deltaTime;
		if (lightInwardsT > 2f)
		{
			image_lightinwards.color = new Color(1f, 1f, 1f, (lightInwardsT - 2f) * 0.18f);
		}
		MenuManager.I.backButton.SetActive(value: false);
		if (!escapeAudio.isPlaying)
		{
			escapeAudio.Play();
		}
		if (escapeT <= 0f)
		{
			images_color[3].color = new Color(1f, 1f, 1f, 1f - lightInwardsT * 0.125f);
			images_lines[3].color = new Color(1f, 1f, 1f, 1f - lightInwardsT * 0.125f);
			images_shape[3].color = new Color(color_shape.r, color_shape.g, color_shape.b, 1f - lightInwardsT * 0.125f);
			images_color[4].color = new Color(1f, 1f, 1f, 1f - lightInwardsT * 0.125f);
			images_lines[4].color = new Color(1f, 1f, 1f, 1f - lightInwardsT * 0.125f);
			images_shape[4].color = new Color(color_shape.r, color_shape.g, color_shape.b, 1f - lightInwardsT * 0.125f);
			image_happyMonk.color = new Color(1f, 1f, 1f, lightInwardsT * 0.125f);
			if (lightInwardsT > 4f)
			{
				tm_thankyou.color = new Color(0.1f, 0.1f, 0.1f, (lightInwardsT - 4f) * 0.25f);
				escapeAudio.volume = (lightInwardsT - 4f) * 0.045f;
			}
		}
		if (lightInwardsT > 8f)
		{
			if (lightInwardsT < 12f)
			{
				tm_thankyou.color = new Color(0.1f, 0.1f, 0.1f, 1f - escapeT * 0.25f);
				image_happyMonk.color = new Color(1f, 1f, 1f, 1f - escapeT * 0.25f);
				images_color[2].color = new Color(1f, 1f, 1f, 1f - escapeT * 0.25f);
				images_lines[2].color = new Color(1f, 1f, 1f, 1f - escapeT * 0.25f);
				images_shape[2].color = new Color(color_shape.r, color_shape.g, color_shape.b, 1f - escapeT * 0.25f);
				escapeAudio.volume = lightInwardsT * 0.06f;
			}
			else
			{
				tm_thankyou.color = new Color(1f, 1f, 1f, 0f);
				image_happyMonk.color = new Color(1f, 1f, 1f, 0f);
				images_color[2].color = new Color(1f, 1f, 1f, 0f);
				images_lines[2].color = new Color(1f, 1f, 1f, 0f);
				images_shape[2].color = new Color(color_shape.r, color_shape.g, color_shape.b, 0f);
				escapeAudio.volume = 0.71999997f - (lightInwardsT - 12f) * 0.18f;
			}
			escapeT += Time.deltaTime;
			if (escapeT >= 4.9f && !Data.saveFile.sawLight)
			{
				Data.saveFile.sawLight = true;
				Data.noAnim = true;
				Data.Save();
			}
			if (escapeT >= 5f && !escape)
			{
				escape = true;
				Application.Quit();
			}
		}
	}

	private void BreakLightInwards()
	{
		MenuManager.I.backButton.SetActive(value: true);
		lightInwardsT = 0f;
		notmovingT = 0f;
		escapeT = 0f;
		image_lightinwards.DOFade(0f, 0.2f);
		images_color[3].color = Color.white;
		images_lines[3].color = Color.white;
		images_shape[3].color = color_shape;
		images_color[4].color = Color.white;
		images_lines[4].color = Color.white;
		images_shape[4].color = color_shape;
		images_color[2].color = Color.white;
		images_lines[2].color = Color.white;
		images_shape[2].color = color_shape;
		escapeAudio.Stop();
		escapeAudio.volume = 0f;
		tm_thankyou.color = new Color(0f, 0f, 0f, 0f);
		image_happyMonk.color = new Color(1f, 1f, 1f, 0f);
	}
}
