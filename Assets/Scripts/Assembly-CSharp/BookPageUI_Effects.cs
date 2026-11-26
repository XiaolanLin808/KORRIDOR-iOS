using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_Effects : BookPageUI
{
	public static BookPageUI_Effects I;

	[SerializeField]
	private Image image_icon;

	[SerializeField]
	private GameObject itemNameParent;

	[SerializeField]
	private TextMeshProUGUI tm_itemName;

	[SerializeField]
	private TextMeshProUGUI tm_description;

	[SerializeField]
	private TextMeshProUGUI tm_details;

	[SerializeField]
	private Image image_background;

	[SerializeField]
	private Color backgroundColor_faded;

	[SerializeField]
	private float iconEnterSize;

	[SerializeField]
	private float iconEnterSpeed;

	[SerializeField]
	private AnimationCurve iconEnterCurve;

	[SerializeField]
	private Image image_frame;

	[SerializeField]
	private Image image_frame_lit;

	private void Awake()
	{
		I = this;
	}

	public override void Display()
	{
		base.Display();
		image_background.color = new Color(0f, 0f, 0f, 0f);
		image_frame.color = Color.white;
		image_frame_lit.color = new Color(1f, 1f, 1f, 0f);
		HideEffect();
	}

	public override void Hide()
	{
		base.Hide();
		HideEffect();
	}

	public void DisplayLocked()
	{
		SoundManager.PlaySound("Hover");
		tm_description.text = R.TranslationFromKey("play more to unlock this item");
		tm_description.maxVisibleCharacters = 9999;
		image_frame.DOFade(1f, 0.1f);
		image_frame_lit.DOFade(0f, 0.1f);
	}

	public void DisplayEffect(string itemId)
	{
		SoundManager.PlaySound("Hover_Stronger");
		image_frame.color = Color.white;
		image_frame_lit.color = new Color(1f, 1f, 1f, 0f);
		ItemConfig itemConfig = R.ItemConfigByID(itemId);
		itemNameParent.SetActive(value: true);
		TextTyper.I.TypeText(itemConfig.ItemNameTranslated(), tm_itemName);
		TextTyper.I.TypeText(R.ItemDescription(itemId), tm_description);
		TextTyper.I.TypeText(itemConfig.ItemDetails(), tm_details, fast: true);
		image_icon.sprite = itemConfig.sprite;
		image_icon.color = Color.white;
		image_icon.transform.localScale = Vector3.one * iconEnterSize;
		image_icon.transform.DOScale(Vector3.one, iconEnterSpeed).SetEase(iconEnterCurve);
		image_background.DOColor(itemConfig.color, 0.2f);
		image_frame.DOFade(0f, 0.1f);
		image_frame_lit.DOFade(1f, 0.1f);
		Color color = itemConfig.color;
		color.a = 0.45f;
		image_icon.color = Color.white;
		tm_itemName.color = Color.white;
	}

	public void HideEffect()
	{
		image_background.DOColor(backgroundColor_faded, 0.2f);
		itemNameParent.SetActive(value: false);
		tm_details.text = "";
		tm_description.text = "";
		image_icon.color = new Color(0f, 0f, 0f, 0f);
		image_icon.sprite = null;
		image_frame.DOFade(1f, 0.1f);
		image_frame_lit.DOFade(0f, 0.1f);
	}
}
