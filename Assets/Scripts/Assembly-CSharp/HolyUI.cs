using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HolyUI : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private Image clock;

	[SerializeField]
	private Image ready;

	[SerializeField]
	private Image highlight;

	[SerializeField]
	private GameObject auto;

	[SerializeField]
	private GameObject eTrigger;

	[SerializeField]
	private TextMeshProUGUI eTriggerTM;

	[SerializeField]
	private Image image_rightClick;

	[SerializeField]
	private Image image_triggers;

	[SerializeField]
	private GameObject autoHoly;

	private void Update()
	{
		if (!Player.HasHolyFervor() && !Player.HasHolyAttack())
		{
			parent.SetActive(value: false);
			return;
		}
		if (!R.gs.enableUI)
		{
			parent.SetActive(value: false);
			return;
		}
		if (MainManager.I.leavingScene)
		{
			parent.SetActive(value: false);
			return;
		}
		if (MainManager.I.gameState == GameState.cinematic || MainManager.I.gameState == GameState.win || MainManager.I.gameState == GameState.defeat || MainManager.I.gameState == GameState.pause || MainManager.I.gameState == GameState.forgive || MainManager.I.gameState == GameState.choosePermanentRune)
		{
			parent.SetActive(value: false);
			return;
		}
		eTriggerTM.color = ((Data.saveFile.controlMode == ControlMode.keyboard) ? Color.white : new Color(1f, 1f, 1f, 0f));
		image_rightClick.color = ((Data.saveFile.controlMode == ControlMode.mouse) ? Color.white : new Color(1f, 1f, 1f, 0f));
		image_triggers.color = ((Data.saveFile.controlMode == ControlMode.gamepad) ? Color.white : new Color(1f, 1f, 1f, 0f));
		autoHoly.gameObject.SetActive(Player.HolyCooldown() <= Player.HolyFervorDuration() + 1f && !Player.autoHoly);
		parent.SetActive(value: true);
		auto.SetActive(Player.autoHoly);
		eTrigger.SetActive(!Player.autoHoly && Player.holyCharges >= 1);
		highlight.gameObject.SetActive(Player.HolyEffectOn() || Player.HolyBulletOn());
		if (Player.holyCooldownT > 0f)
		{
			clock.fillAmount = 1f - Player.holyCooldownT / Player.HolyCooldown();
		}
		else
		{
			clock.fillAmount = 0f;
		}
		if (Player.HolyEffectOn() || Player.HolyBulletOn())
		{
			ready.gameObject.SetActive(value: true);
			highlight.gameObject.SetActive(value: true);
			if (Player.HolyBulletOn())
			{
				highlight.fillAmount = 1f;
			}
			else if (Player.HolyEffectOn())
			{
				if (Player.activeHolyFervors.Count > 1)
				{
					highlight.fillAmount = Player.activeHolyFervors[Player.activeHolyFervors.Count - 1] / Player.HolyFervorDuration();
				}
				else
				{
					highlight.fillAmount = Player.activeHolyFervors[0] / Player.HolyFervorDuration();
				}
			}
		}
		else
		{
			highlight.gameObject.SetActive(value: false);
			if (Player.holyCharges >= 1)
			{
				ready.gameObject.SetActive(value: true);
			}
			else
			{
				ready.gameObject.SetActive(value: false);
			}
		}
	}
}
