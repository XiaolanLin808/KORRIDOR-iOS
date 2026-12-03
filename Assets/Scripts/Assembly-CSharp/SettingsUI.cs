using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
	public static SettingsUI I;

	public GameObject parent;

	public QualitySettingsManager qualitySettingsManager;

	[SerializeField]
	private Image image_button_quality_performance;

	[SerializeField]
	private Image image_button_quality_balanced;

	[SerializeField]
	private Image image_button_quality_quality;

	[SerializeField]
	private TextMeshProUGUI tm_button_quality_performance;

	[SerializeField]
	private TextMeshProUGUI tm_button_quality_balanced;

	[SerializeField]
	private TextMeshProUGUI tm_button_quality_quality;

	[SerializeField]
	private Image image_button_controls_keyboard;

	[SerializeField]
	private Image image_button_controls_mouse;

	[SerializeField]
	private Image image_button_controls_gamepad;

	[SerializeField]
	private TextMeshProUGUI tm_button_controls_keyboard;

	[SerializeField]
	private TextMeshProUGUI tm_button_controls_mouse;

	[SerializeField]
	private TextMeshProUGUI tm_button_controls_gamepad;

	[SerializeField]
	private TextMeshProUGUI tm_gamepadStatus;

	[SerializeField]
	private Image image_gamepadStatus;

	[SerializeField]
	private Sprite image_noPad;

	[SerializeField]
	private Sprite image_pad;

	[SerializeField]
	private Color color_button_selected;

	[SerializeField]
	private Color color_button_unselected;

	[SerializeField]
	private Color color_buttonText_selected;

	[SerializeField]
	private Color color_buttonText_unselected;

	[SerializeField]
	private UIE_SpinBox fpsSpinBox;

	[SerializeField]
	private UIE_SpinBox displaySpinBox;

	[SerializeField]
	private UIE_SpinBox colorblindnessSpinBox;

	[SerializeField]
	private Toggle toggle_vSync;

	[SerializeField]
	private Toggle toggle_blood;

	[SerializeField]
	private Toggle toggle_postprocessing;

	[SerializeField]
	private Toggle toggle_hdr;

	[SerializeField]
	private Toggle toggle_inventory;

	[SerializeField]
	private Toggle toggle_readablefont;

	[SerializeField]
	private Toggle toggle_screenshakes;

	[SerializeField]
	private Slider brightnessSlider;

	[SerializeField]
	private Slider masterSlider;

	[SerializeField]
	private Slider musicSlider;

	[SerializeField]
	private Slider sfxSlider;

	[SerializeField]
	private GameObject readableFontParent;

	[SerializeField]
	private PanelMovementUI panelMovement;

	public UnityEvent OnLanguageChanged;

	public UnityEvent OnReadableChanged;

	private bool bHasOpenedSettings;

	private int vSyncCount;

	public bool displayed;

	[SerializeField]
	private GameObject languagesParent;

	[SerializeField]
	private TextMeshProUGUI tm_languageButton;

	[SerializeField]
	private string[] languageNames;

	[SerializeField]
	private GameObject selectorTemplate;

	[SerializeField]
	private GameObject selectorParent;

	private void Awake()
	{
		I = this;
		Hide(animate: false);
	}

	private Toggle toggle_runeDescriptions;

	// Port addition: a copy of the "always display inventory" row, placed below "screenshakes".
	private void AddRuneDescriptionsToggle()
	{
		Transform inventoryRow = toggle_inventory.transform.parent;
		GameObject row = UnityEngine.Object.Instantiate(inventoryRow.gameObject, inventoryRow.parent);
		row.name = "RuneDescriptions";
		RectTransform rt = (RectTransform)row.transform;
		// Four rows instead of three in that column: 52 apart instead of ~62, starting a little higher,
		// so the new row clears the quality buttons below.
		Vector2 top = ((RectTransform)inventoryRow).anchoredPosition + new Vector2(0f, 11.5f);
		string[] rows = { inventoryRow.name, "ReadableFont", "Screenshakes" };
		for (int r = 0; r < rows.Length; r++)
		{
			Transform t = inventoryRow.parent.Find(rows[r]);
			if (t != null) ((RectTransform)t).anchoredPosition = top + new Vector2(0f, -52f * r);
		}
		rt.anchoredPosition = top + new Vector2(0f, -52f * rows.Length);
		const string key = "rune descriptions";
		TextMeshProUGUI label = row.GetComponentInChildren<TextMeshProUGUI>(true);
		label.text = key;
		FixedTextTranslator_UI translator = label.GetComponent<FixedTextTranslator_UI>();
		if (translator != null && translator.tm != null)
		{
			translator.key = key;   // already initialised from the copied text
			translator.Refresh();
		}
		toggle_runeDescriptions = row.GetComponentInChildren<Toggle>(true);
		toggle_runeDescriptions.onValueChanged = new Toggle.ToggleEvent();   // drop the copied inventory handler
		toggle_runeDescriptions.SetIsOnWithoutNotify(Data.saveFile.alwaysShowRuneDescriptions);
		toggle_runeDescriptions.onValueChanged.AddListener(delegate(bool isOn)
		{
			Data.saveFile.alwaysShowRuneDescriptions = isOn;
			Data.Save();
		});
	}

	private void Start()
	{
		AddRuneDescriptionsToggle();
		int i;
		UnityAction unityAction = default;
		for (i = 0; i < Enum.GetNames(typeof(Language)).Length; i++)
		{
			GameObject obj = UnityEngine.Object.Instantiate(selectorTemplate, selectorParent.transform);
			obj.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -30f * (float)i);
			obj.GetComponentInChildren<TextMeshProUGUI>().text = languageNames[i];
			if (unityAction == null)
			{
				unityAction = () =>
				{
					OnLanguageSelected(i);
				};
			}
			obj.GetComponentInChildren<LanguageButton>().id = i;
		}
		selectorTemplate.gameObject.SetActive(value: false);
		languagesParent.SetActive(value: false);
		InitializeSavedSettings();
		fpsSpinBox.OnValueChanged.AddListener(SetFPS);
		displaySpinBox.OnValueChanged.AddListener(SetDisplayMode);
		colorblindnessSpinBox.OnValueChanged.AddListener(SetColorblindness);
		toggle_hdr.gameObject.SetActive(HDROutputSettings.main.available);
	}

	private void Update()
	{
		if (displayed)
		{
			readableFontParent.SetActive(Data.saveFile.language == Language.english || Data.saveFile.language == Language.french || Data.saveFile.language == Language.portuguese);
			if (In.DetectingGamePad())
			{
				tm_gamepadStatus.text = R.TranslationFromKey("connected");
				image_gamepadStatus.sprite = image_pad;
			}
			else
			{
				tm_gamepadStatus.text = R.TranslationFromKey("no gamepad");
				image_gamepadStatus.sprite = image_noPad;
			}
		}
	}

	public void Display(bool animate = true)
	{
		parent.SetActive(value: true);
		bHasOpenedSettings = true;
		displayed = true;
		if (animate)
		{
			panelMovement.Lower(animate: true);
		}
		SetUIToSavedValues();
	}

	public void InitializeSavedSettings()
	{
		LoadSavedSettings();
		CheckGlobalSettings();
		SetUIToSavedValues();
		OnLanguageSelected((int)Data.saveFile.language);
	}

	public void Hide(bool animate)
	{
		if (bHasOpenedSettings)
		{
			SaveSettings();
		}
		displayed = false;
		languagesParent.SetActive(value: false);
		if (animate)
		{
			StartCoroutine(HideCoroutine());
		}
		else
		{
			parent.SetActive(value: false);
		}
	}

	private IEnumerator HideCoroutine()
	{
		panelMovement.Raise();
		yield return new WaitForSeconds(panelMovement.panelRaisingSpeed);
		parent.SetActive(value: false);
	}

	private void UnselectQualityButtons()
	{
		image_button_quality_performance.color = color_button_unselected;
		tm_button_quality_performance.color = color_buttonText_unselected;
		image_button_quality_balanced.color = color_button_unselected;
		tm_button_quality_balanced.color = color_buttonText_unselected;
		image_button_quality_quality.color = color_button_unselected;
		tm_button_quality_quality.color = color_buttonText_unselected;
	}

	public void ClickQualityPerformance()
	{
		UnselectQualityButtons();
		image_button_quality_performance.color = color_button_selected;
		tm_button_quality_performance.color = color_buttonText_selected;
		QualitySettings.SetQualityLevel(0);
		qualitySettingsManager.SetGlobalSettings(0);
	}

	public void ClickQualityBalanced()
	{
		UnselectQualityButtons();
		image_button_quality_balanced.color = color_button_selected;
		tm_button_quality_balanced.color = color_buttonText_selected;
		QualitySettings.SetQualityLevel(1);
		qualitySettingsManager.SetGlobalSettings(1);
	}

	public void ClickQualityQuality()
	{
		UnselectQualityButtons();
		image_button_quality_quality.color = color_button_selected;
		tm_button_quality_quality.color = color_buttonText_selected;
		QualitySettings.SetQualityLevel(2);
		qualitySettingsManager.SetGlobalSettings(2);
	}

	private void SetQualityButtons()
	{
		UnselectQualityButtons();
		switch (QualitySettings.GetQualityLevel())
		{
		case 0:
			image_button_quality_performance.color = color_button_selected;
			tm_button_quality_performance.color = color_buttonText_selected;
			break;
		case 1:
			image_button_quality_balanced.color = color_button_selected;
			tm_button_quality_balanced.color = color_buttonText_selected;
			break;
		case 2:
			image_button_quality_quality.color = color_button_selected;
			tm_button_quality_quality.color = color_buttonText_selected;
			break;
		}
	}

	private void UnselectControlButtons()
	{
		image_button_controls_keyboard.color = color_button_unselected;
		tm_button_controls_keyboard.color = color_buttonText_unselected;
		image_button_controls_mouse.color = color_button_unselected;
		tm_button_controls_mouse.color = color_buttonText_unselected;
		image_button_controls_gamepad.color = color_button_unselected;
		tm_button_controls_gamepad.color = color_buttonText_unselected;
	}

	public void ClickControlsKeyboard()
	{
		UnselectControlButtons();
		image_button_controls_keyboard.color = color_button_selected;
		tm_button_controls_keyboard.color = color_buttonText_selected;
		Data.saveFile.controlMode = ControlMode.keyboard;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void ClickControlsMouse()
	{
		UnselectControlButtons();
		image_button_controls_mouse.color = color_button_selected;
		tm_button_controls_mouse.color = color_buttonText_selected;
		Data.saveFile.controlMode = ControlMode.mouse;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void ClickControlsGamepad()
	{
		UnselectControlButtons();
		image_button_controls_gamepad.color = color_button_selected;
		tm_button_controls_gamepad.color = color_buttonText_selected;
		Data.saveFile.controlMode = ControlMode.gamepad;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	private void SetControlButtonsToSavedValues()
	{
		UnselectControlButtons();
		if (Data.saveFile.controlMode == ControlMode.mouse)
		{
			image_button_controls_mouse.color = color_button_selected;
			tm_button_controls_mouse.color = color_buttonText_selected;
		}
		else if (Data.saveFile.controlMode == ControlMode.gamepad)
		{
			image_button_controls_gamepad.color = color_button_selected;
			tm_button_controls_gamepad.color = color_buttonText_selected;
		}
		else
		{
			image_button_controls_keyboard.color = color_button_selected;
			tm_button_controls_keyboard.color = color_buttonText_selected;
		}
	}

	public void OnBrightnessChanged()
	{
		Data.saveFile.brightness = brightnessSlider.value;
		Screen.brightness = Data.saveFile.brightness;
	}

	private void SetColorblindness(int id)
	{
		Data.saveFile.colorblindness = colorblindnessSpinBox.GetValueByOptionIndex(id);
	}

	public void CheckCurrentColorBlindness()
	{
		colorblindnessSpinBox.SetOptionByOptionIndex(Data.saveFile.colorblindness);
	}

	private void SetFPS(int fpsIndex)
	{
		Application.targetFrameRate = fpsSpinBox.GetValueByOptionIndex(fpsIndex);
	}

	public void CheckCurrentFrameRate()
	{
		int targetFrameRate = Data.saveFile.targetFrameRate;
		int optionByOptionIndex = 0;
		switch (targetFrameRate)
		{
		case 30:
			optionByOptionIndex = 0;
			break;
		case 60:
			optionByOptionIndex = 1;
			break;
		case 72:
			optionByOptionIndex = 2;
			break;
		case 90:
			optionByOptionIndex = 3;
			break;
		case 120:
			optionByOptionIndex = 4;
			break;
		case 144:
			optionByOptionIndex = 5;
			break;
		}
		fpsSpinBox.SetOptionByOptionIndex(optionByOptionIndex);
	}

	private void SetDisplayMode(int displayMode)
	{
		Resolution currentResolution = Screen.currentResolution;
		switch (displayMode)
		{
		case 0:
			if (Screen.fullScreenMode != FullScreenMode.ExclusiveFullScreen)
			{
				Screen.fullScreen = true;
				Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
				Data.saveFile.displayMode = FullScreenMode.ExclusiveFullScreen;
				Screen.SetResolution(currentResolution.width, currentResolution.height, FullScreenMode.ExclusiveFullScreen, currentResolution.refreshRateRatio);
				Data.Save();
			}
			break;
		case 1:
			if (Screen.fullScreenMode != FullScreenMode.FullScreenWindow)
			{
				Screen.fullScreen = true;
				Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
				Data.saveFile.displayMode = FullScreenMode.FullScreenWindow;
				Screen.SetResolution(currentResolution.width, currentResolution.height, FullScreenMode.FullScreenWindow, currentResolution.refreshRateRatio);
				Data.Save();
			}
			break;
		case 2:
			if (Screen.fullScreenMode != FullScreenMode.Windowed)
			{
				Screen.fullScreen = false;
				Screen.fullScreenMode = FullScreenMode.Windowed;
				Data.saveFile.displayMode = FullScreenMode.Windowed;
				Screen.SetResolution(1280, 720, FullScreenMode.Windowed, currentResolution.refreshRateRatio);
				Data.Save();
			}
			break;
		}
	}

	public void CheckCurrentDisplayMode()
	{
		FullScreenMode displayMode = Data.saveFile.displayMode;
		int optionByOptionIndex = 0;
		switch (displayMode)
		{
		case FullScreenMode.ExclusiveFullScreen:
			optionByOptionIndex = 0;
			break;
		case FullScreenMode.FullScreenWindow:
			optionByOptionIndex = 1;
			break;
		case FullScreenMode.Windowed:
			optionByOptionIndex = 2;
			break;
		}
		displaySpinBox.SetOptionByOptionIndex(optionByOptionIndex);
	}

	public void OnVsyncToogleChanged()
	{
		QualitySettings.vSyncCount = (toggle_vSync.isOn ? 1 : 0);
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void CheckVsync()
	{
		int num = vSyncCount;
		toggle_vSync.isOn = num == 1;
	}

	public void OnBloodToggleChanged()
	{
		Data.saveFile.blood = toggle_blood.isOn;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnInventoryToggleChanged()
	{
		bool isOn = toggle_inventory.isOn;
		Data.saveFile.alwaysDisplayInventory = isOn;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnScreenshakeToggleChanged()
	{
		bool isOn = toggle_screenshakes.isOn;
		Data.saveFile.screenshakes = isOn;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnReadableFontChanged()
	{
		bool isOn = toggle_readablefont.isOn;
		Data.saveFile.readableFont = isOn;
		OnReadableChanged.Invoke();
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnPPToggleChanged()
	{
		Data.saveFile.postProcessing = toggle_postprocessing.isOn;
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnHDRToggleChanged()
	{
		Data.saveFile.hdr = toggle_hdr.isOn;
		HDROutputSettings.main.RequestHDRModeChange(Data.saveFile.hdr);
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void OnMasterVolumeChanged()
	{
		Data.saveFile.masterVolume = masterSlider.value;
	}

	public void OnMusicVolumeChanged()
	{
		Data.saveFile.musicVolume = musicSlider.value;
	}

	public void OnSfxVolumeChanged()
	{
		Data.saveFile.sfxVolume = sfxSlider.value;
	}

	public void SetUIToSavedValues()
	{
		CheckCurrentColorBlindness();
		CheckCurrentDisplayMode();
		CheckCurrentFrameRate();
		CheckVsync();
		SetControlButtonsToSavedValues();
		SetQualityButtons();
	}

	public void CheckGlobalSettings()
	{
		switch (qualitySettingsManager.pickedQualityLevel)
		{
		case 0:
			ClickQualityPerformance();
			break;
		case 1:
			ClickQualityBalanced();
			break;
		case 2:
			ClickQualityQuality();
			break;
		}
	}

	public void SaveSettings()
	{
		Data.saveFile.targetFrameRate = Application.targetFrameRate;
		Data.saveFile.vSyncCount = QualitySettings.vSyncCount;
		qualitySettingsManager.SaveGlobalSettings();
		if ((bool)MenuManager.I)
		{
			Data.Save();
		}
	}

	public void LoadSavedSettings()
	{
		masterSlider.value = Data.saveFile.masterVolume;
		musicSlider.value = Data.saveFile.musicVolume;
		sfxSlider.value = Data.saveFile.sfxVolume;
		toggle_blood.isOn = Data.saveFile.blood;
		qualitySettingsManager.LoadGlobalSettings();
		Application.targetFrameRate = Data.saveFile.targetFrameRate;
		vSyncCount = Data.saveFile.vSyncCount;
		toggle_vSync.isOn = Data.saveFile.vSyncCount == 1;
		toggle_postprocessing.isOn = Data.saveFile.postProcessing;
		toggle_hdr.isOn = Data.saveFile.hdr;
		toggle_inventory.isOn = Data.saveFile.alwaysDisplayInventory;
		if (toggle_runeDescriptions != null)
		{
			toggle_runeDescriptions.SetIsOnWithoutNotify(Data.saveFile.alwaysShowRuneDescriptions);
		}
		toggle_readablefont.isOn = Data.saveFile.readableFont;
		toggle_screenshakes.isOn = Data.saveFile.screenshakes;
		brightnessSlider.value = Data.saveFile.brightness;
	}

	public void ToggleLanguageOptions()
	{
		languagesParent.SetActive(!languagesParent.activeInHierarchy);
	}

	public void OnLanguageSelected(int id)
	{
		Data.saveFile.language = (Language)id;
		tm_languageButton.text = languageNames[id];
		OnLanguageChanged.Invoke();
		Data.Save();
	}

	public void ClickSound()
	{
		if (Time.timeSinceLevelLoad > 2f)
		{
			SoundManager.PlaySound("Click");
		}
	}

	public void ClickSound2()
	{
		if (Time.timeSinceLevelLoad > 2f)
		{
			SoundManager.PlaySound("Click2");
		}
	}
}
