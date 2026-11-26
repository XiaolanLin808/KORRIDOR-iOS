using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
	public static HealthUI I;

	[SerializeField]
	private RectTransform panelParent;

	[SerializeField]
	private float hiddenX;

	[SerializeField]
	private float noProgressionX;

	[SerializeField]
	private float mainX;

	[SerializeField]
	private TextMeshProUGUI tm_hp;

	[SerializeField]
	private TextMeshProUGUI tm_armor;

	[SerializeField]
	private Image image_fill;

	[SerializeField]
	private Image image_damage;

	[SerializeField]
	private Image image_regen;

	[SerializeField]
	private Image image_condemn;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private GameObject armorParent;

	[SerializeField]
	private TextMeshProUGUI tm_rerolls;

	[SerializeField]
	private GameObject rerollsParent;

	[SerializeField]
	private RectTransform fxParent;

	[SerializeField]
	private TextMeshProUGUI tm_maxHP;

	private Color color_maxHP;

	[SerializeField]
	private GameObject arrow;

	private float previousHP;

	private List<Vector2> damageFeedbackIncrements = new List<Vector2>();

	[SerializeField]
	private Animator animator_blink;

	[SerializeField]
	private AnimationCurve blinkSpeedCurve;

	[SerializeField]
	private GameObject markParent;

	[SerializeField]
	private TextMeshProUGUI tm_markAmount;

	[SerializeField]
	private Image image_damageFeedback;

	[SerializeField]
	private Image image_divineShield;

	public TextMeshProUGUI tm_hpTutorial;

	[SerializeField]
	private Animator animator_markBlink;

	private float damageFeedbackA;

	public bool hidden;

	private Tween armorTween;

	private Tween markTween;

	private bool armorBlinking;

	private void Awake()
	{
		I = this;
		color_maxHP = tm_maxHP.color;
		arrow.SetActive(value: false);
		damageFeedbackA = image_damageFeedback.color.a;
		image_damageFeedback.DOFade(0f, 0f);
	}

	private void Update()
	{
		if (hidden || !R.gs.enableUI)
		{
			parent.gameObject.SetActive(value: false);
			return;
		}
		if ((bool)MainManager.I)
		{
			if (MainManager.I.leavingScene)
			{
				parent.gameObject.SetActive(value: false);
				return;
			}
			GameState gameState = MainManager.I.gameState;
			if (gameState == GameState.cinematic || gameState == GameState.win)
			{
				parent.gameObject.SetActive(value: false);
				return;
			}
		}
		else if ((bool)CatacombsManager.I && CatacombsManager.I.menuMode)
		{
			SetHidden();
			return;
		}
		parent.gameObject.SetActive(value: true);
		rerollsParent.SetActive(Data.saveFile.currentGameSave.rerolls > 0 && R.gs.gameMode != GameMode.demo && R.gs.gameMode != GameMode.video && !R.InTutorial());
		tm_hpTutorial.gameObject.SetActive(value: false);
		if (R.InTutorial())
		{
			if (tm_hpTutorial.text == R.TranslationFromKey("health"))
			{
				tm_hpTutorial.gameObject.SetActive(value: true);
			}
			if (tm_hpTutorial.text == R.TranslationFromKey("regenerating"))
			{
				tm_hpTutorial.gameObject.SetActive(value: true);
				if (Data.saveFile.currentGameSave.hp >= Player.MaxHP())
				{
					tm_hpTutorial.text = "";
					tm_hpTutorial.gameObject.SetActive(value: false);
				}
			}
		}
		tm_hp.text = Mathf.RoundToInt(Data.saveFile.currentGameSave.hp).ToString();
		tm_maxHP.text = "/" + Player.MaxHP();
		tm_armor.text = Mathf.RoundToInt(Player.Armor()).ToString();
		float num = Data.saveFile.currentGameSave.hp / Player.MaxHP();
		image_condemn.fillAmount = 1f - Player.HPMultiplier();
		image_fill.fillAmount = num * Player.HPMultiplier();
		if (!armorBlinking)
		{
			armorParent.SetActive(Player.Armor() > 0f);
		}
		markParent.SetActive(Data.saveFile.currentGameSave.marks > 0);
		tm_markAmount.text = Data.saveFile.currentGameSave.marks.ToString();
		float num2 = blinkSpeedCurve.Evaluate(1f - num);
		if (num2 > 0f)
		{
			animator_blink.gameObject.SetActive(value: true);
			animator_blink.speed = num2;
		}
		else
		{
			animator_blink.gameObject.SetActive(value: false);
		}
		float num3 = (Data.saveFile.currentGameSave.hp + Player.Regen() * 3f) / Player.MaxHP();
		if (Data.saveFile.currentGameSave.hp <= 0f)
		{
			num3 = 0f;
		}
		num3 *= Player.HPMultiplier();
		if (num3 > Player.HPMultiplier())
		{
			num3 = Player.HPMultiplier();
		}
		image_regen.fillAmount = num3;
		if (Data.saveFile.currentGameSave.hp < previousHP)
		{
			damageFeedbackIncrements.Add(new Vector2(previousHP - Data.saveFile.currentGameSave.hp, 0.5f));
		}
		previousHP = Data.saveFile.currentGameSave.hp;
		float num4 = Data.saveFile.currentGameSave.hp;
		int num5 = damageFeedbackIncrements.Count - 1;
		while ((float)num5 >= 0f)
		{
			num4 += damageFeedbackIncrements[num5].x;
			Vector2 value = new Vector2(damageFeedbackIncrements[num5].x, damageFeedbackIncrements[num5].y - Time.deltaTime);
			if (value.y <= 0f)
			{
				damageFeedbackIncrements.RemoveAt(num5);
				break;
			}
			damageFeedbackIncrements[num5] = value;
			num5--;
		}
		float num6 = num4 / Player.MaxHP();
		num6 *= Player.HPMultiplier();
		image_damage.fillAmount = num6;
		tm_rerolls.text = Data.saveFile.currentGameSave.rerolls.ToString();
		image_divineShield.gameObject.SetActive(Player.invincible);
	}

	public void BlinkArmor()
	{
		StartCoroutine(BlinkArmorCoroutine());
	}

	private IEnumerator BlinkArmorCoroutine()
	{
		armorBlinking = true;
		armorParent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		armorParent.SetActive(value: true);
		armorBlinking = false;
	}

	public void HPFeedback(float amount, Color color, bool positive)
	{
		if (amount != 0f)
		{
			if (!positive)
			{
				image_damageFeedback.DOFade(damageFeedbackA, 0f);
				image_damageFeedback.DOFade(0f, 0.25f);
			}
			amount = Mathf.RoundToInt(amount);
			float num = 40f;
			if (amount >= 10f)
			{
				num = 60f;
			}
			if (amount >= 30f)
			{
				num = 70f;
			}
			if (amount >= 60f)
			{
				num = 75f;
			}
			if (amount >= 100f)
			{
				num = 82f;
			}
			if (amount >= 300f)
			{
				num = 88f;
			}
			if (amount >= 500f)
			{
				num = 92f;
			}
			if (amount >= 1000f)
			{
				num = 98f;
			}
			if (amount >= 5000f)
			{
				num = 102f;
			}
			if (amount >= 10000f)
			{
				num = 110f;
			}
			string text = (positive ? "+" : "-");
			FXManager.PlayUITextMessage("UI_TextMessage", Vector2.zero, fxParent, text + amount, color, num).GetComponent<RectTransform>().anchoredPosition = Vector2.zero + Random.insideUnitCircle * 20f + new Vector2(0f, num / 90f * R.player.maxDamageFeedbackOffset);
		}
	}

	public void ArmorFeedback()
	{
		armorTween.Kill();
		armorParent.transform.localScale = Vector3.one * 1.8f;
		armorTween = armorParent.transform.DOScale(Vector3.one, 0.45f).SetEase(Ease.OutBack);
	}

	public void MarkFeedback()
	{
		markTween.Kill();
		markParent.transform.localScale = Vector3.one * 1.8f;
		markTween = markParent.transform.DOScale(Vector3.one, 0.45f).SetEase(Ease.OutBack);
	}

	public void GiveMarkFeeback()
	{
		markTween.Kill();
		markParent.transform.localScale = Vector3.one * 0.7f;
		markTween = markParent.transform.DOScale(Vector3.one, 0.15f);
	}

	public void MaxHPMarkFeedback()
	{
		tm_maxHP.color = R.graphic.markColor;
		tm_maxHP.DOColor(color_maxHP, 0.5f);
		tm_maxHP.transform.localScale = Vector3.one * 1.8f;
		tm_maxHP.transform.DOScale(Vector3.one, 0.5f);
	}

	public void DisplayArrow()
	{
		StartCoroutine(ArrowCoroutine());
	}

	private IEnumerator ArrowCoroutine()
	{
		arrow.SetActive(value: true);
		yield return new WaitForSeconds(3f);
		arrow.SetActive(value: false);
	}

	public void ClickMark()
	{
		if ((bool)CatacombsManager.I && CatacombsManager.I.currentInteractionManager is CatacombsInteractionManager_Shop)
		{
			CatacombsInteractionManager_Shop catacombsInteractionManager_Shop = CatacombsManager.I.currentInteractionManager as CatacombsInteractionManager_Shop;
			if (catacombsInteractionManager_Shop.shopConfig.requireMarksToMakeOffers && !catacombsInteractionManager_Shop.deployed)
			{
				catacombsInteractionManager_Shop.TryOfferMark();
			}
		}
	}

	public void ClickReroll()
	{
		if ((bool)MainManager.I)
		{
			LevelManager.I.TryRerollGate();
		}
		else if ((bool)CatacombsManager.I)
		{
			CatacombsManager.I.ClickReroll();
		}
	}

	public void SetMain()
	{
		if (R.InTutorial())
		{
			SetNoProgression();
			return;
		}
		panelParent.DOAnchorPosX(mainX, MainManager.I ? 0.5f : 0f);
		ProgressionUI.I.parent.SetActive(value: true);
	}

	public void SetNoProgression()
	{
		panelParent.DOAnchorPosX(hiddenX, 0f);
		panelParent.DOAnchorPosX(noProgressionX, MainManager.I ? 0.5f : 0f);
		ProgressionUI.I.parent.SetActive(value: false);
	}

	public void SetHidden()
	{
		panelParent.DOAnchorPosX(hiddenX, MainManager.I ? 0.5f : 0f);
	}

	public void BlinkMark()
	{
		animator_markBlink.SetTrigger("blink");
	}
}
