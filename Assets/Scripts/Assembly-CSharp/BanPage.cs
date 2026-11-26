using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BanPage : MonoBehaviour
{
	private ItemConfig currentConfig;

	public CatacombsInteractionManager_BanWall manager;

	[SerializeField]
	private TextMeshPro tm_name;

	[SerializeField]
	private GameObject descriptionParent;

	[SerializeField]
	private TextMeshPro tm_description;

	[SerializeField]
	private TextMeshPro tm_uncover;

	[SerializeField]
	private Image background_covered;

	[SerializeField]
	private SpriteRenderer sr_icon;

	[SerializeField]
	private SpriteRenderer sr_icon_colored;

	[SerializeField]
	private SpriteRenderer sr_icon_banned;

	[SerializeField]
	private GameObject actionsParent;

	[SerializeField]
	private TextMeshPro tm_action;

	[SerializeField]
	private GameObject instructions_ban;

	[SerializeField]
	private GameObject instructions_favor;

	[SerializeField]
	private GameObject object_ban;

	[SerializeField]
	private GameObject object_favor;

	[SerializeField]
	private TextMeshPro tm_favor;

	[SerializeField]
	private TextMeshPro tm_ban;

	[SerializeField]
	private TextMeshPro tm_result;

	[SerializeField]
	private Transform mask;

	[SerializeField]
	private Animator anim;

	private float favorT;

	private float banT;

	public int stage;

	private bool sequencePlaying;

	public void SetConfig(ItemConfig config)
	{
		currentConfig = config;
		sr_icon.sprite = currentConfig.sprite;
		sr_icon.color = new Color(0f, 0f, 0f, 0.05f);
		sr_icon_colored.gameObject.SetActive(value: false);
		sr_icon_banned.sprite = currentConfig.sprite;
		sr_icon_banned.gameObject.SetActive(value: false);
		tm_description.text = R.ItemDescription(config.ItemId);
		tm_favor.text = R.TranslationFromKey("hold right to favor");
		tm_ban.text = R.TranslationFromKey("hold left to ban");
		tm_name.text = "";
		tm_result.gameObject.SetActive(value: false);
		stage = 0;
		tm_uncover.text = "";
		tm_action.text = "";
		StopHover();
	}

	public void Click()
	{
		switch (stage)
		{
		case 0:
			SoundManager.PlaySound("UncoverBanPage");
			Uncover();
			break;
		}
		StartHover();
	}

	private void Update()
	{
		if (stage == 1)
		{
			tm_uncover.text = "";
		}
		if (stage == 1 && favorT > 0f)
		{
			mask.transform.localPosition = new Vector3(0f, 4f * favorT, -1.6f);
		}
		else if (stage == 1 && banT > 0f)
		{
			mask.transform.localPosition = new Vector3(0f, 6f - 4f * banT, -1.6f);
		}
		else
		{
			mask.transform.localPosition = new Vector3(0f, -6f, -1.6f);
		}
		if (In.DetectingGamePad() && Data.saveFile.controlMode == ControlMode.gamepad)
		{
			if (In.LeftHeld())
			{
				Drag();
			}
			else if (In.RightHeld())
			{
				RightDrag();
			}
		}
	}

	public void Uncover()
	{
		stage = 1;
		sr_icon.DOColor(new Color(1f, 1f, 1f, 0.4f), 0.15f);
		tm_name.text = currentConfig.ItemNameTranslated();
		((Graphic)tm_name).DOFade(0f, 0f);
		instructions_ban.SetActive(value: false);
		instructions_favor.SetActive(value: false);
		tm_uncover.text = "";
		tm_action.text = "";
		mask.transform.localPosition = new Vector3(0f, -6f, 0f);
		((Graphic)tm_name).DOFade(1f, 0.15f);
		StartCoroutine(WaitThenEnableChoice());
	}

	private IEnumerator WaitThenEnableChoice()
	{
		sequencePlaying = true;
		yield return new WaitForSeconds(0.3f);
		sequencePlaying = false;
	}

	public void StartHover()
	{
		if (!sequencePlaying)
		{
			if (stage == 0)
			{
				tm_uncover.text = R.TranslationFromKey("click to uncover");
			}
			else if (stage == 1)
			{
				tm_uncover.text = "";
				descriptionParent.SetActive(value: true);
				actionsParent.SetActive(value: true);
				anim.SetBool("choosing", value: true);
			}
			else
			{
				descriptionParent.SetActive(value: true);
				actionsParent.SetActive(value: false);
				tm_action.text = "";
			}
		}
	}

	public void StopHover()
	{
		descriptionParent.SetActive(value: false);
		actionsParent.SetActive(value: false);
		tm_uncover.text = "";
		tm_action.text = "";
		anim.SetBool("choosing", value: false);
		anim.SetBool("erasing", value: false);
		anim.SetBool("drawing", value: false);
		favorT = 0f;
		banT = 0f;
	}

	public void EndDrag()
	{
		tm_action.text = "";
		if (stage == 1)
		{
			instructions_favor.SetActive(value: true);
			instructions_ban.SetActive(value: true);
			object_ban.SetActive(value: true);
			object_favor.SetActive(value: true);
			anim.SetBool("erasing", value: false);
			anim.SetBool("drawing", value: false);
			sr_icon.color = new Color(1f, 1f, 1f, 0.4f);
			sr_icon_banned.gameObject.SetActive(value: false);
		}
		favorT = 0f;
		banT = 0f;
	}

	public void Drag()
	{
		if (stage == 1 && !sequencePlaying)
		{
			favorT = 0f;
			banT += Time.deltaTime;
			tm_action.text = R.TranslationFromKey("banning...");
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: true);
			object_favor.SetActive(value: false);
			anim.SetBool("erasing", value: true);
			sr_icon_banned.gameObject.SetActive(value: true);
			if (banT >= 1.6f)
			{
				banT = 0f;
				Ban();
			}
		}
	}

	public void RightDrag()
	{
		if (stage == 1 && !sequencePlaying)
		{
			banT = 0f;
			favorT += Time.deltaTime;
			tm_action.text = R.TranslationFromKey("favoring...");
			sr_icon.color = Color.white;
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: false);
			object_favor.SetActive(value: true);
			anim.SetBool("drawing", value: true);
			if (favorT >= 1.6f)
			{
				favorT = 0f;
				Favor();
			}
		}
	}

	private void Favor()
	{
		sr_icon.color = Color.white;
		sr_icon_colored.color = currentConfig.color;
		sr_icon_colored.gameObject.SetActive(value: true);
		CatacombsManager.I.FavorRune(currentConfig);
		tm_action.text = "";
		stage = 2;
		actionsParent.SetActive(value: false);
		tm_result.gameObject.SetActive(value: true);
		tm_result.text = R.TranslationFromKey("FAVORED");
		SoundManager.PlaySound("Favor");
	}

	private void Ban()
	{
		sr_icon_banned.gameObject.SetActive(value: true);
		CatacombsManager.I.TryBanRune(currentConfig);
		tm_action.text = "";
		stage = 2;
		actionsParent.SetActive(value: false);
		tm_result.gameObject.SetActive(value: true);
		tm_result.text = R.TranslationFromKey("BANNED");
		sr_icon.gameObject.SetActive(value: false);
		SoundManager.PlaySound("Ban");
	}

	public void EmitBanSound()
	{
		if (stage == 1)
		{
			SoundManager.PlaySound("Erase");
		}
	}

	public void EmitDrawSound()
	{
		if (stage == 1)
		{
			SoundManager.PlaySound("Draw_Fast");
		}
	}
}
