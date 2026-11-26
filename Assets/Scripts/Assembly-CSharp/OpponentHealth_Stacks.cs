using System.Collections;
using UnityEngine;

public class OpponentHealth_Stacks : OpponentHealth
{
	[SerializeField]
	private GameObject[] stacks;

	[SerializeField]
	private Animator[] knockOffAnimators;

	[SerializeField]
	private float animDuration;

	private bool[] knocked;

	[SerializeField]
	private Animator[] extraAnimators;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		for (int i = 0; i < knockOffAnimators.Length; i++)
		{
			knockOffAnimators[i].ResetTrigger("knockOff");
		}
		for (int j = 0; j < 3; j++)
		{
			stacks[j].SetActive(value: true);
		}
		behavior.movement.chargeMultiplierBonus = 0f;
		knocked = new bool[knockOffAnimators.Length];
	}

	public override float TakeDamage(float _amount, bool _contact)
	{
		if (_contact && _amount >= hp)
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.abominationsInMelee);
		}
		return base.TakeDamage(_amount, _contact);
	}

	public override void ExtraDamageEffect()
	{
		base.ExtraDamageEffect();
		behavior.movement.chargeDistance = 200f;
		if (displayedHP < maxHp - maxHp / 3f && !knocked[1] && stacks[2] != null && stacks[2].activeInHierarchy)
		{
			StartCoroutine(KnockOffCoroutine(stacks[2], knockOffAnimators[1]));
			behavior.movement.chargeMultiplierBonus = 1.33f;
			knocked[1] = true;
			BloodsplatManager.RequestSplat(base.transform.position + new Vector3(0f, 2.5f, 0f), behavior.pool.config);
		}
		if (displayedHP < maxHp - maxHp / 1.5f && !knocked[0] && stacks[1] != null && stacks[1].activeInHierarchy)
		{
			StartCoroutine(KnockOffCoroutine(stacks[1], knockOffAnimators[0]));
			behavior.movement.chargeMultiplierBonus = 2.66f;
			knocked[0] = true;
			BloodsplatManager.RequestSplat(base.transform.position + new Vector3(0f, 1.8f, 0f), behavior.pool.config);
		}
	}

	private IEnumerator KnockOffCoroutine(GameObject stack, Animator anim)
	{
		SoundManager.PlaySoundAtPosition("AbominationFall", base.transform.position);
		anim.SetTrigger("knockOff");
		yield return new WaitForSeconds(animDuration);
		stack.SetActive(value: false);
	}
}
