using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemUnlockedUI : MonoBehaviour
{
	public static ItemUnlockedUI I;

	[SerializeField]
	private GameObject graphicsParent;

	[SerializeField]
	private TextMeshProUGUI tm_new;

	[SerializeField]
	private GameObject itemParent;

	[SerializeField]
	private Image image_background;

	[SerializeField]
	private Image image_icon;

	[SerializeField]
	private TextMeshProUGUI tm_description;

	private bool displaying;

	private void Awake()
	{
		I = this;
		Hide();
	}

	private void Display()
	{
		graphicsParent.SetActive(value: true);
		displaying = true;
	}

	private void Hide()
	{
		graphicsParent.SetActive(value: false);
		displaying = false;
	}

	private void DisplayItem(string itemID)
	{
		Display();
		itemParent.SetActive(value: true);
		tm_new.text = R.TranslationFromKey("new rune!");
		tm_description.text = R.ItemDescription(itemID, 1, doubleSpace: true);
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		image_background.color = itemConfig.color;
		image_icon.color = Color.white;
		image_icon.sprite = itemConfig.sprite;
	}

	public void ClickNext()
	{
		displaying = false;
		if (!DisplayUpdate())
		{
			Hide();
		}
	}

	public bool DisplayUpdate()
	{
		if (displaying)
		{
			return false;
		}
		if (Data.saveFile.unlockedItemIDsToDisplay.Count > 0)
		{
			DisplayItem(Data.saveFile.unlockedItemIDsToDisplay[0]);
			Data.saveFile.unlockedItemIDsToDisplay.RemoveAt(0);
			return true;
		}
		return false;
	}
}
