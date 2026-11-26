using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_BossBestiary : BookPageUI
{
	[SerializeField]
	private TextMeshProUGUI tm_kilLCount;

	[SerializeField]
	private Image image_bossIcon;

	[SerializeField]
	private GameObject killedObjects;

	[SerializeField]
	private Image image_cadre;

	[SerializeField]
	private Image image_cadre_line;

	[SerializeField]
	private Image image_highlight;

	[SerializeField]
	private string triviaName;

	private bool canDraw;

	private int levelID;

	public void DisplayLevel(int _levelID)
	{
		Display();
		levelID = _levelID;
		float num = 0f;
		if (Analytics.KilledEnemyList.ContainsKey(R.ls.levels[levelID].bossName))
		{
			num = Analytics.KilledEnemyList[R.ls.levels[levelID].bossName];
		}
		tm_kilLCount.text = "0";
		image_bossIcon.color = new Color(0f, 0f, 0f, 0.2f);
		killedObjects.SetActive(value: false);
		image_cadre.fillAmount = 0f;
		if (R.gs.unlockBook)
		{
			tm_kilLCount.text = num.ToString();
			image_bossIcon.color = Color.white;
			image_cadre.fillAmount = 1f;
		}
		else
		{
			if (num <= 0f)
			{
				return;
			}
			tm_kilLCount.text = num + "/5";
			killedObjects.SetActive(value: true);
			if (num < 5f)
			{
				image_cadre.fillAmount = num * 0.2f;
				return;
			}
			image_cadre.fillAmount = 1f;
			if (!Data.saveFile.drawnBestiaryIcons.Contains(R.ls.levels[levelID].bossName))
			{
				canDraw = true;
				return;
			}
			tm_kilLCount.text = num.ToString();
			image_bossIcon.color = Color.white;
			image_cadre.fillAmount = 1f;
		}
	}

	public override void DisplayUpdate()
	{
		base.DisplayUpdate();
		if (parent.activeInHierarchy)
		{
			if (canDraw)
			{
				image_highlight.color = new Color(R.ls.levels[levelID].bossColor.r, R.ls.levels[levelID].bossColor.g, R.ls.levels[levelID].bossColor.b, Mathf.PingPong(Time.time, 1f));
			}
			else
			{
				image_highlight.color = new Color(0f, 0f, 0f, 0f);
			}
		}
	}

	public void Click()
	{
		if (canDraw)
		{
			canDraw = false;
			Data.saveFile.drawnBestiaryIcons.Add(R.ls.levels[levelID].bossName);
			SoundManager.PlaySound("Draw_Fast");
			MessageUI.I.BookNotification();
			Data.saveFile.unlockedTrivia.Add(triviaName);
			BookManagerUI.I.RefreshNavigationElements();
			image_bossIcon.DOFillAmount(0f, 0.2f).OnComplete(() =>
			{
				image_bossIcon.color = Color.white;
				image_bossIcon.DOFillAmount(1f, 0.5f);
			});
			Data.Save();
		}
	}

	public void StartHovering()
	{
		if (canDraw)
		{
			CursorUI.I.StartHoveringWriteElement();
		}
	}

	public void StopHovering()
	{
		CursorUI.I.StopHovering();
	}
}
