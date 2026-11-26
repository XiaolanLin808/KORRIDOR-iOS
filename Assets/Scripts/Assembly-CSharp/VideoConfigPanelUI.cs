using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VideoConfigPanelUI : MonoBehaviour
{
	[SerializeField]
	private Image[] configButtons;

	[SerializeField]
	private TextMeshProUGUI[] configTexts;

	[SerializeField]
	public GameObject parent;

	private void Update()
	{
		parent.SetActive(R.gs.gameMode == GameMode.video);
		if (R.gs.gameMode == GameMode.video)
		{
			configButtons[0].color = (R.gs.enableUI ? Color.white : Color.black);
			configButtons[1].color = (R.gs.godMode ? Color.white : Color.black);
			configButtons[2].color = ((R.gs.currentCustomStartConfigID == 0) ? Color.white : Color.black);
			configButtons[3].color = ((R.gs.currentCustomStartConfigID == 1) ? Color.white : Color.black);
			configButtons[4].color = ((R.gs.currentCustomStartConfigID == 2) ? Color.white : Color.black);
			configButtons[5].color = ((R.gs.currentCustomStartConfigID == 3) ? Color.white : Color.black);
			configButtons[6].color = ((R.gs.currentCustomStartConfigID == 4) ? Color.white : Color.black);
			configButtons[7].color = ((R.gs.currentCustomStartConfigID == 5) ? Color.white : Color.black);
			configTexts[0].text = "Main UI - " + (R.gs.enableUI ? "enabled" : "disabled");
			configTexts[1].text = "God Mode - " + (R.gs.godMode ? "enabled" : "disabled");
			configTexts[2].text = R.gs.CurrentCustomStartConfig().nickName;
		}
	}

	public void ClickCustomStartConfigIDButton(int id)
	{
		R.gs.currentCustomStartConfigID = id;
	}

	public void ClickMainUIButton()
	{
		SoundManager.PlaySound("Click2");
		R.gs.enableUI = !R.gs.enableUI;
	}

	public void ClickOtherUIButton()
	{
		SoundManager.PlaySound("Click2");
		R.gs.enableUI = !R.gs.enableUI;
	}

	public void ClickGodModeButton()
	{
		SoundManager.PlaySound("Click2");
		R.gs.godMode = !R.gs.godMode;
	}
}
