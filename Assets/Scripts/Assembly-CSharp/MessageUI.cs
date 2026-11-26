using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MessageUI : MonoBehaviour
{
	public static MessageUI I;

	[SerializeField]
	private float fadeSpeed;

	[SerializeField]
	private float duration;

	[SerializeField]
	private TextMeshProUGUI tm;

	[SerializeField]
	private RectTransform rt_text;

	[SerializeField]
	private float fontSize_tutorial;

	[SerializeField]
	private float y_tutorial;

	[SerializeField]
	private GameObject[] keyboardSpecific;

	[SerializeField]
	private GameObject[] gamepadSpecific;

	[SerializeField]
	private GameObject[] tutorialMessages;

	[SerializeField]
	private float tutorialMessageDisplayDuration;

	[SerializeField]
	private float enterSize_unlockedMessage;

	[SerializeField]
	private float duration_unlockedMessage;

	[SerializeField]
	private float enterSpeed_unlockedMessage;

	[SerializeField]
	private float exitSpeed_unlockedMessage;

	[SerializeField]
	private float fontSize_unlockedMessage;

	[SerializeField]
	private float enterY_unlockedMessage;

	[SerializeField]
	private float y_unlockedMessage;

	[SerializeField]
	private GameObject unlockedParent;

	[SerializeField]
	private Image image_itemIcon;

	[SerializeField]
	private Image image_lorePage;

	[SerializeField]
	private Image image_loreHeader;

	[SerializeField]
	private TextMeshProUGUI tm_levelTitle;

	[SerializeField]
	private TextMeshProUGUI tm_stageNumber;

	[SerializeField]
	private float levelTitleEnterSpeed;

	[SerializeField]
	private float levelTitleStayDuration;

	[SerializeField]
	private float levelTitleExitSpeed;

	[SerializeField]
	private float levelTitleNameDelay;

	[SerializeField]
	private GameObject[] tutorialPanels;

	[SerializeField]
	private Image image_catacombsMessageBackground;

	[SerializeField]
	private TextMeshProUGUI tm_catacombs;

	[SerializeField]
	private Animator bookNotificationAnim;

	private Tween tutorialTween;

	private Tween catacombsTween;

	private Tween backgroundTween;

	private void Awake()
	{
		I = this;
		tm.text = "";
		((Graphic)tm).DOFade(0f, 0f);
		for (int i = 0; i < tutorialMessages.Length; i++)
		{
			tutorialMessages[i].SetActive(value: false);
		}
		image_loreHeader.DOFade(0f, 0f);
		image_lorePage.DOFade(0f, 0f);
		image_itemIcon.DOFade(0f, 0f);
		tm_levelTitle.text = "";
		((Graphic)tm_levelTitle).DOFade(0f, 0f);
		((Graphic)tm_stageNumber).DOFade(0f, 0f);
		tm_catacombs.text = "";
		((Graphic)tm_catacombs).DOFade(0f, 0f);
		image_catacombsMessageBackground.DOFade(0f, 0f);
		for (int j = 0; j < tutorialPanels.Length; j++)
		{
			tutorialPanels[j].SetActive(value: false);
		}
	}

	private void RefreshTutorialByControlMode()
	{
		for (int i = 0; i < keyboardSpecific.Length; i++)
		{
			keyboardSpecific[i].SetActive(Data.saveFile.controlMode == ControlMode.keyboard);
		}
		for (int j = 0; j < gamepadSpecific.Length; j++)
		{
			gamepadSpecific[j].SetActive(Data.saveFile.controlMode == ControlMode.gamepad);
		}
	}

	public void DisplayLevelTitle()
	{
		((Graphic)tm_levelTitle).DOFade(0f, 0f);
		if (R.gs.gameMode == GameMode.demo)
		{
			tm_levelTitle.text = R.TranslationFromKey("The Catacombs");
			tm_stageNumber.text = R.TranslationFromKey("you enter");
		}
		else if (MainManager.I.endlessLevel > 0)
		{
			tm_levelTitle.text = R.TranslationFromKey("you cannot leave");
			((Graphic)tm_levelTitle).DOFade(1f, Player.Acceleration()).OnComplete(() =>
			{
				((Graphic)tm_levelTitle).DOFade(1f, Player.Acceleration()).OnComplete(() =>
				{
					((Graphic)tm_levelTitle).DOFade(0f, Player.Acceleration());
				});
			});
			tm_stageNumber.text = "";
		}
		else
		{
			tm_levelTitle.text = R.TranslationFromKey("LevelName_" + (Data.saveFile.currentGameSave.currentLevel + 1) + (R.LevelIsInHistoricalOrder() ? "_Alt" : ""));
			if (Data.saveFile.currentGameSave.currentLevel == 5)
			{
				tm_stageNumber.text = R.TranslationFromKey("year") + " ???";
			}
			else
			{
				if (Data.saveFile.language != Language.russian)
				{
					tm_stageNumber.text = R.TranslationFromKey("year");
				}
				else
				{
					tm_stageNumber.text = "";
				}
				tm_stageNumber.text += (R.LevelIsInHistoricalOrder() ? R.CurrentLevelConfig().historicalSequenceYear : R.CurrentLevelConfig().associatedYear);
			}
		}
		((Graphic)tm_stageNumber).DOFade(0f, 0f);
		StartCoroutine(DisplayLevelTitleCoroutine());
	}

	private IEnumerator DisplayLevelTitleCoroutine()
	{
		SoundManager.PlaySound("LevelIntro_Heavy");
		((Graphic)tm_stageNumber).DOFade(1f, levelTitleEnterSpeed);
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(levelTitleNameDelay * Player.AccelerationInverseMult());
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		SoundManager.PlaySound("LevelIntro_Light");
		((Graphic)tm_levelTitle).DOFade(1f, levelTitleEnterSpeed);
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds((levelTitleEnterSpeed + levelTitleStayDuration) * Player.AccelerationInverseMult());
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		((Graphic)tm_stageNumber).DOFade(0f, levelTitleExitSpeed);
		((Graphic)tm_levelTitle).DOFade(0f, levelTitleExitSpeed);
	}

	public void DisplayCatacombsMessage(string text)
	{
		if (R.gs.gameMode != GameMode.video)
		{
			StopAllCoroutines();
			catacombsTween.Kill();
			backgroundTween.Kill();
			tm_catacombs.text = text;
			((Graphic)tm).DOFade(0f, 0f);
			image_catacombsMessageBackground.DOFade(0f, 0f);
			StartCoroutine(DisplayCatacombsMessageCoroutine());
		}
	}

	private IEnumerator DisplayCatacombsMessageCoroutine()
	{
		backgroundTween = image_catacombsMessageBackground.DOFade(0.8f, 0.05f);
		catacombsTween = ((Graphic)tm_catacombs).DOFade(1f, 0.05f);
		yield return new WaitForSeconds(1.2f);
		catacombsTween = ((Graphic)tm_catacombs).DOFade(0f, 0.3f);
		backgroundTween = image_catacombsMessageBackground.DOFade(0f, 0.3f);
	}

	public void DisplayPersistentCatacombMessage(string text)
	{
		catacombsTween.Kill();
		image_catacombsMessageBackground.DOFade(0.9f, 0.15f);
		tm_catacombs.text = text;
		catacombsTween = ((Graphic)tm_catacombs).DOFade(1f, 0.15f);
	}

	public void UndisplayPersistentCatacombMessage()
	{
		catacombsTween.Kill();
		catacombsTween = ((Graphic)tm_catacombs).DOFade(0f, 0.15f);
		image_catacombsMessageBackground.DOFade(0f, 0.15f);
	}

	public void HideAll()
	{
		for (int i = 0; i < tutorialPanels.Length; i++)
		{
			tutorialPanels[i].SetActive(value: false);
		}
	}

	public void DisplayTutorialPanel(int id)
	{
		HideAll();
		RefreshTutorialByControlMode();
		StartCoroutine(DisplayTutorialPanelCoroutine(id));
	}

	private IEnumerator DisplayTutorialPanelCoroutine(int id)
	{
		FadeInTutorialPanel(id);
		switch (id)
		{
		case 0:
			if (!CatacombsManager.I)
			{
				yield break;
			}
			break;
		case 1:
		{
			LevelManager.I.moveTutorial.SetActive(value: true);
			for (int i = 0; i < 20; i++)
			{
				MainManager.I.tutorialAcceleration -= 0.035f;
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				yield return new WaitForSeconds(0.05f);
			}
			if (!MainManager.I.playerAlignedInTutorial)
			{
				MainManager.I.tutorialAcceleration = 0.3f;
			}
			break;
		}
		case 2:
			ResourcesUI.I.tutorialGoldDisplayed = true;
			ResourcesUI.I.BlinkGold();
			MainManager.I.showingGold = true;
			break;
		case 5:
			yield return new WaitForSeconds(1f);
			HealthUI.I.BlinkArmor();
			break;
		}
		if (!MainManager.I.playerAlignedInTutorial)
		{
			float elapser = 0f;
			while (elapser < 4.5f)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
		}
		if (id == 1)
		{
			for (int i = 0; i < 20; i++)
			{
				MainManager.I.tutorialAcceleration += 0.035f;
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				yield return new WaitForSeconds(0.05f);
			}
		}
		MainManager.I.tutorialAcceleration = 1f;
		float elapser2 = 0f;
		while (elapser2 < 4.5f)
		{
			while (MainManager.I.gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser2 += Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		FadeOutTutorialPanel(id);
		yield return new WaitForSeconds(0.3f);
		tutorialPanels[id].SetActive(value: false);
		if (id == 1)
		{
			LevelManager.I.moveTutorial.GetComponent<Animator>().SetTrigger("confirm");
			yield return new WaitForSeconds(1f);
			LevelManager.I.moveTutorial.SetActive(value: false);
		}
	}

	public void DisplayTutorialMessage(string text)
	{
		if (R.gs.gameMode != GameMode.video)
		{
			tm.text = text;
			((Graphic)tm).DOFade(0f, 0f);
			tm.fontSize = fontSize_tutorial;
			rt_text.DOAnchorPosY(y_tutorial, 0f);
			unlockedParent.SetActive(value: false);
			StartCoroutine(DisplayTutorialMessageCoroutine());
		}
	}

	private IEnumerator DisplayTutorialMessageCoroutine()
	{
		tutorialTween = ((Graphic)tm).DOFade(1f, fadeSpeed);
		yield return new WaitForSeconds(duration);
		tutorialTween = ((Graphic)tm).DOFade(0f, fadeSpeed);
	}

	public void DisplayTutorialElement(float wait, int id)
	{
		StartCoroutine(DisplayTutorialElementCoroutine(wait, id));
	}

	private IEnumerator DisplayTutorialElementCoroutine(float wait, int id)
	{
		yield return new WaitForSeconds(wait);
		tutorialMessages[id].SetActive(value: true);
		yield return new WaitForSeconds(tutorialMessageDisplayDuration);
		tutorialMessages[id].SetActive(value: false);
	}

	public void DisplayUnlockedMessage(string text, bool item, Sprite mainSprite, Color color)
	{
		tm.text = text;
		tm.fontSize = fontSize_unlockedMessage;
		rt_text.DOAnchorPosY(enterY_unlockedMessage, 0f);
		tm.transform.localScale = Vector3.one * enterSize_unlockedMessage;
		image_itemIcon.gameObject.SetActive(item);
		image_lorePage.gameObject.SetActive(!item);
		image_loreHeader.gameObject.SetActive(!item);
		unlockedParent.SetActive(value: true);
		if (item)
		{
			image_itemIcon.sprite = mainSprite;
			Color color2 = color;
			color2.a = 0f;
			image_itemIcon.color = Color.white;
			image_itemIcon.DOFade(1f, enterSpeed_unlockedMessage);
		}
		else
		{
			image_loreHeader.sprite = mainSprite;
			image_loreHeader.color = new Color(1f, 1f, 1f, 0f);
			image_loreHeader.DOFade(1f, enterSpeed_unlockedMessage);
			image_lorePage.color = new Color(color.r, color.g, color.b, 0f);
			image_lorePage.DOFade(1f, enterSpeed_unlockedMessage);
		}
		StartCoroutine(DisplayUnlockedMessageCoroutine());
	}

	private IEnumerator DisplayUnlockedMessageCoroutine()
	{
		((Graphic)tm).DOFade(1f, enterSpeed_unlockedMessage);
		tm.transform.DOScale(Vector3.one, enterSpeed_unlockedMessage);
		rt_text.DOAnchorPosY(y_unlockedMessage, enterSpeed_unlockedMessage);
		yield return new WaitForSeconds(duration_unlockedMessage);
		((Graphic)tm).DOFade(0f, exitSpeed_unlockedMessage);
		image_loreHeader.DOFade(0f, exitSpeed_unlockedMessage);
		image_lorePage.DOFade(0f, exitSpeed_unlockedMessage);
		image_itemIcon.DOFade(0f, exitSpeed_unlockedMessage);
	}

	public void FadeOut()
	{
		StopAllCoroutines();
		tutorialTween.Kill();
		((Graphic)tm).DOFade(0f, 0.2f);
	}

	private void FadeInTutorialPanel(int id)
	{
		SoundManager.PlaySound("LevelTuto");
		for (int i = 0; i < tutorialPanels[id].transform.childCount; i++)
		{
			if ((bool)tutorialPanels[id].transform.GetChild(i).GetComponent<TextMeshProUGUI>())
			{
				((Graphic)tutorialPanels[id].transform.GetChild(i).GetComponent<TextMeshProUGUI>()).DOFade(0f, 0f);
				tutorialPanels[id].SetActive(value: true);
				((Graphic)tutorialPanels[id].transform.GetChild(i).GetComponent<TextMeshProUGUI>()).DOFade(1f, 0.3f);
			}
			else if ((bool)tutorialPanels[id].transform.GetChild(i).GetComponent<Image>())
			{
				tutorialPanels[id].transform.GetChild(i).GetComponent<Image>().DOFade(0f, 0f);
				tutorialPanels[id].SetActive(value: true);
				tutorialPanels[id].transform.GetChild(i).GetComponent<Image>().DOFade(0.8f, 0.3f);
			}
		}
	}

	private void FadeOutTutorialPanel(int id)
	{
		for (int i = 0; i < tutorialPanels[id].transform.childCount; i++)
		{
			if ((bool)tutorialPanels[id].transform.GetChild(i).GetComponent<TextMeshProUGUI>())
			{
				((Graphic)tutorialPanels[id].transform.GetChild(i).GetComponent<TextMeshProUGUI>()).DOFade(0f, 0.3f);
			}
			else if ((bool)tutorialPanels[id].transform.GetChild(i).GetComponent<Image>())
			{
				tutorialPanels[id].transform.GetChild(i).GetComponent<Image>().DOFade(0f, 0.3f);
			}
		}
	}

	public void BookNotification()
	{
		StartCoroutine(BookNotificationCoroutine());
	}

	private IEnumerator BookNotificationCoroutine()
	{
		bookNotificationAnim.SetTrigger("notify");
		SoundManager.PlaySound("Book_Close");
		yield return new WaitForSeconds(0.2f);
		SoundManager.PlaySound("UnlockTrivia");
	}
}
