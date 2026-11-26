using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
	public static MenuManager I;

	private bool starting;

	[SerializeField]
	private GameObject[] mainButtons;

	public GameObject backButton;

	[SerializeField]
	private Animator doorAnim;

	[SerializeField]
	private GameObject bookNotification;

	[SerializeField]
	private GameObject continuePrompt;

	[SerializeField]
	private TextMeshProUGUI tm_continuePromptLevel;

	[SerializeField]
	private TextMeshProUGUI tm_continuePromptLevelName;

	[SerializeField]
	private GameObject creditsMenu;

	[SerializeField]
	private Animator playerAnimator;

	[SerializeField]
	private GameObject leaderboardDisablingParent;

	[SerializeField]
	private GameObject bedDisablingParent;

	[SerializeField]
	private GameObject skull;

	[SerializeField]
	private GameObject sleepButton;

	[SerializeField]
	private GameObject[] hiddenElements_beforeFirstLevel;

	[SerializeField]
	private GameObject[] hiddenElements_startLevel;

	[SerializeField]
	private GameObject[] demoButtons;

	[SerializeField]
	private Light backLight;

	[SerializeField]
	private Light doorLight;

	[SerializeField]
	private Light ambiantLight;

	[SerializeField]
	private Image image_title;

	[SerializeField]
	private TextMeshProUGUI tm_subtitle;

	[SerializeField]
	private Volume menuVolume;

	[SerializeField]
	private SkinnedMeshRenderer[] skinnedMR_bodyParts;

	private float lightIntensity_backLight;

	private float lightIntensity_doorLight;

	private float lightIntensity_ambiantLight;

	public bool waitingForTutorialBookClosing;

	private bool torchLit;

	[SerializeField]
	private PanelMovementUI panelMovement_credits;

	[SerializeField]
	private Image creditsBackground;

	private float creditsBackgroundOpacity;

	[SerializeField]
	private GameObject torchLight;

	[SerializeField]
	private Animator torchLightAnimator;

	[SerializeField]
	private Animator buttonsAnimator;

	[SerializeField]
	private GameObject videoCustomStartPanel;

	[SerializeField]
	private Camera cameraParent;

	private int cameraModeID;

	[SerializeField]
	private CameraModeConfig[] cameraModes;

	[SerializeField]
	private VolumeProfile menuProfile;

	[SerializeField]
	private GameObject bedGraphics;

	[SerializeField]
	private GameObject[] rerollBowls;

	[SerializeField]
	private GameObject parisKey;

	[SerializeField]
	private GameObject fireBall;

	[SerializeField]
	private GameObject ladder;

	[SerializeField]
	private GameObject pipe;

	[SerializeField]
	private GameObject abbotHat;

	[SerializeField]
	private GameObject crown;

	[SerializeField]
	private MeshRenderer mr_crown;

	[SerializeField]
	private Material mat_bronze;

	[SerializeField]
	private Material mat_silver;

	[SerializeField]
	private Material mat_gold;

	[SerializeField]
	private GameObject startButton;

	[SerializeField]
	private GameObject buttonsParent;

	private AsyncOperation ao;

	[SerializeField]
	private GameObject confirmResetPrompt;

	[SerializeField]
	private Image image_resetFill;

	private void Awake()
	{
		I = this;
		if (!R.init)
		{
			R.toLoad = "Menu";
			SceneManager.LoadScene("Init");
			return;
		}
		lightIntensity_doorLight = doorLight.intensity;
		lightIntensity_backLight = backLight.intensity;
		lightIntensity_ambiantLight = ambiantLight.intensity;
		creditsMenu.SetActive(value: false);
		panelMovement_credits.Raise(sound: false);
		creditsBackgroundOpacity = creditsBackground.color.a;
		creditsBackground.DOFade(0f, 0f);
	}

	private void OnRanksReadyTest(bool a, int b)
	{
		bool isInTopRank = SteamTools.isInTopRank;
		int bestReceivedRank = SteamTools.bestReceivedRank;
		int num = 0;
		if (isInTopRank)
		{
			num = ((bestReceivedRank == 1) ? 3 : ((bestReceivedRank >= 6) ? 1 : 2));
		}
		if (Data.saveFile.championTier < num)
		{
			Data.saveFile.championTier = num;
			Data.Save();
		}
	}

	private void Start()
	{
		Data.saveFile.UnlockItems();
		Analytics.InitializeSteam();
		if (SteamManager.Initialized)
		{
			SteamTools.Init();
		}
		SteamTools.OnPlayerRankDownloaded += OnRanksReadyTest;
		SteamTools.RequestRankRefreshWhenReady();
		videoCustomStartPanel.SetActive(value: false);
		bool flag = false;
		if (Data.saveFile.playedTutorial)
		{
			if (!Data.saveFile.unlockedItems.Contains("rune_radius"))
			{
				Data.saveFile.unlockedItems.Add("rune_radius");
				Data.saveFile.collectionNewItems.Add("rune_radius");
				Data.saveFile.forcedItemsInNextChoice.Add("rune_radius");
			}
			if (!Data.saveFile.banPages[5])
			{
				Data.saveFile.banPages[5] = true;
			}
			flag = true;
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			tm_subtitle.text = "demo";
			LevelStatsData levelStatsData = Data.saveFile.LevelStatsByLevelID(0);
			if (levelStatsData.stats[1].Count() < 1f)
			{
				levelStatsData.stats[1].count = 1f;
			}
			if (levelStatsData.stats[4].Count() < 1f)
			{
				levelStatsData.stats[4].count = 1f;
			}
			flag = true;
		}
		else if (R.gs.gameMode == GameMode.beta)
		{
			tm_subtitle.text = "beta";
		}
		else if (R.gs.gameMode == GameMode.video)
		{
			tm_subtitle.text = "video build";
			videoCustomStartPanel.SetActive(value: true);
			Data.Reset();
		}
		else
		{
			tm_subtitle.text = "";
		}
		if (R.gs.customStart || R.gs.openCatacombs)
		{
			Data.saveFile.playedOnce = true;
		}
		if (flag)
		{
			Data.Save();
		}
		BookManagerUI.I.Initialize();
		for (int i = 0; i < demoButtons.Length; i++)
		{
			demoButtons[i].SetActive(value: false);
		}
		if (!Data.saveFile.playedOnce && R.gs.gameMode != GameMode.video)
		{
			buttonsParent.SetActive(value: false);
			torchLight.SetActive(value: false);
			skull.SetActive(value: false);
			leaderboardDisablingParent.SetActive(value: false);
			bedDisablingParent.SetActive(value: false);
			doorLight.intensity = 0f;
			backLight.intensity = 0f;
			ambiantLight.intensity = 0f;
			AmbianceManager.I.audioSource_torch.gameObject.SetActive(value: false);
			playerAnimator.SetFloat("MenuBlend", 1f);
			for (int j = 0; j < hiddenElements_beforeFirstLevel.Length; j++)
			{
				hiddenElements_beforeFirstLevel[j].SetActive(value: false);
			}
			for (int k = 0; k < hiddenElements_startLevel.Length; k++)
			{
				hiddenElements_startLevel[k].SetActive(value: false);
			}
		}
		else
		{
			for (int l = 0; l < hiddenElements_beforeFirstLevel.Length; l++)
			{
				hiddenElements_beforeFirstLevel[l].SetActive(value: true);
			}
			for (int m = 0; m < hiddenElements_startLevel.Length; m++)
			{
				hiddenElements_startLevel[m].SetActive(value: true);
			}
			if (R.gs.gameMode == GameMode.demo)
			{
				for (int n = 0; n < demoButtons.Length; n++)
				{
					demoButtons[n].SetActive(value: true);
				}
			}
		}
		for (int num = 0; num < rerollBowls.Length; num++)
		{
			rerollBowls[num].SetActive(value: false);
		}
		if (R.gs.gameMode != GameMode.demo)
		{
			for (int num2 = 0; num2 < Data.saveFile.usedUniqueObjects.Count; num2++)
			{
				switch (Data.saveFile.usedUniqueObjects[num2])
				{
				case CatacombsUniqueObjectName.rerollBowl_rome:
					rerollBowls[0].SetActive(value: true);
					break;
				case CatacombsUniqueObjectName.rerollBowl_clermont:
					rerollBowls[1].SetActive(value: true);
					break;
				case CatacombsUniqueObjectName.rerollBowl_malta:
					rerollBowls[2].SetActive(value: true);
					break;
				}
			}
		}
		if (Data.saveFile.sawLight)
		{
			for (int num3 = 0; num3 < skinnedMR_bodyParts.Length; num3++)
			{
				skinnedMR_bodyParts[num3].material = R.graphic.mat_playersun;
			}
		}
		DisplayMainButtons();
		BlackScreenUI.I.StartNormal();
		MenuMusicManager.I.Setup();
	}

	private void RefreshBookNotification()
	{
		bool flag = false;
		for (int i = 0; i < R.ls.levels.Length; i++)
		{
			if (BookManagerUI.I.HasNewTrivia(i))
			{
				flag = true;
				break;
			}
		}
		bookNotification.SetActive(Data.saveFile.HasNewItem() | flag);
		parisKey.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_clermontParis));
		fireBall.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_lyonToAvignon));
		ladder.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_antiochToIstanbul));
		pipe.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_lisbonToMalta));
	}

	private void Update()
	{
		AmbianceManager.I.VolumeUpdate();
		SoundManager.SoundUpdate();
		sleepButton.SetActive(Data.saveFile.usedUniqueObjects.Contains(CatacombsUniqueObjectName.bed));
		bedGraphics.SetActive(Data.saveFile.usedUniqueObjects.Contains(CatacombsUniqueObjectName.bed));
		switch (Data.saveFile.championTier)
		{
		case 0:
			crown.SetActive(value: false);
			break;
		case 1:
			crown.SetActive(value: true);
			mr_crown.material = mat_bronze;
			break;
		case 2:
			crown.SetActive(value: true);
			mr_crown.material = mat_silver;
			break;
		case 3:
			crown.SetActive(value: true);
			mr_crown.material = mat_gold;
			break;
		}
		menuVolume.enabled = (Data.saveFile.postProcessing ? true : false);
		if (Data.saveFile.colorblindness != 0)
		{
			if (menuVolume.profile != R.graphic.profiles_colorblindness[Data.saveFile.colorblindness])
			{
				menuVolume.profile = R.graphic.profiles_colorblindness[Data.saveFile.colorblindness];
			}
		}
		else if (menuVolume.profile != menuProfile)
		{
			menuVolume.profile = menuProfile;
		}
		if (waitingForTutorialBookClosing && (!BookManagerUI.I.parent.activeInHierarchy || R.gs.gameMode == GameMode.video))
		{
			waitingForTutorialBookClosing = false;
			ActivateStartInTutorial();
		}
		if (R.gs.gameMode == GameMode.video)
		{
			skull.SetActive(value: false);
			leaderboardDisablingParent.SetActive(value: false);
			bedDisablingParent.SetActive(value: false);
			image_title.gameObject.SetActive(value: true);
			buttonsParent.SetActive(value: true);
			image_title.DOFade(1f, 0f);
		}
		ItemUnlockedUI.I.DisplayUpdate();
		bool flag = true;
		if (SettingsUI.I.displayed)
		{
			if (cameraModeID != 1)
			{
				cameraModeID = 1;
				flag = true;
			}
		}
		else if (LeaderboardUI.I.displayed)
		{
			if (cameraModeID != 2)
			{
				cameraModeID = 2;
				flag = true;
			}
		}
		else if (cameraModeID != 0)
		{
			cameraModeID = 0;
			flag = true;
		}
		if (flag)
		{
			flag = false;
			cameraParent.transform.DOMove(cameraModes[cameraModeID].position, 0.5f);
			cameraParent.transform.DORotate(cameraModes[cameraModeID].eulerRotation, 0.5f);
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			ClickBack();
		}
	}

	public void ClickPlay()
	{
		if (!starting)
		{
			Data.saveFile.sleeping = false;
			doorAnim.SetTrigger("open");
			StartNewGame();
		}
	}

	public void ActivateStartInTutorial()
	{
		StartCoroutine(ActivateStartInTutorialCoroutine());
	}

	private IEnumerator ActivateStartInTutorialCoroutine()
	{
		yield return new WaitForSeconds(0.5f);
		torchLight.SetActive(value: true);
		torchLightAnimator.SetTrigger("start");
		SoundManager.PlaySound("TorchLight");
		ambiantLight.DOIntensity(lightIntensity_ambiantLight, 0.3f);
		backLight.DOIntensity(lightIntensity_backLight, 0.3f);
		doorLight.DOIntensity(lightIntensity_doorLight, 0.3f);
		torchLit = true;
		startButton.SetActive(value: true);
		yield return new WaitForSeconds(0.2f);
		AmbianceManager.I.audioSource_torch.gameObject.SetActive(value: true);
		for (int i = 0; i < 40; i++)
		{
			playerAnimator.SetFloat("MenuBlend", 1f - (float)i * 0.025f);
			yield return new WaitForSeconds(0.0375f);
		}
		image_title.gameObject.SetActive(value: true);
		image_title.color = new Color(1f, 1f, 1f, 0f);
		image_title.DOFade(1f, 2f);
		yield return new WaitForSeconds(0.5f);
		buttonsParent.SetActive(value: true);
		buttonsAnimator.SetTrigger("appear");
	}

	public void StartNewGame()
	{
		Player.StartNewGame();
		StartCoroutine(GoToSceneCoroutine("Main"));
	}

	private IEnumerator GoToSceneCoroutine(string scene)
	{
		MenuMusicManager.I.Stop();
		starting = true;
		ao = SceneManager.LoadSceneAsync(scene);
		ao.allowSceneActivation = false;
		if (R.gs.doLoadingScreen)
		{
			BlackScreenUI.I.LoadingScreen();
			yield return new WaitForSeconds(R.gs.loadingScreenTime - 1f);
			yield return new WaitForSeconds(1f);
			yield return new WaitForEndOfFrame();
			ao.allowSceneActivation = true;
		}
		else
		{
			BlackScreenUI.I.FadeIn();
			yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
			ao.allowSceneActivation = true;
		}
	}

	private void OnApplicationQuit()
	{
		Analytics.SendDataToDiscord(this);
		Analytics.SendDataToGoogleSheet(this, 0);
	}

	public void ClickQuit()
	{
		if (!starting)
		{
			Analytics.SendDataToDiscord(this);
			Analytics.SendDataToGoogleSheet(this, 0);
			StartCoroutine(QuitCoroutine());
		}
	}

	private IEnumerator QuitCoroutine()
	{
		Application.runInBackground = true;
		starting = true;
		BlackScreenUI.I.FadeIn();
		playerAnimator.SetTrigger("headInArmor");
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
		Application.Quit();
	}

	public void OpenBook()
	{
		BookManagerUI.I.Display();
		HideMainButtons();
	}

	public void OpenLeaderboard()
	{
		LeaderboardUI.I.Display();
		HideMainButtons();
	}

	public void OpenSettings()
	{
		SettingsUI.I.Display();
		HideMainButtons();
		HideConfirmResetPrompt();
	}

	public void ClickBack()
	{
		SoundManager.PlaySound("Click2");
		BookManagerUI.I.Hide();
		CursorUI.I.StopHovering();
		if (LeaderboardUI.I.parent.activeInHierarchy)
		{
			LeaderboardUI.I.Hide(animate: true);
		}
		if (SettingsUI.I.parent.activeInHierarchy)
		{
			SettingsUI.I.Hide(animate: true);
		}
		DisplayMainButtons();
	}

	public void OpenCredits()
	{
		creditsMenu.SetActive(value: true);
		panelMovement_credits.Lower(animate: true);
		creditsBackground.DOFade(creditsBackgroundOpacity, panelMovement_credits.panelLoweringSpeed);
		HideMainButtons();
	}

	private void HideMainButtons()
	{
		for (int i = 0; i < mainButtons.Length; i++)
		{
			mainButtons[i].SetActive(value: false);
		}
		backButton.SetActive(value: true);
	}

	private void DisplayMainButtons()
	{
		continuePrompt.SetActive(value: false);
		backButton.SetActive(value: false);
		RefreshBookNotification();
		if (creditsMenu.activeInHierarchy)
		{
			StartCoroutine(CloseCreditsCoroutine());
			return;
		}
		for (int i = 0; i < mainButtons.Length; i++)
		{
			mainButtons[i].SetActive(value: true);
		}
		if (Data.saveFile.playedOnce)
		{
			return;
		}
		for (int j = 0; j < hiddenElements_beforeFirstLevel.Length; j++)
		{
			hiddenElements_beforeFirstLevel[j].SetActive(value: false);
		}
		if (torchLit)
		{
			for (int k = 0; k < hiddenElements_startLevel.Length; k++)
			{
				hiddenElements_startLevel[k].SetActive(value: true);
			}
		}
		else
		{
			for (int l = 0; l < hiddenElements_startLevel.Length; l++)
			{
				hiddenElements_startLevel[l].SetActive(value: false);
			}
		}
	}

	private IEnumerator CloseCreditsCoroutine()
	{
		panelMovement_credits.Raise();
		creditsBackground.DOFade(0f, panelMovement_credits.panelRaisingSpeed);
		for (int i = 0; i < mainButtons.Length; i++)
		{
			mainButtons[i].SetActive(value: true);
		}
		if (!Data.saveFile.playedOnce)
		{
			for (int j = 0; j < hiddenElements_beforeFirstLevel.Length; j++)
			{
				hiddenElements_beforeFirstLevel[j].SetActive(value: false);
			}
			if (torchLit)
			{
				for (int k = 0; k < hiddenElements_startLevel.Length; k++)
				{
					hiddenElements_startLevel[k].SetActive(value: true);
				}
			}
			else
			{
				for (int l = 0; l < hiddenElements_startLevel.Length; l++)
				{
					hiddenElements_startLevel[l].SetActive(value: false);
				}
			}
		}
		yield return new WaitForSeconds(panelMovement_credits.panelRaisingSpeed);
		creditsMenu.SetActive(value: false);
	}

	public void ReplayTutorial()
	{
		R.gs.customStart = false;
		R.gs.customStart_segment = 0;
		R.gs.customStart_level = 0;
		R.gs.customStart_stage = 0;
		Data.saveFile.playedTutorial = false;
		StartNewGame();
	}

	public void ClickVideoStartCustom_Boss(int levelID)
	{
		if (starting)
		{
			return;
		}
		Data.saveFile.playedTutorial = true;
		R.gs.customStart = true;
		R.gs.customStart_segment = 30;
		R.gs.customStart_level = 0;
		R.gs.customStart_stage = 0;
		R.gs.skipLevelsFromCatacombs = false;
		if (levelID < 0)
		{
			R.gs.customStart_level = 1;
			R.gs.customStart_stage = 1;
			R.gs.skipLevelsFromCatacombs = true;
			Player.StartNewGame();
			StartCoroutine(GoToSceneCoroutine("Catacombs"));
			return;
		}
		R.gs.customStart_level = levelID;
		switch (levelID)
		{
		case 1:
		case 2:
			R.gs.customStart_stage = 1;
			break;
		case 3:
		case 4:
			R.gs.customStart_stage = 2;
			break;
		case 5:
		case 6:
		case 7:
			R.gs.customStart_stage = levelID;
			R.gs.customStart_level = 5;
			break;
		}
		Data.saveFile.currentGameSave.currentLevel = R.gs.customStart_level;
		Data.saveFile.currentGameSave.currentStage = R.gs.customStart_stage;
		Player.StartNewGame();
		StartCoroutine(GoToSceneCoroutine("Main"));
	}

	public void ClickSleep()
	{
		if (Data.saveFile.usedUniqueObjects.Contains(CatacombsUniqueObjectName.bed))
		{
			Player.StartNewGame();
			Data.saveFile.sleeping = true;
			StartCoroutine(GoToSceneCoroutine("Catacombs"));
		}
	}

	public void ClickVideoStartCustom(int levelID)
	{
		if (starting)
		{
			return;
		}
		Data.saveFile.playedTutorial = true;
		R.gs.customStart = false;
		R.gs.customStart_segment = 0;
		R.gs.customStart_level = 0;
		R.gs.customStart_stage = 0;
		R.gs.skipLevelsFromCatacombs = false;
		if (levelID > 0)
		{
			R.gs.customStart = true;
			R.gs.customStart_level = levelID;
			switch (levelID)
			{
			case 1:
			case 2:
				R.gs.customStart_stage = 1;
				break;
			case 3:
			case 4:
				R.gs.customStart_stage = 2;
				break;
			case 5:
			case 6:
			case 7:
				R.gs.customStart_stage = levelID;
				R.gs.customStart_level = 5;
				break;
			}
			Data.saveFile.currentGameSave.currentLevel = R.gs.customStart_level;
			Data.saveFile.currentGameSave.currentStage = R.gs.customStart_stage;
		}
		else if (levelID < 0)
		{
			R.gs.customStart = true;
			R.gs.customStart_level = 1;
			R.gs.customStart_stage = 1;
			R.gs.skipLevelsFromCatacombs = true;
			Player.StartNewGame();
			StartCoroutine(GoToSceneCoroutine("Catacombs"));
			return;
		}
		Player.StartNewGame();
		StartCoroutine(GoToSceneCoroutine("Main"));
	}

	public void DisplayConfirmResetPrompt()
	{
		confirmResetPrompt.SetActive(value: true);
	}

	public void HideConfirmResetPrompt()
	{
		confirmResetPrompt.SetActive(value: false);
	}

	public void ConfirmResetUpdate()
	{
		image_resetFill.fillAmount += Time.deltaTime;
		if (image_resetFill.fillAmount >= 1f)
		{
			HideConfirmResetPrompt();
			ResetGame();
		}
	}

	public void ResetGame()
	{
		R.resetting = true;
		R.toLoad = "Menu";
		SceneManager.LoadScene("Init");
	}
}
