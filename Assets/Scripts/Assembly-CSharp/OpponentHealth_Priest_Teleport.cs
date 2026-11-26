using UnityEngine;

public class OpponentHealth_Priest_Teleport : OpponentHealth_Priest
{
	public float threshold;

	private float count;

	public float minDistance;

	public float chargeDistance;

	[SerializeField]
	private OpponentConfig spawnedImpConfig;

	private void Start()
	{
		count = 0f;
	}

	public override float TakeDamage(float amount, bool contact)
	{
		float num = base.TakeDamage(amount, contact);
		count += num;
		return num;
	}

	public override void ExtraDamageEffect()
	{
		base.ExtraDamageEffect();
		if (count >= maxHp * threshold && base.transform.position.z > minDistance)
		{
			Teleport();
			count -= maxHp * threshold;
		}
	}

	private void Teleport()
	{
		FXManager.PlayFX("PriestTeleport", base.transform.position);
		OpponentsManager.I.SpawnTeleportImps(behavior.incrementID, behavior.slotID, behavior.segmentID, base.transform.position.z, spawnedImpConfig);
		SoundManager.PlaySound("Priest_Teleport");
		int num = Random.Range(0, R.ls.opponentSlotsAmount);
		float x = R.SpawnSlotXPos(num);
		while (num == behavior.slotID || num == behavior.slotID - 1 || num == behavior.slotID + 1)
		{
			num = Random.Range(0, R.ls.opponentSlotsAmount);
			x = R.SpawnSlotXPos(num);
		}
		base.transform.position = new Vector3(x, base.transform.position.y, base.transform.position.z);
		behavior.slotID = num;
	}
}
