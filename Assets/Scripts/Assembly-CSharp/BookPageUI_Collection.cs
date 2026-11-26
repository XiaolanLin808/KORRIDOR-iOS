using TMPro;
using UnityEngine;

public class BookPageUI_Collection : BookPageUI
{
	public static BookPageUI_Collection I;

	[SerializeField]
	private GameObject itemDisplayTemplate;

	[SerializeField]
	private Transform itemDisplaysParent;

	[SerializeField]
	private RectTransform highlight;

	[SerializeField]
	private GameObject highlightQuestionMark;

	[SerializeField]
	private int wrappingAmount;

	[SerializeField]
	private int wrappingAmount_demo;

	[SerializeField]
	private float distance_x;

	[SerializeField]
	private float distance_y;

	[SerializeField]
	private TextMeshProUGUI tm_header;

	[SerializeField]
	private CollectionItemDisplayUI currentHoveringItemDisplayUI;

	private void Awake()
	{
		I = this;
		highlight.gameObject.SetActive(value: false);
	}

	public override void Display()
	{
		base.Display();
		int num = 0;
		int num2 = 0;
		int num3 = wrappingAmount;
		if (R.gs.gameMode == GameMode.demo)
		{
			num3 = wrappingAmount_demo;
			itemDisplaysParent.transform.localScale = Vector3.one * 1.3f;
			tm_header.text = R.TranslationFromKey("rune collection");
		}
		for (int i = 0; i < R.ls.runeItemPool.items.Length && (R.gs.gameMode != GameMode.demo || i <= 8); i++)
		{
			tm_header.text = R.TranslationFromKey("rune collection");
			CollectionItemDisplayUI component = Object.Instantiate(itemDisplayTemplate, itemDisplaysParent).GetComponent<CollectionItemDisplayUI>();
			component.Display(R.ls.runeItemPool.items[i].ItemId);
			if (Data.saveFile.collectionNewItems.Contains(R.ls.runeItemPool.items[i].ItemId))
			{
				Data.saveFile.collectionNewItems.Remove(R.ls.runeItemPool.items[i].ItemId);
				component.SetNew();
			}
			float num4 = 0f;
			_ = R.ls.runeItemPool.items[i].type;
			_ = 2;
			component.rt.anchoredPosition = new Vector2((float)num * distance_x, (float)num2 * distance_y + num4);
			num++;
			if (num > num3)
			{
				num = 0;
				num3 = ((R.gs.gameMode == GameMode.demo) ? wrappingAmount_demo : wrappingAmount);
				num2++;
			}
		}
		itemDisplayTemplate.SetActive(value: false);
	}

	private void Update()
	{
		if (currentHoveringItemDisplayUI == null)
		{
			highlight.gameObject.SetActive(value: false);
			return;
		}
		highlight.gameObject.SetActive(value: true);
		highlight.anchoredPosition = currentHoveringItemDisplayUI.rt.anchoredPosition;
	}

	public void HoverItem(CollectionItemDisplayUI itemDisplayUI)
	{
		currentHoveringItemDisplayUI = itemDisplayUI;
		if (currentHoveringItemDisplayUI.locked)
		{
			highlightQuestionMark.SetActive(value: true);
			BookPageUI_Effects.I.DisplayLocked();
		}
		else
		{
			highlightQuestionMark.SetActive(value: false);
			BookPageUI_Effects.I.DisplayEffect(currentHoveringItemDisplayUI.itemID);
		}
	}

	public void StopHoveringItem()
	{
		currentHoveringItemDisplayUI = null;
		BookPageUI_Effects.I.HideEffect();
	}
}
