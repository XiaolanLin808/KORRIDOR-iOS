using UnityEngine;

public class OpponentMovement_Flee : OpponentMovement
{
	private float t;

	private float mult;

	[SerializeField]
	private float dashSpeed;

	public override void MoveUpdate()
	{
		base.MoveUpdate();
		if (base.transform.position.z < 25f && base.transform.position.z > 2f)
		{
			FleeUpdate();
		}
	}

	private void FleeUpdate()
	{
		if (!behavior.movement.dashing)
		{
			mult = 1.2f - 1f * ((25f - base.transform.position.z) * 0.04f);
			t -= Time.deltaTime;
			if (behavior.slotID == PlayerMovement.I.CurrentSlot() && t <= 0f)
			{
				t += mult;
				TryFlee();
			}
		}
	}

	private void TryFlee()
	{
		int num = OpponentsManager.I.BestFleeAdjacentSlot(behavior.segmentID, behavior.slotID, behavior.incrementID, base.transform.position.z);
		float num2 = R.SpawnSlotXPos(num);
		if (num2 != 0f)
		{
			LateralDash(num2, dashSpeed * mult);
			behavior.slotID = num;
		}
	}
}
