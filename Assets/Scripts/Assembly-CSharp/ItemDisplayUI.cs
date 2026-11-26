using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDisplayUI : MonoBehaviour
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Image shadow;

	[SerializeField]
	private Image background;

	[SerializeField]
	private Image background_gem;

	public RectTransform rt;

	[SerializeField]
	private GameObject backgroundGO_gem;

	[SerializeField]
	private GameObject backgroundGO_item;

	[SerializeField]
	private TextMeshProUGUI tm_amount;

	[SerializeField]
	private TextMeshProUGUI tm_amount_gem;

	[SerializeField]
	private GameObject descriptionParent;

	[SerializeField]
	private GameObject descriptionParent_gem;

	[SerializeField]
	private TextMeshProUGUI tm_description;

	[SerializeField]
	private TextMeshProUGUI tm_description_gem;

	[SerializeField]
	private GameObject priceParent;

	[SerializeField]
	private TextMeshProUGUI tm_price;

	[SerializeField]
	private Animator blinkingAnim;

	public Transform parent;

	public string itemID;

	private bool gem;

	private float price;

	public int xPos;

	public int yPos;

	public int currentAmount;

	[SerializeField]
	private float iconEnterSize;

	[SerializeField]
	private float iconEnterSpeed;

	private ItemConfig currentItemConfig;

	public void Blink()
	{
		blinkingAnim.SetTrigger("blink");
	}

	public void SlowBlink()
	{
		blinkingAnim.SetTrigger("slowBlink");
	}

	private void Awake()
	{
		StopHovering();
	}

	private void Start()
	{
		StopHovering();
	}

	private void Update()
	{
		background.color = CorridorManager.I.uiColor;
		background_gem.color = CorridorManager.I.uiColor;
	}

	public void Display(string _itemID, int amount = 1)
	{
		if (!(itemID == _itemID) || currentAmount != amount)
		{
			itemID = _itemID;
			currentItemConfig = R.ItemConfigByID(itemID);
			icon.sprite = currentItemConfig.sprite;
			shadow.sprite = icon.sprite;
			shadow.color = new Color(0f, 0f, 0f, 0.6f);
			icon.color = Color.white;
			if (currentAmount < 1 && amount == 1)
			{
				StopHovering();
			}
			currentAmount = amount;
			gem = currentItemConfig.type == ItemType.gem;
			tm_price.text = currentItemConfig.sellPrice.ToString();
			price = currentItemConfig.sellPrice;
			if (gem)
			{
				backgroundGO_gem.SetActive(value: true);
				tm_amount_gem.gameObject.SetActive(value: true);
				tm_amount_gem.text = amount.ToString();
				tm_amount.gameObject.SetActive(value: false);
				backgroundGO_item.SetActive(value: false);
				tm_description_gem.text = R.ItemDescription(itemID, amount);
				descriptionParent.SetActive(value: false);
			}
			else
			{
				background.fillAmount = ((currentItemConfig.type == ItemType.trinket) ? 0.63f : 1f);
				icon.color = Color.white;
				backgroundGO_gem.SetActive(value: false);
				tm_amount_gem.gameObject.SetActive(value: false);
				tm_amount.gameObject.SetActive(value: true);
				tm_amount.text = ((currentItemConfig.type == ItemType.trinket) ? "" : amount.ToString());
				backgroundGO_item.SetActive(value: true);
				tm_description.text = R.ItemDescription(itemID, amount);
				descriptionParent_gem.SetActive(value: false);
			}
			rt.SetParent(parent, worldPositionStays: false);
			icon.transform.localScale = Vector3.one * ScaleMultiplier();
			shadow.transform.localScale = Vector3.one * ScaleMultiplier();
		}
	}

	private float ScaleMultiplier()
	{
		if (!currentItemConfig)
		{
			return 0f;
		}
		if (currentItemConfig.type == ItemType.trinket)
		{
			return 0.8f;
		}
		return 1f;
	}

	private void ActivateDescription()
	{
		if (gem)
		{
			descriptionParent_gem.SetActive(value: true);
		}
		else
		{
			descriptionParent.SetActive(value: true);
		}
	}

	private void DeactivateDescription()
	{
		descriptionParent.SetActive(value: false);
		descriptionParent_gem.SetActive(value: false);
	}

	public void StartHovering()
	{
		rt.SetParent(null, worldPositionStays: false);
		rt.SetParent(parent, worldPositionStays: false);
		if ((bool)CatacombsManager.I && price > 0f && CatacombsManager.I.currentInteractionManager is CatacombsInteractionManager_Shop && CatacombsManager.I.currentInteractionManager.deployed)
		{
			priceParent.SetActive(value: true);
		}
		ActivateDescription();
	}

	public bool Hovering()
	{
		if (!descriptionParent.activeInHierarchy)
		{
			return descriptionParent_gem.activeInHierarchy;
		}
		return true;
	}

	public void StopHovering()
	{
		priceParent.SetActive(value: false);
		rt.SetParent(parent, worldPositionStays: false);
		DeactivateDescription();
	}

	public void Click()
	{
		if (!R.InTutorial() && currentItemConfig.type != ItemType.rune && (bool)CatacombsManager.I)
		{
			CatacombsManager.I.TryOfferItem(itemID);
			StartHovering();
		}
	}

	public void GainAnim()
	{
		shadow.color = new Color(0f, 0f, 0f, 0f);
		shadow.DOFade(0.6f, iconEnterSpeed);
		shadow.transform.localScale = Vector3.one * ScaleMultiplier();
		icon.transform.localScale = Vector3.one * iconEnterSize * ScaleMultiplier();
		icon.transform.DOScale(Vector3.one * ScaleMultiplier(), iconEnterSpeed);
		StopHovering();
	}
}
