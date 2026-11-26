public class OpponentHealth_DashToMonk : OpponentHealth
{
	public override void ExtraDamageEffect()
	{
		base.ExtraDamageEffect();
		DashToMonk();
	}

	public bool CanDash()
	{
		return OpponentsManager.I.NearestSerfDashSlot(behavior.segmentID, behavior.slotID, behavior.incrementID) != behavior.slotID;
	}

	public void DashToMonk()
	{
		if (MainManager.I.gameState == GameState.play)
		{
			int num = OpponentsManager.I.NearestSerfDashSlot(behavior.segmentID, behavior.slotID, behavior.incrementID);
			float num2 = R.SpawnSlotXPos(num);
			if (num2 != 0f && !behavior.movement.dashing)
			{
				behavior.movement.LateralDash(num2);
				behavior.slotID = num;
			}
		}
	}
}
