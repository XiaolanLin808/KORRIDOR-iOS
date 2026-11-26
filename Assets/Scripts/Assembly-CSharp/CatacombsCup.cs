using UnityEngine;

public class CatacombsCup : MonoBehaviour
{
	private Animator anim;

	public DiegeticItemDisplay[] gemDisplays;

	public int currentGemID;

	[HideInInspector]
	public CatacombsDeal_Cups cupsDeals;

	private void Awake()
	{
		anim = GetComponent<Animator>();
	}

	public void SetGems(int id)
	{
		currentGemID = id;
		for (int i = 0; i < gemDisplays.Length; i++)
		{
			gemDisplays[i].Display(R.ls.gemItemPool.items[currentGemID]);
		}
	}

	public void Click()
	{
		if (cupsDeals.waiting)
		{
			cupsDeals.CollectCup(this);
		}
	}

	public void Show()
	{
		anim.SetBool("hidden", value: false);
	}

	public void Hide()
	{
		anim.SetBool("hidden", value: true);
	}
}
