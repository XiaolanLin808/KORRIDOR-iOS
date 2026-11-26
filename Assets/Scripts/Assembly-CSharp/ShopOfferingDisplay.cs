using TMPro;
using UnityEngine;

public class ShopOfferingDisplay : MonoBehaviour
{
	public ItemConfig currentItem;

	public TextMeshPro tm_name;

	public TextMeshPro tm_price;

	public TextMeshPro tm_price_mark;

	public SpriteRenderer sr_mark;

	public SpriteRenderer sr_icon;

	[SerializeField]
	private GameObject priceParent;

	[SerializeField]
	private GameObject descriptionParent;

	[SerializeField]
	private TextMeshPro tm_description;

	[SerializeField]
	private GameObject placeholderParent;

	[SerializeField]
	private DiegeticItemDisplay itemDisplay;

	private CatacombsInteractionManager_Shop shopManager;

	public bool floatAnim;

	private string currentDescription;

	public virtual void DisplayConfig()
	{
		if (currentItem == null)
		{
			itemDisplay.gameObject.SetActive(value: false);
			placeholderParent.SetActive(value: false);
			StopHover();
			return;
		}
		currentDescription = R.ItemDescription(currentItem.ItemId);
		if (currentItem.currency == Currency.gold || currentItem.currency == Currency.marks)
		{
			Analytics.AddOfferedItem(currentItem.ItemId);
		}
		if (currentItem.mesh != null)
		{
			itemDisplay.Display(currentItem);
			itemDisplay.gameObject.SetActive(value: true);
			placeholderParent.SetActive(value: false);
			itemDisplay.GetComponent<Animator>().SetBool("spinning", value: false);
		}
		else
		{
			itemDisplay.gameObject.SetActive(value: false);
			placeholderParent.SetActive(value: true);
			sr_icon.sprite = currentItem.sprite;
		}
		tm_name.text = currentItem.ItemNameTranslated();
		tm_description.text = currentDescription;
		if (currentItem.price == 0)
		{
			priceParent.SetActive(value: false);
		}
		else
		{
			priceParent.SetActive(value: true);
			switch (currentItem.currency)
			{
			case Currency.gold:
				tm_price.text = currentItem.price + "g";
				tm_price_mark.text = "";
				tm_price.color = ((Data.saveFile.currentGameSave.gold >= (float)currentItem.price) ? R.graphic.moneyColor : Color.red);
				sr_mark.gameObject.SetActive(value: false);
				break;
			case Currency.marks:
				tm_price.text = "";
				tm_price_mark.text = currentItem.price.ToString();
				tm_price_mark.color = ((Data.saveFile.currentGameSave.marks >= currentItem.price) ? R.graphic.markColor : Color.red);
				sr_mark.gameObject.SetActive(value: true);
				break;
			}
		}
		shopManager = CatacombsManager.I.currentInteractionManager as CatacombsInteractionManager_Shop;
		itemDisplay.anim.speed = (floatAnim ? 1f : 0f);
		StopHover();
	}

	public void Click()
	{
		if (shopManager.TryBuyItem(currentItem, base.transform))
		{
			base.gameObject.SetActive(value: false);
		}
	}

	public void Hover()
	{
		SoundManager.PlaySound("Hover");
		descriptionParent.SetActive(value: true);
		switch (currentItem.currency)
		{
		case Currency.gold:
			tm_price.color = ((Data.saveFile.currentGameSave.gold >= (float)currentItem.price) ? R.graphic.moneyColor : Color.red);
			break;
		case Currency.marks:
			tm_price_mark.color = ((Data.saveFile.currentGameSave.marks >= currentItem.price) ? R.graphic.markColor : Color.red);
			break;
		}
		shopManager.PrepareSale();
	}

	public void StopHover()
	{
		descriptionParent.SetActive(value: false);
		shopManager.StopPreparingSale();
	}
}
