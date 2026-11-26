using UnityEngine;

public class OpponentHealth_MaxDamage : OpponentHealth
{
	[SerializeField]
	private float maxDamage;

	public override float TakeDamage(float amount, bool contact)
	{
		if (hp <= 0f)
		{
			return 0f;
		}
		if (amount <= 0f)
		{
			return amount;
		}
		if (contact)
		{
			hp -= amount;
			return amount;
		}
		float num = amount;
		if (amount > maxDamage)
		{
			num = maxDamage;
		}
		hp -= num;
		return num;
	}
}
