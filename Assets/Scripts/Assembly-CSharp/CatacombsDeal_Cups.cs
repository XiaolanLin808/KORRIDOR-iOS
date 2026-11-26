using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class CatacombsDeal_Cups : CatacombsDeal
{
	[SerializeField]
	private CatacombsCup[] cups;

	public bool waiting;

	[SerializeField]
	private Animator anim;

	[SerializeField]
	private GameObject parent;

	private Tween cupTween1;

	private Tween cupTween2;

	public override void Setup()
	{
		base.Setup();
		for (int i = 0; i < cups.Length; i++)
		{
			cups[i].cupsDeals = this;
			cups[i].Hide();
		}
		anim.gameObject.SetActive(value: false);
	}

	private IEnumerator CupCoroutine()
	{
		anim.SetTrigger("reveal");
		List<int> list = new List<int>();
		for (int i = 0; i < cups.Length; i++)
		{
			int item = Random.Range(0, R.ls.gemItemPool.items.Length);
			while (list.Contains(item))
			{
				item = Random.Range(0, R.ls.gemItemPool.items.Length);
			}
			list.Add(item);
		}
		for (int j = 0; j < cups.Length; j++)
		{
			cups[j].SetGems(list[j]);
		}
		yield return new WaitForSeconds(0.1f);
		for (int k = 0; k < cups.Length; k++)
		{
			cups[k].Show();
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(1.8f);
		anim.SetTrigger("close");
		for (int l = 0; l < cups.Length; l++)
		{
			cups[l].Hide();
		}
		yield return new WaitForSeconds(0.2f);
		for (int k = 0; k < 10; k++)
		{
			Swap(0.4f);
			SoundManager.PlaySound("SwapCups");
			anim.SetTrigger("shuffle");
			yield return new WaitForSeconds(0.8f - 0.04f * (float)k);
		}
		anim.SetTrigger("reveal");
		waiting = true;
	}

	public void CollectCup(CatacombsCup cup)
	{
		if (waiting)
		{
			waiting = false;
			StartCoroutine(CollectCoroutine(cup));
		}
	}

	private IEnumerator CollectCoroutine(CatacombsCup collected)
	{
		for (int i = 0; i < cups.Length; i++)
		{
			if (!(cups[i] == collected))
			{
				cups[i].gameObject.SetActive(value: false);
			}
		}
		collected.Show();
		yield return new WaitForSeconds(0.3f);
		PlayerDisplay.I.CatacombsGemFeedback(collected.currentGemID, 5);
		for (int j = 0; j < collected.gemDisplays.Length; j++)
		{
			collected.gemDisplays[j].gameObject.SetActive(value: false);
			Player.GetItem(R.ls.gemItemPool.items[collected.currentGemID].ItemId);
			yield return new WaitForSeconds(0.05f);
		}
		collected.gameObject.SetActive(value: false);
		yield return new WaitForSeconds(0.5f);
		FXManager.PlayFX("CupDealerTeleport", base.transform.position);
		SoundManager.PlaySoundAtPosition("Priest_Summon", base.transform.position);
		SoundManager.PlaySoundAtPosition("CupDealerLaugh", base.transform.position);
		parent.SetActive(value: false);
	}

	public override void MakeDeal()
	{
		StartCoroutine(CupCoroutine());
		Analytics.MakingDeal();
	}

	private void Swap(float duration)
	{
		cupTween1.Kill();
		cupTween2.Kill();
		int num = Random.Range(0, cups.Length);
		int num2 = Random.Range(0, cups.Length);
		while (num == num2)
		{
			num2 = Random.Range(0, cups.Length);
		}
		Vector3 position = cups[num].transform.position;
		Vector3 position2 = cups[num2].transform.position;
		cupTween1 = cups[num].transform.DOMove(position2, duration);
		cupTween2 = cups[num2].transform.DOMove(position, duration);
	}

	public override void Deploy()
	{
		base.Deploy();
		anim.gameObject.SetActive(value: true);
		FXManager.PlayFX("PriestSummon", anim.transform.position);
		SoundManager.PlaySoundAtPosition("Priest_Summon", anim.transform.position);
	}
}
