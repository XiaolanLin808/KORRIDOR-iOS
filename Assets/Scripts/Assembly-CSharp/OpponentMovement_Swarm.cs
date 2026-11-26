using UnityEngine;

public class OpponentMovement_Swarm : OpponentMovement
{
	private float t;

	[SerializeField]
	private float minInterval;

	[SerializeField]
	private float maxInterval;

	private void Start()
	{
		t = Random.Range(minInterval, maxInterval);
	}

	public override void MoveUpdate()
	{
		base.MoveUpdate();
		if (base.transform.position.z < 50f)
		{
			SwarmUpdate();
		}
	}

	private void SwarmUpdate()
	{
		t -= Time.deltaTime;
		if (t <= 0f)
		{
			t += Random.Range(minInterval, maxInterval);
			RandomDash();
		}
	}

	private void RandomDash()
	{
		int num = OpponentsManager.I.NearestSwarmDashSlot(behavior.segmentID, behavior.slotID, behavior.incrementID);
		float num2 = R.SpawnSlotXPos(num);
		if (num2 != 0f && !behavior.movement.dashing)
		{
			LateralDash(num2);
			behavior.slotID = num;
		}
	}
}
