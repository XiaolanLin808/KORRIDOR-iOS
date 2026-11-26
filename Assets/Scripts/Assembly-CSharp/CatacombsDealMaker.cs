using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CatacombsDealMaker : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private GameObject parent_price;

	[SerializeField]
	private TextMeshPro tm_price;

	[SerializeField]
	private GameObject parent_gems;

	[SerializeField]
	private TextMeshPro tm_gems;

	[SerializeField]
	private SpriteRenderer sr_gem;

	[SerializeField]
	private bool gem;

	public int price;

	[SerializeField]
	private int offerAmount;

	public int gemID;

	private int offerCount;

	public UnityEvent MakeDealEvent;

	[SerializeField]
	private Animator dealMakerAnim;

	public void Setup()
	{
		parent.SetActive(value: false);
		parent_price.SetActive(value: false);
		parent_gems.SetActive(value: false);
		SetPrice();
	}

	public void SetPrice()
	{
		if (gem)
		{
			gemID = Random.Range(0, 5);
			while (CatacombsManager.I.useGemIDInDeals.Contains(gemID))
			{
				gemID = Random.Range(0, 5);
			}
			CatacombsManager.I.useGemIDInDeals.Add(gemID);
			price = 3;
			sr_gem.sprite = R.ls.gemItemPool.items[gemID].sprite;
			tm_gems.text = "x" + price;
		}
	}

	public void Deploy()
	{
		parent.SetActive(value: true);
		parent_price.SetActive(value: false);
		parent_gems.SetActive(value: false);
		tm_price.text = price + " gold";
		tm_price.color = ((Data.saveFile.currentGameSave.gold < (float)price) ? Color.red : R.graphic.moneyColor);
		offerCount = offerAmount;
		if (gem)
		{
			sr_gem.sprite = R.ls.gemItemPool.items[gemID].sprite;
			tm_gems.text = "x" + price;
		}
		if ((bool)dealMakerAnim)
		{
			dealMakerAnim.SetTrigger("ask");
		}
	}

	private int AskedGemCount()
	{
		int num = 0;
		string itemId = R.ls.gemItemPool.items[gemID].ItemId;
		for (int i = 0; i < Data.saveFile.currentGameSave.itemIDs.Count; i++)
		{
			if (Data.saveFile.currentGameSave.itemIDs[i] == itemId)
			{
				num++;
			}
		}
		return num;
	}

	public void Click()
	{
		if (offerCount <= 0)
		{
			return;
		}
		if (gem)
		{
			if (AskedGemCount() < price)
			{
				return;
			}
		}
		else if (Data.saveFile.currentGameSave.gold < (float)price)
		{
			return;
		}
		MakeDeal();
	}

	private void Update()
	{
		tm_gems.color = ((AskedGemCount() < price) ? Color.red : R.graphic.moneyColor);
		if (gem)
		{
			parent_gems.SetActive(value: true);
		}
	}

	public void Hover()
	{
		if (offerCount > 0 && !gem)
		{
			tm_price.color = ((Data.saveFile.currentGameSave.gold < (float)price) ? Color.red : R.graphic.moneyColor);
			parent_price.SetActive(value: true);
		}
	}

	public void StopHovering()
	{
		parent_price.SetActive(value: false);
	}

	private void MakeDeal()
	{
		MakeDealEvent.Invoke();
		if (gem)
		{
			Player.TryLooseItem(R.ls.gemItemPool.items[gemID].ItemId, price);
			tm_gems.color = ((AskedGemCount() < price) ? Color.red : R.graphic.moneyColor);
		}
		else
		{
			Player.SpendMoney(price);
			FXManager.PlayFX("Sell_Gold", base.transform.position);
			SoundManager.PlaySound("Sell_Gold");
			tm_price.color = ((Data.saveFile.currentGameSave.gold < (float)price) ? Color.red : R.graphic.moneyColor);
			offerCount--;
			if (offerCount <= 0)
			{
				parent.SetActive(value: false);
			}
		}
		if ((bool)dealMakerAnim)
		{
			dealMakerAnim.SetTrigger("take");
		}
		PlayerAnimation.I.PickupItem();
	}
}
