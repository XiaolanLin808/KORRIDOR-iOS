using UnityEngine;

public class OpponentMovement_Boss : OpponentMovement
{
	public bool bossStop;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		bossStop = true;
	}

	public override void MoveUpdate()
	{
		if (MainManager.I.currentBoss == null)
		{
			lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * R.gs.corridorScrollSpeedMultiplier);
			if (behavior.pool.config.opponentName == "The Gatekeeper")
			{
				lastMove.z = 0f - MainManager.I.ScrollSpeed();
			}
			base.transform.localPosition += lastMove;
		}
		else
		{
			lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * R.gs.corridorScrollSpeedMultiplier * 2f);
			base.transform.localPosition += lastMove;
		}
		if (bossStop && base.transform.position.z - PlayerMovement.I.transform.position.z <= R.ls.bossFightDistance)
		{
			bossStop = false;
			MainManager.I.StartBoss(behavior);
		}
	}
}
