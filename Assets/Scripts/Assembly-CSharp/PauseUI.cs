using System.Collections;
using TMPro;
using UnityEngine;

public class PauseUI : MonoBehaviour
{
	public static PauseUI I;

	public GameObject parent;

	[SerializeField]
	private GameObject menuPrompt;

	[SerializeField]
	private GameObject restartPrompt;

	[SerializeField]
	private RectTransform rt;

	[SerializeField]
	private RectTransform rt_background;

	[SerializeField]
	private TextMeshProUGUI tm_title;

	[SerializeField]
	private TextMeshProUGUI tm_menu;

	[SerializeField]
	private TextMeshProUGUI tm_prompt;

	[SerializeField]
	private GameObject restartButton;

	private float pos_pause;

	private float size_pause;

	private float size_pause_y;

	[SerializeField]
	private float pos_inventory;

	[SerializeField]
	private float size_inventory;

	[SerializeField]
	private float size_inventory_y;

	[SerializeField]
	private float moveSpeed;

	[SerializeField]
	private PanelMovementUI panelMovement;

	public bool displayed;

	private void Awake()
	{
		I = this;
		pos_pause = rt.anchoredPosition.x;
		size_pause = rt_background.sizeDelta.x;
		size_pause_y = rt_background.sizeDelta.y;
		tm_title.text = "paused";
		tm_prompt.text = "are you sure?";
		tm_menu.text = "abandon";
		parent.SetActive(value: false);
		displayed = false;
	}

	public void Display()
	{
		StopAllCoroutines();
		panelMovement.Lower(animate: true);
		parent.SetActive(value: true);
		displayed = true;
		tm_title.text = R.TranslationFromKey("paused");
		tm_prompt.text = R.TranslationFromKey("are you sure?");
		tm_menu.text = R.TranslationFromKey("abandon");
		rt.anchoredPosition = new Vector2(pos_pause, rt.anchoredPosition.y);
		rt_background.sizeDelta = new Vector2(size_pause, size_pause_y);
		restartButton.SetActive((bool)MainManager.I && R.gs.gameMode != GameMode.video);
		HidePrompts();
	}

	public void Hide()
	{
		StopAllCoroutines();
		StartCoroutine(HideCoroutine());
		displayed = false;
		HidePrompts();
	}

	private IEnumerator HideCoroutine()
	{
		panelMovement.Raise();
		yield return new WaitForSeconds(0.2f);
		parent.SetActive(value: false);
	}

	public void DisplayMenuPrompt()
	{
		menuPrompt.SetActive(value: true);
	}

	public void DisplayRestartPrompt()
	{
		if (Data.saveFile.currentGameSave.currentStage <= 0 && (bool)MainManager.I)
		{
			MainManager.I.RestartFromPause();
		}
		else
		{
			restartPrompt.SetActive(value: true);
		}
	}

	public void HidePrompts()
	{
		menuPrompt.SetActive(value: false);
		restartPrompt.SetActive(value: false);
	}

	public void OpenSettings()
	{
		SettingsUI.I.Display(animate: false);
	}

	public void CloseSettings()
	{
		SettingsUI.I.Hide(animate: false);
	}
}
