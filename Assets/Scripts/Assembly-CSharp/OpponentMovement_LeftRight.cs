using UnityEngine;

public class OpponentMovement_LeftRight : OpponentMovement
{
	[SerializeField]
	private float lateralSpeed;

	public bool goingLeft;

	private float leftLimit;

	private float rightLimit;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		leftLimit = R.SpawnSlotXPos(0) + (float)behavior.pool.config.size * 0.5f * R.SpawnSlotSize();
		rightLimit = R.SpawnSlotXPos(R.ls.opponentSlotsAmount - 1) - (float)behavior.pool.config.size * 0.5f * R.SpawnSlotSize();
	}

	public override void MoveUpdate()
	{
		base.MoveUpdate();
		Vector3 position = base.transform.position;
		float num = lateralSpeed * Time.deltaTime;
		position.x += (goingLeft ? (0f - num) : num);
		base.transform.position = position;
		if (base.transform.position.x < leftLimit)
		{
			goingLeft = false;
		}
		else if (base.transform.position.x > rightLimit)
		{
			goingLeft = true;
		}
	}
}
