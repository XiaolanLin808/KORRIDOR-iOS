using System.Collections;
using UnityEngine;

public class CatacombsDeal_Turks : CatacombsDeal
{
	[SerializeField]
	private DiegeticItemDisplay[] itemDisplays;

	[SerializeField]
	private CatacombsDealMaker dealMaker;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private Animator turksAnim;

	[SerializeField]
	private int animInt;

	private int offerAmount;

	private int offerGemID;

	public override void Setup()
	{
		SetOffers();
		parent.SetActive(value: false);
	}

	public override void Deploy()
	{
		base.Deploy();
		parent.SetActive(value: true);
		for (int i = 0; i < itemDisplays.Length; i++)
		{
			itemDisplays[i].gameObject.SetActive(value: false);
		}
		StartCoroutine(DeployCoroutine());
	}

	private IEnumerator DeployCoroutine()
	{
		SoundManager.PlaySound("SwapCups");
		for (int i = 0; i < itemDisplays.Length; i++)
		{
			itemDisplays[i].gameObject.SetActive(value: true);
			yield return new WaitForSeconds(0.1f);
		}
	}

	public override void MakeDeal()
	{
		PlayerDisplay.I.CatacombsGemFeedback(offerGemID, offerAmount);
		turksAnim.SetTrigger("makeDeal_" + animInt);
		StartCoroutine(DealCoroutine());
	}

	private IEnumerator DealCoroutine()
	{
		for (int i = 0; i < offerAmount; i++)
		{
			Player.GetItem(R.ls.gemItemPool.items[offerGemID].ItemId);
			itemDisplays[i].gameObject.SetActive(value: false);
			yield return new WaitForSeconds(0.1f);
		}
		for (int i = 0; i < offerAmount; i++)
		{
			itemDisplays[i].gameObject.SetActive(value: true);
			yield return new WaitForSeconds(0.1f);
		}
	}

	public override void Reroll()
	{
		base.Reroll();
		dealMaker.SetPrice();
		SoundManager.PlaySound("SwapCups");
		SetOffers();
	}

	private void SetOffers()
	{
		int gemID = dealMaker.gemID;
		for (offerGemID = Random.Range(0, 5); offerGemID == gemID; offerGemID = Random.Range(0, 5))
		{
		}
		offerAmount = 3;
		for (int i = 0; i < itemDisplays.Length; i++)
		{
			itemDisplays[i].Display(R.ls.gemItemPool.items[offerGemID]);
		}
	}
}
