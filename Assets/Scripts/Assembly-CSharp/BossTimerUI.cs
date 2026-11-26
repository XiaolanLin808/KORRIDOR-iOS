using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossTimerUI : MonoBehaviour
{
	public static BossTimerUI I;

	private bool displayed;

	[SerializeField]
	private Image timerFill;

	[SerializeField]
	private RectTransform rt_bossName;

	[SerializeField]
	private TextMeshProUGUI tm_bossName;

	[SerializeField]
	private float bossNameHiddenHeight;

	[SerializeField]
	private float bossNameShownHeight;

	[SerializeField]
	private GameObject parent;

	public float bossNameShowSpeed;

	public float bossNameHideSpeed;

	[SerializeField]
	private PanelMovementUI panelMovement;

	[SerializeField]
	private TextMeshProUGUI tm_killCount;

	private void Awake()
	{
		I = this;
		panelMovement.Raise(sound: false);
		displayed = false;
	}

	public void Display(string bossName)
	{
		if (R.gs.enableUI)
		{
			tm_bossName.text = bossName;
			rt_bossName.DOAnchorPosY(bossNameShownHeight, bossNameShowSpeed);
			timerFill.gameObject.SetActive(value: true);
			parent.gameObject.SetActive(value: true);
			timerFill.color = R.CurrentLevelConfig().bossColor;
			tm_killCount.text = "";
			displayed = true;
			panelMovement.Lower(animate: true, sound: false);
		}
	}

	public void Hide(float speed)
	{
		displayed = false;
		panelMovement.RaiseInstantly();
		rt_bossName.DOAnchorPosY(bossNameHiddenHeight, speed);
		timerFill.gameObject.SetActive(value: false);
		parent.gameObject.SetActive(value: false);
	}

	public void TimerUpdate()
	{
		timerFill.fillAmount = MainManager.I.bossT / R.CurrentLevelConfig().bossFightDuration;
		if (MainManager.I.bossKillCount > 0)
		{
			tm_killCount.text = "x" + MainManager.I.bossKillCount;
		}
	}
}
