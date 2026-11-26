using UnityEngine;

public class OpponentMovement_ChargeWhenOpen : OpponentMovement
{
	private bool chargedOnce;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		chargedOnce = true;
		ExtraSetupEffect();
	}

	public virtual void ExtraSetupEffect()
	{
	}

	public override void MoveUpdate()
	{
		bool flag = behavior.segmentID == MainManager.I.currentSegment || (Player.epiphanyT > 0f && (behavior.segmentID == 11 || behavior.segmentID == 22)) || MainManager.I.bossT > 0f;
		if (base.transform.position.z > chargeDistance)
		{
			flag = false;
		}
		charging = flag;
		if (flag && MainManager.I.bossT <= 0f && Player.epiphanyT <= 0f)
		{
			for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
			{
				if (OpponentsManager.I.activeOpponents[i].segmentID == behavior.segmentID && !(OpponentsManager.I.activeOpponents[i].pool.config.name == behavior.pool.config.name) && !(OpponentsManager.I.activeOpponents[i].transform.position.z >= base.transform.position.z) && !(OpponentsManager.I.activeOpponents[i].transform.position.z < 2.85f) && !(Mathf.Abs(OpponentsManager.I.activeOpponents[i].transform.position.x - base.transform.position.x) > (float)behavior.pool.config.size / 2f * R.SpawnSlotSize() - 0.15f))
				{
					charging = false;
				}
			}
		}
		if (!chargedOnce && charging && base.transform.position.z < 2.85f)
		{
			charging = false;
		}
		float num = (charging ? (1f + chargeMultiplierBonus) : 1f);
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * num);
		base.transform.localPosition += lastMove;
		if (charging)
		{
			chargedOnce = true;
			ExtraChargeEffects();
		}
		if (chargeAnimation && !chargeAnim && charging)
		{
			chargeAnim = true;
			behavior.animation.ChargeAnimation();
		}
		else if (chargeAnimation && chargeAnim && !charging)
		{
			chargeAnim = false;
			behavior.animation.StopChargeAnimation();
		}
	}

	public virtual void ExtraChargeEffects()
	{
	}
}
