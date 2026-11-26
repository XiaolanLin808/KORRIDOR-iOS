using UnityEngine;

public class OpponentBehavior_Priest : OpponentBehavior
{
	public string itemID;

	[SerializeField]
	private PriestItemDisplay itemDisplay;

	public bool provokesImpCharge;

	[SerializeField]
	private float effectDistance;

	[SerializeField]
	private float effectDelay;

	[SerializeField]
	private float effectMinDistance;

	[SerializeField]
	private PriestEffect effect;

	[SerializeField]
	private GameObject explosionAura;

	private float effectT;

	public override void Setup()
	{
		bool flag = false;
		itemID = R.RandomItemIDsFromPool(R.ls.gemItemPool, 1)[0];
		for (int i = 0; i < 5; i++)
		{
			flag = true;
			for (int j = 0; j < OpponentsManager.I.activeOpponents.Count; j++)
			{
				if (OpponentsManager.I.activeOpponents[j].segmentID == segmentID && OpponentsManager.I.activeOpponents[j] is OpponentBehavior_Priest)
				{
					OpponentBehavior_Priest opponentBehavior_Priest = OpponentsManager.I.activeOpponents[j] as OpponentBehavior_Priest;
					if (itemID == opponentBehavior_Priest.itemID)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
			itemID = R.RandomItemIDsFromPool(R.ls.gemItemPool, 1)[0];
		}
		if (effect != null)
		{
			effect.behavior = this;
			effect.Setup();
		}
		base.Setup();
		itemDisplay.Hide();
		itemDisplay.twoGems = DoubleGem();
		itemDisplay.RefreshDisplay(itemID);
		explosionAura.SetActive(Player.PriestsExplode());
	}

	public override void Die()
	{
		if (provokesImpCharge)
		{
			OpponentsManager.I.ChargeAllImpsInSegment(segmentID);
		}
		if (effect != null)
		{
			effect.OnDeath();
		}
		base.Die();
	}

	public override void BehaviorUpdate()
	{
		base.BehaviorUpdate();
		if (!(effect == null) && !(base.transform.position.z > effectDistance) && !(base.transform.position.z < effectMinDistance) && segmentID == MainManager.I.currentSegment)
		{
			effect.UpdateEffect();
			effectT -= Time.deltaTime;
			if (effectT <= 0f)
			{
				effectT += effectDelay;
				effect.Trigger();
			}
		}
	}

	private bool DoubleGem()
	{
		if (!Player.PriestsDropTwoGems() && (!Player.PriestsDrop2Gems_Damage() || !(itemID == "gem_damage")) && (!Player.PriestsDrop2Gems_Reload() || !(itemID == "gem_reload")) && (!Player.PriestsDrop2Gems_Regen() || !(itemID == "gem_regen")) && (!Player.PriestsDrop2Gems_Armor() || !(itemID == "gem_armor")))
		{
			if (Player.PriestsDrop2Gems_Holy())
			{
				return itemID == "gem_holy";
			}
			return false;
		}
		return true;
	}

	public override GameObject SpawnObjectOnDeath()
	{
		GameObject gameObject = base.SpawnObjectOnDeath();
		gameObject.GetComponent<PriestGem>().Setup(itemID);
		if (DoubleGem())
		{
			gameObject = base.SpawnObjectOnDeath();
			gameObject.GetComponent<PriestGem>().Setup(itemID);
			gameObject.transform.position += new Vector3(0f, 0f, 1.5f);
		}
		return gameObject;
	}
}
