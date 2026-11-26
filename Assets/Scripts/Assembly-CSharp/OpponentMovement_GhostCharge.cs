using UnityEngine;

public class OpponentMovement_GhostCharge : OpponentMovement_ChargeWhenOpen
{
	[SerializeField]
	private OpponentConfig ghostConfig;

	private bool threwGhost;

	public override void ExtraChargeEffects()
	{
		if (!threwGhost)
		{
			behavior.animation.Summon();
			threwGhost = true;
			OpponentsManager.I.SpawnOpponent(ghostConfig, base.transform.position.x, base.transform.position.z, behavior.segmentID, 0f, behavior.incrementID, behavior.slotID, insert: true);
		}
	}

	public override void ExtraSetupEffect()
	{
		base.ExtraSetupEffect();
		threwGhost = false;
	}
}
