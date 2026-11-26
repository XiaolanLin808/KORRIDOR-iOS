using UnityEngine;

public class OpponentMovement_FireCharge : OpponentMovement_ChargeWhenOpen
{
	private float fireT;

	private void OnEnable()
	{
		fireT = 0.175f;
	}

	public override void ExtraChargeEffects()
	{
		fireT -= Time.deltaTime;
		if (fireT <= 0f)
		{
			fireT += 0.35f;
			FXManager.PlayFX("FireGround_Small", base.transform.position);
		}
	}
}
