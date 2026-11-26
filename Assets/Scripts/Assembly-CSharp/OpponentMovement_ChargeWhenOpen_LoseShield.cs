using System.Collections;
using UnityEngine;

public class OpponentMovement_ChargeWhenOpen_LoseShield : OpponentMovement_ChargeWhenOpen
{
	[SerializeField]
	private float shieldLossDuration;

	[SerializeField]
	private float shieldLossMultiplier;

	private OpponentHealth_Shield shield;

	private bool startedCharging;

	public override void ExtraSetupEffect()
	{
		base.ExtraSetupEffect();
		shield = behavior.health as OpponentHealth_Shield;
		behavior.animation.anim.SetBool("charging", value: false);
		behavior.animation.anim.speed = 1f;
		behavior.animation.anim.SetBool("shield", value: true);
		startedCharging = false;
	}

	public override void MoveUpdate()
	{
		if (shield.currentShieldHP <= 0 && !startedCharging)
		{
			TryStartCharging();
		}
		bool flag = startedCharging;
		if (behavior.segmentID == MainManager.I.currentSegment || (Player.epiphanyT > 0f && (behavior.segmentID == 11 || behavior.segmentID == 22)) || MainManager.I.bossT > 0f)
		{
			flag = true;
		}
		charging = flag;
		if (flag && !startedCharging)
		{
			if (base.transform.position.z > chargeDistance && shield.currentShieldHP > 0)
			{
				charging = false;
			}
			if (charging && MainManager.I.bossT <= 0f && Player.epiphanyT <= 0f)
			{
				for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
				{
					if (OpponentsManager.I.activeOpponents[i].segmentID == behavior.segmentID && OpponentsManager.I.activeOpponents[i].pool.config.type != behavior.pool.config.type && !(OpponentsManager.I.activeOpponents[i].transform.position.z >= base.transform.position.z) && !(OpponentsManager.I.activeOpponents[i].transform.position.z < 2.85f) && Mathf.Abs(OpponentsManager.I.activeOpponents[i].transform.position.x - base.transform.position.x) > (float)behavior.pool.config.size / 2f * R.SpawnSlotSize() - 0.15f)
					{
						charging = false;
					}
				}
			}
		}
		if (MainManager.I.altarRaised)
		{
			charging = false;
		}
		if (charging)
		{
			TryStartCharging();
		}
		float num = (charging ? (1f + chargeMultiplierBonus) : 1f);
		if (oiled)
		{
			num *= 0.5f;
		}
		if (preachBonus > 0f)
		{
			num *= 1f + preachBonus;
		}
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * num);
		base.transform.localPosition += lastMove;
		if (charging)
		{
			ExtraChargeEffects();
		}
	}

	public override void ExtraChargeEffects()
	{
		TryStartCharging();
	}

	public void TryStartCharging()
	{
		if (!startedCharging)
		{
			startedCharging = true;
			shield.currentShieldHP = 0;
			shield.TryBreakShield();
			StartCoroutine(StartChargingCoroutine());
		}
	}

	private IEnumerator StartChargingCoroutine()
	{
		behavior.animation.anim.speed = 1f;
		float temp = chargeMultiplierBonus;
		chargeMultiplierBonus = shieldLossMultiplier;
		yield return new WaitForSeconds(shieldLossDuration);
		behavior.animation.anim.speed = 1.5f;
		behavior.animation.anim.SetBool("charging", value: true);
		chargeMultiplierBonus = temp;
	}
}
