public class OpponentHealth_Priest : OpponentHealth
{
	public float showItemDistance;

	private bool itemShown;

	private OpponentBehavior_Priest priestBehavior;

	public override void Setup(OpponentBehavior _behavior)
	{
		priestBehavior = _behavior as OpponentBehavior_Priest;
		ItemConfig itemConfig = R.ItemConfigByID(priestBehavior.itemID);
		hpTM.color = itemConfig.color;
		hpColor = hpTM.color;
		base.Setup(_behavior);
		itemShown = false;
	}

	public override void ExtraDamageEffect()
	{
		base.ExtraDamageEffect();
	}

	public override void RefreshHealthAmountDisplay()
	{
		base.RefreshHealthAmountDisplay();
		if (!itemShown && base.transform.position.z < showItemDistance)
		{
			itemShown = true;
			GetComponent<PriestItemDisplay>().ShowDescription();
		}
	}

	public override void ShowHealthTM()
	{
		base.ShowHealthTM();
		GetComponent<PriestItemDisplay>().ShowGem();
	}
}
