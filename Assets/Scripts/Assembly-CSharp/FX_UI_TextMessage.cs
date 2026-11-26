using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FX_UI_TextMessage : FX
{
	[SerializeField]
	private TextMeshProUGUI tm;

	[SerializeField]
	private RectTransform parent;

	[SerializeField]
	private float startingHeight;

	[SerializeField]
	private float height;

	[SerializeField]
	private float outHeight;

	[SerializeField]
	private float inSpeed;

	[SerializeField]
	private float staySpeed;

	[SerializeField]
	private float outSpeed;

	[SerializeField]
	private float inSize;

	[SerializeField]
	private float outSize;

	[SerializeField]
	private float inOpacity;

	[SerializeField]
	private float outOpacity;

	public void Setup(string text, Color color, float size)
	{
		tm.text = text;
		tm.fontSize = size;
		tm.color = color;
	}

	public override void Play()
	{
		base.Play();
		parent.anchoredPosition = Vector2.zero;
		((Graphic)tm).DOFade(inOpacity, 0f);
		parent.localScale = Vector3.one * inSize;
		parent.anchoredPosition = new Vector2(0f, startingHeight);
		parent.DOScale(Vector3.one, inSpeed);
		((Graphic)tm).DOFade(1f, inSpeed);
		parent.DOAnchorPos(new Vector2(0f, height), inSpeed).OnComplete(() =>
		{
			parent.DOAnchorPos(new Vector2(0f, height), staySpeed).OnComplete(() =>
			{
				parent.DOScale(Vector3.one * outSize, outSpeed);
				parent.DOAnchorPos(new Vector2(0f, outHeight), outSpeed);
				((Graphic)tm).DOFade(outOpacity, outSpeed);
			});
		});
	}
}
