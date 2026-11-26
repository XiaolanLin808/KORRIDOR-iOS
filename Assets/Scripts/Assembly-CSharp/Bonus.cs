using System;

[Serializable]
public class Bonus
{
	public BonusType type;

	public float amount;

	public Bonus(BonusType _type, float _amount)
	{
		type = _type;
		amount = _amount;
	}

	public Bonus(Bonus toCopy)
	{
		type = toCopy.type;
		amount = toCopy.amount;
	}

	public override bool Equals(object obj)
	{
		if (((Bonus)obj).type == type)
		{
			return ((Bonus)obj).amount == amount;
		}
		return false;
	}
}
