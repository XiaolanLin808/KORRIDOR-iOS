using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CatacombsManager : MonoBehaviour
{
	public static CatacombsManager I;

	[SerializeField]
	private CatacombsInteractionManager[] startingInteractionManagers;

	public CatacombsInteractionManager currentInteractionManager;

	[SerializeField]
	private CatacombsInteractionManager sleepInteractionManager;

	[SerializeField]
	private CatacombsTreasureSpot[] catacombsTreasureSpots;

	[SerializeField]
	private CatacombsInteractionManager[] doors;

	public List<int> offeredMercenaries = new List<int>();

	[SerializeField]
	private GameObject backButton;

	[SerializeField]
	private Image[] images_menuMode;

	[SerializeField]
	private TextMeshProUGUI[] tm_menuMode;

	[SerializeField]
	private GameObject menuModeParent;

	[SerializeField]
	private GameObject pauseButton;

	[SerializeField]
	public List<int> useGemIDInDeals = new List<int>();

	public GameObject endPanel;

	public bool leavingScene;

	private AsyncOperation ao;

	public bool switching;

	public bool menuMode;

	private bool quitting;

	public void ClickBack()
	{
		BookManagerUI.I.Hide();
	}

	private void Awake()
	{
		I = this;
		if (!R.init)
		{
			R.toLoad = "Catacombs";
			SceneManager.LoadScene("Init");
		}
	}

	private void GenerateTreasures()
	{
		Data.saveFile.currentGameSave.treasureSpotData = new List<CatacombsTreasureSpotData>();
		for (int i = 0; i < catacombsTreasureSpots.Length; i++)
		{
			CatacombsTreasureSpotData catacombsTreasureSpotData = new CatacombsTreasureSpotData();
			catacombsTreasureSpotData.obtained = false;
			catacombsTreasureSpotData.treasure = CatacombsTreasure.none;
			switch (Random.Range(0, 80))
			{
			case 0:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.gem_damage;
				break;
			case 1:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.gem_reload;
				break;
			case 2:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.gem_regen;
				break;
			case 3:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.gem_armor;
				break;
			case 4:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.gem_holy;
				break;
			case 5:
			case 6:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.mark;
				break;
			case 7:
			case 8:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.reroll;
				break;
			case 9:
			case 10:
				catacombsTreasureSpotData.treasure = CatacombsTreasure.golden;
				break;
			}
			catacombsTreasureSpotData.uniqueID = catacombsTreasureSpots[i].gameObject.name;
			Data.saveFile.currentGameSave.treasureSpotData.Add(catacombsTreasureSpotData);
		}
		Data.saveFile.currentGameSave.treasuresGenerated = true;
		Data.Save();
	}

	private void Start()
	{
		Player.CalculateTotalAmounts();
		BlackScreenUI.I.FadeInInstantly();
		BlackScreenUI.I.FadeOut();
		CameraMovement.I.SetToModeInstantly(R.graphic.cameraMode_bossIntense);
		PlayerDisplay.I.DisplayGun();
		HealthUI.I.SetNoProgression();
		FXManager.StopAllFXs();
		FXManager.ManageLevelExclusiveFXs();
		BookManagerUI.I.Initialize();
		MenuMusicManager.I.Setup();
		if (R.gs.customStart && Data.saveFile.currentGameSave.currentStage <= R.gs.customStart_stage && !R.InTutorial())
		{
			R.customStartedInCatacombs = true;
			Player.StartNewGame();
			Data.saveFile.currentGameSave.currentStage = R.gs.customStart_stage;
			if (Data.saveFile.currentGameSave.currentStage <= 1)
			{
				Data.saveFile.currentGameSave.currentLevel = 0;
			}
			else
			{
				Data.saveFile.currentGameSave.currentLevel = R.gs.customStart_level;
			}
			ItemPickerUI.I.StartPicking();
		}
		if (R.gs.customStart && Data.saveFile.currentGameSave.currentStage > 0)
		{
			Data.saveFile.playedTutorial = true;
		}
		catacombsTreasureSpots = Object.FindObjectsByType<CatacombsTreasureSpot>(FindObjectsSortMode.InstanceID);
		if (!Data.saveFile.currentGameSave.treasuresGenerated)
		{
			GenerateTreasures();
		}
		CatacombsInteractionManager[] array = Object.FindObjectsByType<CatacombsInteractionManager>(FindObjectsSortMode.InstanceID);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Deactivate();
		}
		CorridorManager.I.Setup(hide: true);
		if (Data.saveFile.currentGameSave.currentCatacombsMenu >= 0)
		{
			menuModeParent.SetActive(value: true);
			currentInteractionManager = doors[Data.saveFile.currentGameSave.currentCatacombsMenu];
			currentInteractionManager.Activate();
			StartMenuMode(Data.saveFile.currentGameSave.currentCatacombsMenu);
			BlackScreenUI.I.FadeOut();
			if (Player.RevengeMultiplier() > 0f)
			{
				PlayerAnimation.I.Revenge();
			}
			PlayerDisplay.I.RefreshNewNotification();
			ItemsUI.I.RefreshBannedFavored();
			return;
		}
		menuModeParent.SetActive(value: false);
		for (int j = 0; j < images_menuMode.Length; j++)
		{
			images_menuMode[j].color = new Color(1f, 1f, 1f, 0f);
		}
		for (int k = 0; k < tm_menuMode.Length; k++)
		{
			tm_menuMode[k].color = new Color(1f, 1f, 1f, 0f);
		}
		Player.ResetGameplayValues();
		if (Data.saveFile.currentGameSave.currentStage > 0)
		{
			currentInteractionManager = startingInteractionManagers[Data.saveFile.currentGameSave.currentLevel];
			if (Player.RerollsPerLevel() > 0f)
			{
				Data.saveFile.currentGameSave.rerolls += (int)Player.RerollsPerLevel();
			}
		}
		else
		{
			currentInteractionManager = sleepInteractionManager;
		}
		currentInteractionManager.Activate();
		if (Player.RevengeMultiplier() > 0f)
		{
			PlayerAnimation.I.Revenge();
		}
		PlayerDisplay.I.RefreshNewNotification();
		ItemsUI.I.RefreshBannedFavored();
	}

	private void Update()
	{
		FXManager.FXUpdate();
		AmbianceManager.I.VolumeUpdate();
		PlayerDisplay.I.DisplayUpdate();
		SoundManager.SoundUpdate();
		PlayerAnimation.I.AnimationUpdate();
		backButton.gameObject.SetActive(BookManagerUI.I.parent.activeInHierarchy);
		for (int i = 0; i < catacombsTreasureSpots.Length; i++)
		{
			catacombsTreasureSpots[i].TreasureSpotUpdate();
		}
		if (In.PausePressed() && !menuMode)
		{
			if (BookManagerUI.I.parent.activeInHierarchy)
			{
				BookManagerUI.I.Hide();
			}
			else if (SettingsUI.I.parent.activeInHierarchy)
			{
				SettingsUI.I.Hide(animate: true);
			}
			else if (PauseUI.I.parent.activeInHierarchy)
			{
				PauseUI.I.Hide();
			}
			else
			{
				for (int j = 0; j < doors.Length; j++)
				{
					if (currentInteractionManager == doors[j])
					{
						StartMenuMode(j);
						return;
					}
				}
				PauseUI.I.Display();
			}
		}
		currentInteractionManager.InteractionUpdate();
		if (In.RerollPressed() && Data.saveFile.currentGameSave.rerolls > 0)
		{
			ClickReroll();
		}
	}

	public void TryOfferItem(string itemID)
	{
		currentInteractionManager.TryOfferItem(itemID);
	}

	public void ClickPause()
	{
		if (menuMode)
		{
			return;
		}
		for (int i = 0; i < doors.Length; i++)
		{
			if (currentInteractionManager == doors[i])
			{
				StartMenuMode(i);
				return;
			}
		}
		if (PauseUI.I.parent.activeInHierarchy)
		{
			PauseUI.I.Hide();
		}
		else
		{
			PauseUI.I.Display();
		}
	}

	public void ClickReroll()
	{
		CatacombsInteractionManager_Shop catacombsInteractionManager_Shop = currentInteractionManager as CatacombsInteractionManager_Shop;
		if (!(catacombsInteractionManager_Shop == null) && catacombsInteractionManager_Shop.deployed && catacombsInteractionManager_Shop.canReroll && !catacombsInteractionManager_Shop.shopDisplay.inSequence)
		{
			catacombsInteractionManager_Shop.Reroll();
			Data.saveFile.currentGameSave.rerolls--;
			Analytics.CheckRerollCount();
			SoundManager.PlaySound("Reroll");
			PlayerAnimation.I.PickupItem();
		}
	}

	public void BackToMenu()
	{
		if (!leavingScene)
		{
			Data.ResetGameSave();
			Data.Save();
			StartCoroutine(GoToSceneCoroutine("Menu"));
		}
	}

	public void NextLevel()
	{
		if (Data.saveFile.currentGameSave.currentLevel == currentInteractionManager.associatedLevel)
		{
			MessageUI.I.DisplayCatacombsMessage("cleared");
			return;
		}
		Data.saveFile.currentGameSave.currentLevel = currentInteractionManager.associatedLevel;
		Data.Save();
		if (R.gs.skipLevelsFromCatacombs)
		{
			SwitchInteraction(startingInteractionManagers[Data.saveFile.currentGameSave.currentLevel]);
		}
		else
		{
			StartCoroutine(GoToSceneCoroutine("Main"));
		}
	}

	private IEnumerator GoToSceneCoroutine(string scene)
	{
		if (leavingScene)
		{
			yield return null;
		}
		leavingScene = true;
		MenuMusicManager.I.Stop();
		ao = SceneManager.LoadSceneAsync(scene);
		ao.allowSceneActivation = false;
		BlackScreenUI.I.FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
		ao.allowSceneActivation = true;
	}

	public void SwitchInteraction(CatacombsInteractionManager next)
	{
		if (!switching)
		{
			Analytics.CheckHasDiscoveredAllRooms(next.name);
			StartCoroutine(SwitchInteractionCoroutine(next));
		}
	}

	public void GoToSorbonne()
	{
		SoundManager.PlaySound("Sleep");
		CameraMovement.I.SorbonneZoom();
		StartCoroutine(SwitchInteractionCoroutine(doors[5]));
	}

	private IEnumerator SwitchInteractionCoroutine(CatacombsInteractionManager next)
	{
		switching = true;
		BlackScreenUI.I.FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed);
		currentInteractionManager.Deactivate();
		BlackScreenUI.I.FadeOut();
		MessageUI.I.UndisplayPersistentCatacombMessage();
		bool alternatePlacement = false;
		if (currentInteractionManager.gameObject.name == "CatacombScene_Rome")
		{
			if (next.gameObject.name == "CatacombScene_Lyon")
			{
				alternatePlacement = true;
			}
		}
		else if (currentInteractionManager.gameObject.name == "CatacombScene_Antioch")
		{
			if (next.gameObject.name == "CatacombScene_Naples")
			{
				alternatePlacement = true;
			}
		}
		else if (currentInteractionManager.gameObject.name == "CatacombScene_Paris")
		{
			if (next.gameObject.name == "CatacombScene_Lisbon")
			{
				alternatePlacement = true;
			}
		}
		else if (currentInteractionManager.gameObject.name == "CatacombScene_Constantinople" && next.gameObject.name == "CatacombScene_Rome")
		{
			alternatePlacement = true;
		}
		next.Activate(alternatePlacement);
		currentInteractionManager = next;
		switching = false;
		if (next == doors[1] && Data.saveFile.LevelStatsByLevelID(1).stats[0].count > 0f && !Data.saveFile.pauseTutorial)
		{
			Data.saveFile.pauseTutorial = true;
			MessageUI.I.DisplayTutorialPanel(0);
		}
		if (next == doors[5] && Data.saveFile.currentGameSave.bossScrolls.Count > 0)
		{
			yield return new WaitForSeconds(1f);
			PlayerDisplay.I.LooseScrolls();
			SoundManager.PlaySound("Fire");
			yield return new WaitForSeconds(0.2f);
			Data.saveFile.currentGameSave.bossScrolls.Clear();
		}
		Data.Save();
	}

	public void SellFeedback(bool gold, Vector3 pos)
	{
		StartCoroutine(SellSoundCoroutine(gold, pos));
	}

	private IEnumerator SellSoundCoroutine(bool gold, Vector3 pos)
	{
		yield return new WaitForSeconds(0.05f);
		if (gold)
		{
			FXManager.PlayFX("Sell_Gold", pos);
		}
		else
		{
			FXManager.PlayFX("Sell_Mark", pos);
		}
		yield return new WaitForSeconds(0.1f);
		if (gold)
		{
			SoundManager.PlaySound("Sell_Gold");
		}
		else
		{
			SoundManager.PlaySound("Mark");
		}
	}

	public bool TryBanRune(ItemConfig config)
	{
		if (Data.saveFile.currentGameSave.bannedItems.Contains(config.ItemId))
		{
			return false;
		}
		Data.saveFile.currentGameSave.bannedItems.Add(config.ItemId);
		Analytics.AddBannedItem(config.ItemId);
		ItemsUI.I.RefreshBannedFavored();
		return true;
	}

	public void FavorRune(ItemConfig config)
	{
		Data.saveFile.currentGameSave.favoredItems.Add(config.ItemId);
		ItemsUI.I.RefreshBannedFavored();
	}

	public void StartMenuMode(int doorID)
	{
		menuMode = true;
		Data.saveFile.currentGameSave.currentCatacombsMenu = doorID;
		Data.Save();
		pauseButton.SetActive(value: false);
		if (currentInteractionManager != doors[doorID])
		{
			SwitchInteraction(doors[doorID]);
		}
		menuModeParent.SetActive(value: true);
		for (int i = 0; i < images_menuMode.Length; i++)
		{
			images_menuMode[i].DOColor(Color.white, 1f);
		}
		for (int j = 0; j < tm_menuMode.Length; j++)
		{
			tm_menuMode[j].DOColor(Color.white, 1f);
		}
	}

	private void OnApplicationQuit()
	{
		Analytics.SendDataToDiscord(this);
		Analytics.SendDataToGoogleSheet(this, 0);
	}

	public void ClickQuit()
	{
		if (!quitting)
		{
			Analytics.SendDataToDiscord(this);
			Analytics.SendDataToGoogleSheet(this, 0);
			StartCoroutine(QuitCoroutine());
		}
	}

	private IEnumerator QuitCoroutine()
	{
		Application.runInBackground = true;
		quitting = true;
		BlackScreenUI.I.FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
		Application.Quit();
	}

	public void Restart()
	{
		if (!leavingScene)
		{
			FXManager.StopAllFXs();
			Analytics.GameRestarted();
			Data.ResetGameSave();
			Data.Save();
			if (Data.saveFile.sleeping)
			{
				StartCoroutine(GoToSceneCoroutine("Catacombs"));
			}
			else
			{
				StartCoroutine(GoToSceneCoroutine("Main"));
			}
		}
	}
}
