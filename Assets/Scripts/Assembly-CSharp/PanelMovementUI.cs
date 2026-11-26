using DG.Tweening;
using UnityEngine;

public class PanelMovementUI : MonoBehaviour
{
	public bool horizontal;

	[SerializeField]
	private RectTransform panelParent;

	[SerializeField]
	private float panelYPos_high;

	[SerializeField]
	private float panelYPos_low;

	public float panelLoweringSpeed;

	public float panelRaisingSpeed;

	[SerializeField]
	private AnimationCurve panelLoweringCurve;

	[SerializeField]
	private AnimationCurve panelRaisingCurve;

	private Tween tween;

	public void Raise(bool sound = true)
	{
		if (sound)
		{
			SoundManager.PlaySound("PanelUp");
		}
		tween.Kill();
		if (horizontal)
		{
			tween = panelParent.DOAnchorPosX(panelYPos_high, panelRaisingSpeed).SetEase(panelRaisingCurve);
		}
		else
		{
			tween = panelParent.DOAnchorPosY(panelYPos_high, panelRaisingSpeed).SetEase(panelRaisingCurve);
		}
	}

	public void RaiseInstantly()
	{
		tween.Kill();
		panelParent.anchoredPosition = new Vector2(panelParent.anchoredPosition.x, panelYPos_high);
	}

	public void Lower(bool animate, bool sound = true)
	{
		if (sound)
		{
			SoundManager.PlaySound("PanelDown");
		}
		tween.Kill();
		if (animate)
		{
			if (horizontal)
			{
				panelParent.anchoredPosition = new Vector2(panelYPos_high, panelParent.anchoredPosition.y);
				tween = panelParent.DOAnchorPosX(panelYPos_low, panelLoweringSpeed).SetEase(panelLoweringCurve);
			}
			else
			{
				panelParent.anchoredPosition = new Vector2(panelParent.anchoredPosition.x, panelYPos_high);
				tween = panelParent.DOAnchorPosY(panelYPos_low, panelLoweringSpeed).SetEase(panelLoweringCurve);
			}
		}
		else if (horizontal)
		{
			panelParent.anchoredPosition = new Vector2(panelYPos_low, panelParent.anchoredPosition.y);
		}
		else
		{
			panelParent.anchoredPosition = new Vector2(panelParent.anchoredPosition.x, panelYPos_low);
		}
	}
}
