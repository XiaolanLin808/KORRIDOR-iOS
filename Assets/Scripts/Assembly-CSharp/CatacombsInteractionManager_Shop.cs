using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public class CatacombsInteractionManager_Shop : CatacombsInteractionManager
{
	public int requirementCount;

	public List<ItemConfig> currentOfferings;

	public List<ItemConfig> currentGems = new List<ItemConfig>();

	public ShopConfig shopConfig;

	public CatacombsShopDisplay shopDisplay;

	[Header("Events")]
	[SerializeField]
	private UnityEvent<Color> OnTrinketOffered;

	[SerializeField]
	private UnityEvent OnDeploy;

	[SerializeField]
	private UnityEvent OnMakeSale;

	[SerializeField]
	private CatacombsDeal[] deals;

	[SerializeField]
	private CatacombsDealMaker[] dealMakers;

	[SerializeField]
	private Animator shopkeeperAnimator;

	[SerializeField]
	private bool onlyOneChoice;

	[SerializeField]
	private float delayBeforeDisplayingOffers;

	[SerializeField]
	private string deployMessage;

	[SerializeField]
	private float delayBeforeDeployingDeals;

	[SerializeField]
	private float delayBetweenDeals;

	[SerializeField]
	private bool rerollsDeals;

	[SerializeField]
	private string elapsedAnimatorTime;

	private float idleT;

	public bool preparingSale;

	public bool canReroll = true;

	private List<ItemConfig> availableOfferings = new List<ItemConfig>();

	public override void Activate(bool alternatePlacement = false)
	{
		base.Activate(alternatePlacement);
		CatacombsManager.I.useGemIDInDeals.Clear();
		for (int i = 0; i < dealMakers.Length; i++)
		{
			dealMakers[i].Setup();
		}
		for (int j = 0; j < deals.Length; j++)
		{
			deals[j].Setup();
		}
		preparingSale = false;
	}

	public override void InteractionUpdate()
	{
		if (requirementCount < 5 && (shopConfig.requireGemsToMakeOffers || shopConfig.requireMarksToMakeOffers))
		{
			if (shopConfig.requireGemsToMakeOffers)
			{
				AskForGemUpdate();
			}
			if (shopConfig.requireMarksToMakeOffers)
			{
				AskForMarksUpdate();
			}
			return;
		}
		if (!deployed)
		{
			Deploy();
		}
		if (elapsedAnimatorTime != "")
		{
			idleT += Time.deltaTime / 5f;
			if (idleT > 1f)
			{
				idleT--;
			}
			shopkeeperAnimator.SetFloat(elapsedAnimatorTime, idleT);
		}
	}

	public override void TryOfferItem(string itemID)
	{
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		if (itemConfig.type != ItemType.gem && itemConfig.type != ItemType.trinket)
		{
			return;
		}
		switch (itemConfig.type)
		{
		case ItemType.gem:
			if (shopConfig.requireGemsToMakeOffers && requirementCount < 5)
			{
				if (itemConfig.type != ItemType.gem)
				{
					return;
				}
				SoundManager.PlaySound("Sell_Gem");
				requirementCount++;
				currentGems.Add(itemConfig);
				Player.TryLooseItem(itemConfig.ItemId, 1);
				OnTrinketOffered.Invoke(itemConfig.color);
			}
			else if (deployed)
			{
				Player.TryLooseItem(itemConfig.ItemId, 1, gainMoney: true);
			}
			break;
		case ItemType.trinket:
			Player.TryLooseItem(itemConfig.ItemId, 1, gainMoney: true);
			break;
		}
		Player.CalculateTotalAmounts();
		PlayerWeapon.I.RefreshSideCannons();
	}

	public override void TryOfferMark()
	{
		if (Data.saveFile.currentGameSave.marks >= 1)
		{
			if (shopConfig.requireMarksToMakeOffers && requirementCount < 5)
			{
				requirementCount++;
				Data.saveFile.currentGameSave.marks--;
				OnTrinketOffered.Invoke(Color.green);
			}
			Player.TakeDamage(Player.HPPerMark(), ignoreArmor: true);
			HealthUI.I.GiveMarkFeeback();
			Player.CalculateTotalAmounts();
		}
	}

	public bool TryBuyItem(ItemConfig config, Transform itemDisplayTransform)
	{
		if (config.price > 0)
		{
			switch (config.currency)
			{
			case Currency.gold:
				if (Data.saveFile.currentGameSave.gold < (float)config.price)
				{
					SoundManager.PlaySound("CantBuy");
					return false;
				}
				Player.SpendMoney(config.price);
				break;
			case Currency.marks:
				if (Data.saveFile.currentGameSave.marks < config.price)
				{
					SoundManager.PlaySound("CantBuy");
					return false;
				}
				Data.saveFile.currentGameSave.marks -= config.price;
				HealthUI.I.HPFeedback((float)config.price * Player.HPPerMark(), R.graphic.markColor, positive: false);
				Player.ResetGameplayValues();
				break;
			}
			CatacombsManager.I.SellFeedback(!shopConfig.mark, itemDisplayTransform.position);
		}
		Player.GetItem(config.ItemId + "-" + shopConfig.shopName + Data.saveFile.currentGameSave.currentStage);
		currentOfferings.Remove(config);
		if (shopkeeperAnimator != null)
		{
			shopkeeperAnimator.SetTrigger("buy");
		}
		Player.CalculateTotalAmounts();
		OnMakeSale.Invoke();
		if (onlyOneChoice)
		{
			shopDisplay.Clear();
		}
		return true;
	}

	public void PrepareSale()
	{
		preparingSale = true;
		if (shopkeeperAnimator != null)
		{
			shopkeeperAnimator.SetBool("preparingSale", value: true);
		}
	}

	public void StopPreparingSale()
	{
		preparingSale = false;
		if (shopkeeperAnimator != null)
		{
			shopkeeperAnimator.SetBool("preparingSale", value: false);
		}
	}

	public void Reroll()
	{
		if (!shopDisplay.inSequence && availableOfferings.Count >= 0)
		{
			SoundManager.PlaySound("Reroll");
			if (shopkeeperAnimator != null)
			{
				shopkeeperAnimator.SetTrigger("reroll");
			}
			SetOfferings();
			if (rerollsDeals)
			{
				StartCoroutine(RerollDealsCoroutine());
			}
			shopDisplay.RerollSequence();
		}
	}

	private IEnumerator RerollDealsCoroutine()
	{
		for (int i = 0; i < deals.Length; i++)
		{
			deals[i].gameObject.SetActive(value: false);
		}
		CatacombsManager.I.useGemIDInDeals.Clear();
		for (int j = 0; j < deals.Length; j++)
		{
			deals[j].gameObject.SetActive(value: true);
			deals[j].Reroll();
			yield return new WaitForSeconds(0.15f);
		}
	}

	private void SetOfferings()
	{
		availableOfferings.Clear();
		int i;
		for (i = 0; i < shopConfig.offeredItems.Length; i++)
		{
			bool flag = true;
			ItemConfig itemConfig = shopConfig.offeredItems[i];
			if (Data.saveFile.currentGameSave.itemIDs.Any((string id) => id.Contains(shopConfig.offeredItems[i].ItemId)))
			{
				flag = false;
			}
			else
			{
				if (itemConfig.ItemId.Contains("extension"))
				{
					flag = false;
					for (int num = 0; num < Data.saveFile.currentGameSave.itemIDs.Count; num++)
					{
						if (Data.saveFile.currentGameSave.itemIDs[num].Contains(itemConfig.associatedRune))
						{
							flag = true;
							break;
						}
					}
				}
				switch (itemConfig.requirement)
				{
				case ItemRequirement.holy:
					if (!Player.HasHoly())
					{
						flag = false;
					}
					break;
				case ItemRequirement.blood:
					if (!Player.HasBloodEffect())
					{
						flag = false;
					}
					break;
				}
			}
			if (itemConfig.requiredTrivia != "" && !Data.saveFile.drawnTrivia.Contains(itemConfig.requiredTrivia))
			{
				flag = false;
			}
			if (currentOfferings.Contains(shopConfig.offeredItems[i]))
			{
				flag = false;
			}
			if (flag)
			{
				availableOfferings.Add(itemConfig);
			}
		}
		canReroll = false;
		if (availableOfferings.Count <= 0)
		{
			return;
		}
		currentOfferings.Clear();
		int num2 = shopConfig.offeringAmount;
		int num3 = 0;
		while (num2 > 0 && num3 < 100)
		{
			num3++;
			int index = Random.Range(0, availableOfferings.Count);
			if (!(availableOfferings[index] == null) && !currentOfferings.Contains(availableOfferings[index]))
			{
				for (int num4 = 0; num4 < availableOfferings[index].offeringAmount; num4++)
				{
					currentOfferings.Add(availableOfferings[index]);
					canReroll = true;
				}
				num2--;
			}
		}
	}

	private IEnumerator WaitThenDisplayOffers()
	{
		yield return new WaitForSeconds(delayBeforeDisplayingOffers);
		shopDisplay.Deploy();
	}

	private IEnumerator WaitThenDisplayDeals()
	{
		yield return new WaitForSeconds(delayBeforeDeployingDeals);
		for (int i = 0; i < deals.Length; i++)
		{
			deals[i].Deploy();
			dealMakers[i].Deploy();
			yield return new WaitForSeconds(delayBetweenDeals);
		}
	}

	private void Deploy()
	{
		deployed = true;
		SoundManager.PlaySound("ShopReveal");
		Analytics.CheckCurrentShopName(shopConfig.shopName);
		SetOfferings();
		if (delayBeforeDisplayingOffers > 0f)
		{
			StartCoroutine(WaitThenDisplayOffers());
		}
		else
		{
			shopDisplay.Deploy();
		}
		if (delayBeforeDeployingDeals > 0f)
		{
			StartCoroutine(WaitThenDisplayDeals());
		}
		else
		{
			for (int i = 0; i < deals.Length; i++)
			{
				deals[i].Deploy();
			}
			for (int j = 0; j < dealMakers.Length; j++)
			{
				dealMakers[j].Deploy();
			}
		}
		if (shopkeeperAnimator != null)
		{
			shopkeeperAnimator.SetTrigger("deploy");
		}
		OnDeploy.Invoke();
		if (deployMessage == "Boccace")
		{
			SoundManager.PlaySound("BoccaceSpeak");
			if (R.HistoricalSequenceComplete())
			{
				MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("you're here in time!"));
			}
			else
			{
				MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("you are too late..."));
			}
		}
	}

	private void AskForGemUpdate()
	{
	}

	private void AskForMarksUpdate()
	{
	}
}
