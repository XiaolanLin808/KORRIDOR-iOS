using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlackScreenUI : MonoBehaviour
{
	public static BlackScreenUI I;

	[SerializeField]
	private Image image;

	public bool slowFadeOut;

	[SerializeField]
	private GameObject loadingScreenParent;

	[SerializeField]
	private TextMeshProUGUI tm_loadingScreenTips;

	[SerializeField]
	private RectTransform rt_loadingScreenTips;

	[SerializeField]
	private float tipsLowerPos;

	[SerializeField]
	private float enterSpeed;

	[SerializeField]
	private Image image_skullFill;

	[SerializeField]
	private Image image_skull;

	[SerializeField]
	private Image image_sleep;

	[SerializeField]
	private Image image_fill;

	[SerializeField]
	private Image image_fill_sleep;

	[SerializeField]
	private Animator anim_load;

	[SerializeField]
	private float exitSpeed;

	[SerializeField]
	private Color normalColor;

	[SerializeField]
	private Color sleepingColor;

	private float skullA;

	private float skullFillA;

	private float baseTipsPos;

	public bool superSlowFadeOut;

	private Tween fadeTween;

	private void Awake()
	{
		I = this;
		skullA = image_skull.color.a;
		skullFillA = image_skullFill.color.a;
		baseTipsPos = rt_loadingScreenTips.anchoredPosition.y;
		loadingScreenParent.SetActive(value: false);
	}

	public void StartNormal()
	{
		if (R.blackScreenFaded)
		{
			FadeInInstantly();
			FadeOut();
		}
		else
		{
			image.DOFade(0f, 0f);
		}
	}

	public void LoadingScreen()
	{
		StartCoroutine(LoadingScreenCoroutine());
	}

	private IEnumerator LoadingScreenCoroutine()
	{
		if (Data.saveFile.unlockedItems.Contains("rune_burst"))
		{
			tm_loadingScreenTips.text = R.TranslationFromKey("LoadingScreenTip" + Random.Range(1, 23));
		}
		else
		{
			tm_loadingScreenTips.text = "";
		}
		loadingScreenParent.SetActive(value: true);
		((Graphic)tm_loadingScreenTips).DOFade(0f, 0f);
		rt_loadingScreenTips.anchoredPosition = new Vector2(0f, baseTipsPos + tipsLowerPos);
		image_sleep.DOFade(0f, 0f);
		image_skull.DOFade(0f, 0f);
		if (!Data.saveFile.sleeping)
		{
			anim_load.SetTrigger("load");
		}
		image_fill.fillAmount = 0f;
		image_fill_sleep.fillAmount = 0f;
		SoundManager.PlaySound(Data.saveFile.sleeping ? "Sleep" : "MenuDoor_Open");
		Color color = (Data.saveFile.sleeping ? sleepingColor : normalColor);
		color.a = 0f;
		image.color = color;
		FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.3f);
		float loadingTime = R.gs.loadingScreenTime - R.graphic.blackScreenFadeSpeed - exitSpeed - 0.3f;
		if (Data.saveFile.sleeping)
		{
			image_sleep.DOFade(skullA, enterSpeed);
		}
		else
		{
			image_skull.DOFade(skullA, enterSpeed);
		}
		if (Data.saveFile.sleeping)
		{
			image_fill_sleep.DOFillAmount(1f, loadingTime);
		}
		else
		{
			image_fill.DOFillAmount(1f, loadingTime);
		}
		yield return new WaitForSeconds(0.5f);
		if (!Data.saveFile.sleeping)
		{
			rt_loadingScreenTips.DOAnchorPosY(baseTipsPos, enterSpeed);
			((Graphic)tm_loadingScreenTips).DOFade(1f, enterSpeed);
		}
		yield return new WaitForSeconds(loadingTime / 2f - 0.5f);
		yield return new WaitForSeconds(loadingTime / 2f);
		if (Data.saveFile.sleeping)
		{
			image_sleep.DOFade(0f, exitSpeed);
		}
		else
		{
			image_skull.DOFade(0f, exitSpeed);
		}
		image_fill.DOFade(0f, exitSpeed);
		image_fill_sleep.DOFade(0f, exitSpeed);
		((Graphic)tm_loadingScreenTips).DOFade(0f, exitSpeed);
		if (!Data.saveFile.sleeping)
		{
			SoundManager.PlaySound("MenuDoor_Close");
		}
		yield return new WaitForSeconds(exitSpeed);
	}

	public void FadeInInstantly()
	{
		image.DOFade(1f, 0f);
	}

	public void FadeIn()
	{
		fadeTween.Kill();
		R.blackScreenFaded = true;
		fadeTween = image.DOFade(1f, R.graphic.blackScreenFadeSpeed);
	}

	public void FadeOut()
	{
		fadeTween.Kill();
		R.blackScreenFaded = false;
		if (superSlowFadeOut)
		{
			superSlowFadeOut = false;
			fadeTween = image.DOFade(0f, R.graphic.blackScreenFadeSpeed * 8f);
		}
		else if (slowFadeOut)
		{
			fadeTween = image.DOFade(0f, R.graphic.blackScreenFadeSpeed * 4f);
		}
		else
		{
			fadeTween = image.DOFade(0f, R.graphic.blackScreenFadeSpeed);
		}
	}
}
