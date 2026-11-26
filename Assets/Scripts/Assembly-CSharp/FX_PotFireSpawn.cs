using UnityEngine;

public class FX_PotFireSpawn : FX
{
	[SerializeField]
	private Transform parent;

	[SerializeField]
	private AnimationCurve yPositionCurve;

	public Vector3 target;

	public Vector3 spawnPos;

	private bool hasSpawned;

	public PotSpawn spawned;

	public OpponentConfig impConfig;

	public int segmentID;

	public int incrementID;

	public int slotID;

	public override void Play()
	{
		base.Play();
		parent.transform.localPosition = Vector3.zero;
		hasSpawned = false;
	}

	public override void UpdateFX()
	{
		float num = 1f - count / duration;
		Vector3 vector = Vector3.Lerp(base.transform.localPosition, target, num);
		parent.transform.localPosition = new Vector3(vector.x, yPositionCurve.Evaluate(num), vector.z);
		base.UpdateFX();
		if (count <= 0f && !hasSpawned)
		{
			hasSpawned = true;
			if (spawnPos.x < -3.4f)
			{
				spawnPos.x = -3.4f;
			}
			else if (spawnPos.x > 3.4f)
			{
				spawnPos.x = 3.4f;
			}
			switch (spawned)
			{
			case PotSpawn.gem:
			{
				GameObject obj = Object.Instantiate(R.gs.priestGem);
				string itemID = R.RandomItemIDsFromPool(R.ls.gemItemPool, 1)[0];
				obj.GetComponent<PriestGem>().Setup(itemID);
				obj.transform.position = spawnPos;
				FXManager.PlayFX("PotSpawn", spawnPos);
				break;
			}
			case PotSpawn.fire:
				FXManager.PlayFX("PotFire", spawnPos);
				break;
			case PotSpawn.imp:
				OpponentsManager.I.SpawnOpponentDirectly(impConfig, spawnPos.x, spawnPos.z, segmentID, 0f, incrementID, slotID, insert: true);
				FXManager.PlayFX("PotSpawn", spawnPos);
				break;
			case PotSpawn.markImp:
				OpponentsManager.I.SpawnOpponentDirectly(impConfig, spawnPos.x, spawnPos.z, segmentID, 0f, incrementID, slotID, insert: true);
				FXManager.PlayFX("PotSpawn", spawnPos);
				break;
			}
		}
	}
}
