using UnityEngine;

public class PriestEffect_Summon : PriestEffect
{
	[SerializeField]
	private OpponentConfig spawnedImpConfig;

	public override void Trigger()
	{
		base.Trigger();
		OpponentsManager.I.TrySpawnOpponentInFrontOfSlot(behavior.incrementID, behavior.slotID, behavior.segmentID, base.transform.position.z, spawnedImpConfig);
	}
}
