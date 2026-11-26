using System.Collections.Generic;
using UnityEngine;

public class ShadowMeleeDamage : MonoBehaviour
{
	private List<OpponentBehavior> struckOpponents = new List<OpponentBehavior>();

	private void OnTriggerEnter(Collider other)
	{
		if (!Player.ShadowHasArmor())
		{
			return;
		}
		if (other.tag == "Opponent")
		{
			OpponentBehavior component = other.GetComponent<OpponentBehavior>();
			if (struckOpponents.Contains(component))
			{
				return;
			}
			component.HandleNonBulletDamage(DamageType.melee, Player.Armor());
			struckOpponents.Add(component);
		}
		for (int num = struckOpponents.Count - 1; num >= 0; num--)
		{
			if (struckOpponents[num].dead && !struckOpponents[num].deathSequencePlaying)
			{
				struckOpponents.RemoveAt(num);
			}
		}
	}
}
