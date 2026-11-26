using UnityEngine;
using UnityEngine.UI;

public class CollectionItemDisplayUI : MonoBehaviour
{
	[SerializeField]
	private Image image_background;

	[SerializeField]
	private Image image_icon;

	[SerializeField]
	private GameObject lockedOverlay;

	[SerializeField]
	private GameObject newBackground;

	[SerializeField]
	private GameObject newText;

	[SerializeField]
	private float hoveringSize;

	[SerializeField]
	private Color lockedBackgroundColor;

	[SerializeField]
	private Transform transform_icon;

	public RectTransform rt;

	public bool locked;

	public string itemID;

	private void Awake()
	{
		RemoveNew();
	}

	public void Display(string _itemID)
	{
		itemID = _itemID;
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		locked = false;
		if (itemConfig.unlockable && !Data.saveFile.unlockedItems.Contains(itemConfig.ItemId))
		{
			locked = true;
		}
		lockedOverlay.SetActive(locked);
		if (locked)
		{
			image_background.color = lockedBackgroundColor;
			image_icon.color = new Color(0f, 0f, 0f, 0f);
		}
		else
		{
			image_background.color = itemConfig.color;
			image_icon.sprite = itemConfig.sprite;
			image_icon.color = Color.white;
		}
	}

	public void StartHovering()
	{
		BookPageUI_Collection.I.HoverItem(this);
		transform_icon.localScale = Vector3.one * hoveringSize;
		lockedOverlay.transform.localScale = Vector3.one * hoveringSize;
		RemoveNew();
	}

	public void StopHovering()
	{
		BookPageUI_Collection.I.StopHoveringItem();
		transform_icon.localScale = Vector3.one;
		lockedOverlay.transform.localScale = Vector3.one;
	}

	public void SetNew()
	{
		newBackground.SetActive(value: true);
		newText.SetActive(value: true);
	}

	private void RemoveNew()
	{
		newBackground.SetActive(value: false);
		newText.SetActive(value: false);
	}
}
