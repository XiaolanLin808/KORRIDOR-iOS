using UnityEngine;

public class OpponentMovement_WithCorridor : OpponentMovement
{
	[SerializeField]
	private float zSize;

	[SerializeField]
	private float effectSize;

	[SerializeField]
	private float speed;

	public override void MoveUpdate()
	{
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * R.gs.corridorScrollSpeedMultiplier * speed);
		base.transform.localPosition += lastMove;
		for (int i = 0; i < OpponentsManager.I.validOpponentsForBullets.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[i];
			if (!(opponentBehavior == behavior) && opponentBehavior.pool.config.type != OpponentType.boss && !behavior.movement.dashing && !(opponentBehavior.transform.position.z > base.transform.position.z + zSize) && !(opponentBehavior.transform.position.z < base.transform.position.z + zSize - effectSize) && (opponentBehavior.slotID == behavior.slotID || opponentBehavior.slotID == behavior.slotID + 1))
			{
				bool flag = opponentBehavior.slotID == behavior.slotID;
				if (behavior.slotID == 0)
				{
					flag = false;
				}
				if (behavior.slotID >= 4)
				{
					flag = true;
				}
				int num = (flag ? (behavior.slotID - opponentBehavior.CurrentSize()) : (behavior.slotID + 2));
				if (num < 0)
				{
					num = 0;
				}
				else if (num > 5)
				{
					num = 5;
				}
				if (num > 4 && opponentBehavior.CurrentSize() > 1)
				{
					num = 4;
				}
				opponentBehavior.slotID = num;
				float num2 = R.SpawnSlotXPos(num);
				if (opponentBehavior.CurrentSize() > 1)
				{
					num2 += R.SpawnSlotSize() / 2f;
				}
				opponentBehavior.movement.LateralDash(num2);
			}
		}
	}
}
