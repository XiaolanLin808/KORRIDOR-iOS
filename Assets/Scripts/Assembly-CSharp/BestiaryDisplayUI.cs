using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BestiaryDisplayUI : MonoBehaviour
{
	[SerializeField]
	private Image image_opponentIcon;

	[SerializeField]
	private Image image_opponentIcon_line;

	[SerializeField]
	private Image image_completedOverlay;

	public RectTransform rt;

	public BestiaryParameters currentParameters;

	private int currentLevelID;

	private bool hidden;

	private bool canDraw;

	private bool canUnlockTrivia;

	private void Awake()
	{
		rt = GetComponent<RectTransform>();
	}

	public void Display(BestiaryParameters parameters, int levelID)
	{
		currentParameters = parameters;
		currentLevelID = levelID;
		image_opponentIcon_line.sprite = parameters.opponentSprite_line;
		image_opponentIcon_line.color = new Color(1f, 1f, 1f, 0f);
		image_opponentIcon.sprite = parameters.opponentSprite;
		image_opponentIcon.color = new Color(0f, 0f, 0f, 0.2f);
		image_opponentIcon.fillAmount = 1f;
		canUnlockTrivia = false;
		canDraw = false;
		hidden = true;
		image_completedOverlay.color = new Color(0f, 0f, 0f, 0f);
		if ((!Analytics.KilledEnemyList.ContainsKey(parameters.dataName) && !R.gs.unlockBook) || (Analytics.KilledEnemyList.ContainsKey(parameters.dataName) && Analytics.KilledEnemyList[parameters.dataName] <= 0 && !R.gs.unlockBook))
		{
			return;
		}
		if (!Data.saveFile.drawnBestiaryIcons.Contains(parameters.dataName))
		{
			canDraw = true;
			return;
		}
		hidden = false;
		image_opponentIcon_line.color = Color.white;
		image_opponentIcon.color = Color.white;
		float num = 0f;
		if (Analytics.KilledEnemyList.ContainsKey(parameters.dataName))
		{
			num = Analytics.KilledEnemyList[parameters.dataName];
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			image_opponentIcon.fillAmount = 1f;
			return;
		}
		float num2 = parameters.killGoal;
		if (R.gs.unlockBook)
		{
			num = num2;
		}
		image_opponentIcon.fillAmount = num / num2;
		if (num >= num2)
		{
			if (!Data.saveFile.unlockedTrivia.Contains(parameters.triviaName))
			{
				canUnlockTrivia = true;
			}
			else if (levelID >= 0)
			{
				image_completedOverlay.color = new Color(R.ls.levels[levelID].bossColor.r, R.ls.levels[levelID].bossColor.g, R.ls.levels[levelID].bossColor.b, 0.1f);
				image_opponentIcon_line.color = new Color(1f, 1f, 1f, 0f);
			}
		}
	}

	private void Update()
	{
		if (canUnlockTrivia)
		{
			if (currentLevelID == -1)
			{
				image_completedOverlay.color = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, Mathf.PingPong(Time.time, 1f));
			}
			else
			{
				image_completedOverlay.color = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, Mathf.PingPong(Time.time, 1f));
			}
		}
		else if (canDraw)
		{
			if (currentLevelID == -1)
			{
				image_completedOverlay.color = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, Mathf.PingPong(Time.time, 1f));
			}
			else
			{
				image_completedOverlay.color = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, Mathf.PingPong(Time.time, 1f));
			}
		}
	}

	public void HalfFade()
	{
		if (!hidden)
		{
			image_opponentIcon.DOFade(0.5f, 0f);
		}
	}

	public void FullOpacity()
	{
		if (!hidden)
		{
			image_opponentIcon.DOFade(1f, 0f);
		}
	}

	public void StartHovering()
	{
		if (canDraw || canUnlockTrivia)
		{
			CursorUI.I.StartHoveringWriteElement();
		}
		BookManagerUI.I.page_bestiary.HighlightMob(currentParameters);
	}

	public void StopHovering()
	{
		CursorUI.I.StopHovering();
		BookManagerUI.I.page_bestiary.StopHighlighting();
	}

	public void Click()
	{
		if (canUnlockTrivia)
		{
			canUnlockTrivia = false;
			if (currentLevelID < 0)
			{
				image_completedOverlay.color = new Color(Color.yellow.r, Color.yellow.g, Color.yellow.b, 0.1f);
			}
			else
			{
				image_completedOverlay.color = new Color(R.ls.levels[currentLevelID].bossColor.r, R.ls.levels[currentLevelID].bossColor.g, R.ls.levels[currentLevelID].bossColor.b, 0.1f);
			}
			image_opponentIcon_line.color = new Color(1f, 1f, 1f, 0f);
			image_opponentIcon.fillAmount = 1f;
			image_opponentIcon.color = Color.white;
			Data.saveFile.unlockedTrivia.Add(currentParameters.triviaName);
			CursorUI.I.Write();
			MessageUI.I.BookNotification();
			Data.Save();
			BookManagerUI.I.RefreshNavigationElements();
			BookManagerUI.I.page_bestiary.RefreshBackground();
			StartHovering();
		}
		else
		{
			if (!canDraw)
			{
				return;
			}
			canDraw = false;
			image_completedOverlay.color = new Color(0f, 0f, 0f, 0f);
			image_opponentIcon_line.color = Color.white;
			image_opponentIcon_line.fillAmount = 0f;
			image_opponentIcon.DOFillAmount(0f, 0.5f);
			image_opponentIcon_line.DOFillAmount(1f, 0.5f).OnComplete(() =>
			{
				float killed = 0f;
				if (Analytics.KilledEnemyList.ContainsKey(currentParameters.dataName))
				{
					killed = Analytics.KilledEnemyList[currentParameters.dataName];
				}
				float goal = currentParameters.killGoal;
				if (R.gs.unlockBook)
				{
					killed = goal;
				}
				image_opponentIcon.DOFillAmount(killed / goal, 0.25f).OnComplete(() =>
				{
					image_opponentIcon.DOColor(Color.white, 0.25f);
					if (killed >= goal && !Data.saveFile.unlockedTrivia.Contains(currentParameters.triviaName))
					{
						canUnlockTrivia = true;
					}
				});
			});
			CursorUI.I.Write();
			SoundManager.PlaySound("Draw_Fast");
			Data.saveFile.drawnBestiaryIcons.Add(currentParameters.dataName);
			Data.Save();
			BookManagerUI.I.RefreshNavigationElements();
			Analytics.CheckBestiaryCompletion();
			StartHovering();
		}
	}
}
