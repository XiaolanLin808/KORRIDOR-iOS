using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Init : MonoBehaviour
{
	public static Init I;

	[SerializeField]
	private GameSettings gs;

	[SerializeField]
	private LevelSettings ls;

	[SerializeField]
	private FXSettings fx;

	[SerializeField]
	private SoundSettings sound;

	[SerializeField]
	private MusicSettings music;

	[SerializeField]
	private PlayerSettings player;

	[SerializeField]
	private GraphicSettings graphic;

	[SerializeField]
	private LevelSettings ls_demo;

	[SerializeField]
	private FXSettings fx_demo;

	[SerializeField]
	private GameObject betaPanel;

	[SerializeField]
	private GameObject videoPanel;

	[SerializeField]
	private TMP_InputField inputField_videoPanel;

	private bool starting;

	private AsyncOperation ao;

	private void Awake()
	{
		I = this;
	}

	private void Start()
	{
		R.gs = gs;
		if (gs.gameMode == GameMode.demo)
		{
			R.ls = ls_demo;
			R.fx = fx_demo;
		}
		else
		{
			R.ls = ls;
			R.fx = fx;
		}
		R.player = player;
		R.sound = sound;
		R.music = music;
		R.graphic = graphic;
		Data.Load();
		Resolution currentResolution = Screen.currentResolution;
		switch (Data.saveFile.displayMode)
		{
		case FullScreenMode.ExclusiveFullScreen:
			Screen.fullScreen = true;
			Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
			Screen.SetResolution(currentResolution.width, currentResolution.height, FullScreenMode.ExclusiveFullScreen, currentResolution.refreshRateRatio);
			break;
		case FullScreenMode.FullScreenWindow:
			Screen.fullScreen = true;
			Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
			Screen.SetResolution(currentResolution.width, currentResolution.height, FullScreenMode.FullScreenWindow, currentResolution.refreshRateRatio);
			break;
		case FullScreenMode.Windowed:
			Screen.fullScreen = false;
			Screen.fullScreenMode = FullScreenMode.Windowed;
			Screen.SetResolution(1280, 720, FullScreenMode.Windowed, currentResolution.refreshRateRatio);
			break;
		}
		Screen.fullScreenMode = Data.saveFile.displayMode;
		Application.targetFrameRate = Data.saveFile.targetFrameRate;
		if (HDROutputSettings.main.available)
		{
			HDROutputSettings.main.RequestHDRModeChange(Data.saveFile.hdr);
		}
		Analytics.AnalyticsDataInitialization();
		if (!R.init)
		{
			FXManager.Initialize();
			SoundManager.Initialize();
			R.SetupLocalization();
			R.init = true;
		}
		if (R.gs.generateMusicCurves)
		{
			for (int i = 0; i < R.ls.levels.Length; i++)
			{
				if (R.ls.levels[i].music != null)
				{
					R.ls.levels[i].GetMusicCurve();
				}
			}
		}
		if (string.IsNullOrEmpty(R.toLoad))
		{
			R.toLoad = R.gs.startingScene;
		}
		if (R.gs.gameMode == GameMode.debug)
		{
			Application.targetFrameRate = 30;
			Data.saveFile.targetFrameRate = 30;
		}
		if (R.gs.gameMode == GameMode.beta || (R.gs.gameMode == GameMode.video && R.gs.doLoadingScreen))
		{
			BlackScreenUI.I.FadeOut();
			betaPanel.SetActive(R.gs.gameMode == GameMode.beta);
			videoPanel.SetActive(R.gs.gameMode == GameMode.video);
		}
		else
		{
			LoadFirstScene();
		}
	}

	public void OnVideoPanelInputFieldValueChanged()
	{
		if (inputField_videoPanel.text.ToUpper() == "SULFUR")
		{
			inputField_videoPanel.interactable = false;
			SoundManager.PlaySound("OpenDoor");
			LoadFirstScene();
		}
	}

	public void LoadFirstScene()
	{
		if (!starting)
		{
			if (!Data.saveFile.playedTutorial && R.gs.playTutorial && R.gs.gameMode != GameMode.video)
			{
				R.toLoad = "Main";
			}
			else if (Data.saveFile.currentGameSave != null && Data.saveFile.currentGameSave.currentCatacombsMenu >= 0)
			{
				R.toLoad = "Catacombs";
			}
			if (R.gs.gameMode == GameMode.beta || R.gs.gameMode == GameMode.video)
			{
				StartCoroutine(GoToSceneCoroutine(R.toLoad));
			}
			else
			{
				SceneManager.LoadScene(R.toLoad);
			}
		}
	}

	private IEnumerator GoToSceneCoroutine(string scene)
	{
		starting = true;
		ao = SceneManager.LoadSceneAsync(scene);
		ao.allowSceneActivation = false;
		BlackScreenUI.I.FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
		ao.allowSceneActivation = true;
	}

	public void Quit()
	{
		if (!starting)
		{
			Application.Quit();
		}
	}
}
