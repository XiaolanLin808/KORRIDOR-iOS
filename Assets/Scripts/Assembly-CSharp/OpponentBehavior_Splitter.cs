using UnityEngine;

public class OpponentBehavior_Splitter : OpponentBehavior
{
	[SerializeField]
	private OpponentConfig spawnedOpponent;

	public override void Die()
	{
		if (base.transform.position.z > 4f)
		{
			OpponentsManager.I.SpawnOpponent(spawnedOpponent, base.transform.position.x, base.transform.position.z, segmentID, 0f, incrementID, slotID, insert: true);
		}
		base.Die();
	}
}
