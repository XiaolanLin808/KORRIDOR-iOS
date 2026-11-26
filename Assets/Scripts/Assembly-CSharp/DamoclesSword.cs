using System.Collections;
using TMPro;
using UnityEngine;

public class DamoclesSword : MonoBehaviour
{
	public OpponentBehavior currentOpponent;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private TextMeshPro tm_damage;

	private float stacked;

	public bool struck;

	public void SetOpponent(OpponentBehavior opponent)
	{
		StopAllCoroutines();
		parent.SetActive(value: true);
		currentOpponent = opponent;
		stacked = 0f;
		animator.SetBool("active", value: true);
		tm_damage.text = "0";
		struck = false;
	}

	public void RemoveOpponent()
	{
		currentOpponent = null;
	}

	public bool Ready()
	{
		if (stacked >= TargetHP())
		{
			return !struck;
		}
		return false;
	}

	private float TargetHP()
	{
		if (currentOpponent == null)
		{
			return 0f;
		}
		if (Player.DamoclesKills())
		{
			return currentOpponent.health.hp;
		}
		return currentOpponent.health.hp - Player.Armor();
	}

	public void StackDamage(float damage)
	{
		stacked += Mathf.CeilToInt(damage);
		Analytics.CheckDamoclesAccumulation(stacked);
		if (Ready())
		{
			stacked = TargetHP();
		}
		tm_damage.text = stacked.ToString();
	}

	public void Strike()
	{
		if (!struck && !(stacked <= 0f) && !(currentOpponent == null))
		{
			struck = true;
			StartCoroutine(StrikeCoroutine());
		}
	}

	private IEnumerator StrikeCoroutine()
	{
		animator.SetTrigger("strike");
		animator.SetBool("active", value: false);
		yield return new WaitForSeconds(0.15f);
		if (currentOpponent == null)
		{
			parent.SetActive(value: false);
			yield break;
		}
		SoundManager.PlaySound("Impact_Damocles");
		currentOpponent.HandleNonBulletDamage(DamageType.damocles, stacked);
		yield return new WaitForSeconds(0.15f);
		RemoveOpponent();
	}
}
