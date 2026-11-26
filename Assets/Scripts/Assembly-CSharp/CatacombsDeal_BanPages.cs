using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CatacombsDeal_BanPages : CatacombsDeal
{
	[SerializeField]
	private GameObject activatedObject;

	[SerializeField]
	private BanPage[] banPages;

	public List<ItemConfig> configs;

	public bool appearsInSmoke;

	[SerializeField]
	private Animator anim;

	[SerializeField]
	private GameObject parent;

	public int maxDeals;

	private int dealCount;

	public override void Setup()
	{
		activatedObject.SetActive(value: false);
		dealCount = 0;
		if (appearsInSmoke)
		{
			anim.gameObject.SetActive(value: false);
		}
	}

	public override void Deploy()
	{
		if (appearsInSmoke)
		{
			anim.gameObject.SetActive(value: true);
			FXManager.PlayFX("CupDealerTeleport", anim.transform.position);
			SoundManager.PlaySoundAtPosition("Priest_Summon", anim.transform.position);
		}
		List<int> list = new List<int>();
		int num = 0;
		for (int i = 0; i < R.ls.runeItemPool.items.Length; i++)
		{
			if (!Data.saveFile.currentGameSave.bannedItems.Contains(R.ls.runeItemPool.items[i].ItemId) && !Data.saveFile.currentGameSave.itemIDs.Contains(R.ls.runeItemPool.items[i].ItemId) && !Data.saveFile.currentGameSave.favoredItems.Contains(R.ls.runeItemPool.items[i].ItemId) && (!R.ls.runeItemPool.items[i].unlockable || Data.saveFile.unlockedItems.Contains(R.ls.runeItemPool.items[i].ItemId)))
			{
				list.Add(i);
			}
		}
		List<int> list2 = list.OrderBy((int x) => Random.value).ToList();
		configs = new List<ItemConfig>();
		int num2 = banPages.Length;
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			configs.Add(R.ls.runeItemPool.items[list2[num3]]);
			num++;
			if (num >= num2)
			{
				break;
			}
		}
		int count = configs.Count;
		for (int num4 = 0; num4 < count; num4++)
		{
			banPages[num4].SetConfig(configs[num4]);
		}
	}

	public override void MakeDeal()
	{
		if (dealCount < maxDeals)
		{
			dealCount++;
			StartCoroutine(WaitThenReveal());
		}
	}

	private IEnumerator WaitThenReveal()
	{
		yield return new WaitForSeconds(0.5f);
		if ((bool)anim)
		{
			anim.SetTrigger("reveal");
		}
		yield return new WaitForSeconds(0.5f);
		activatedObject.SetActive(value: true);
		SoundManager.PlaySound("UncoverBanPage");
		if (maxDeals > 1)
		{
			for (int i = 0; i < banPages.Length; i++)
			{
				if (i < dealCount)
				{
					banPages[i].gameObject.SetActive(value: true);
					if (banPages[i].stage <= 0)
					{
						banPages[i].Uncover();
					}
				}
				else
				{
					banPages[i].gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			for (int j = 0; j < banPages.Length; j++)
			{
				banPages[j].gameObject.SetActive(value: true);
				banPages[j].Uncover();
			}
		}
		yield return new WaitForSeconds(1f);
		if (dealCount < maxDeals && (bool)anim)
		{
			anim.SetTrigger("ask");
		}
	}
}
