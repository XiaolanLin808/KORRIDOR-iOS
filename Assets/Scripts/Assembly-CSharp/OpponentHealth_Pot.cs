using System;
using System.Collections.Generic;
using UnityEngine;

public class OpponentHealth_Pot : OpponentHealth
{
	public List<PotSpawn> toSpawn;

	public List<int> spawnAngles;

	[SerializeField]
	private float spawnPercent;

	[SerializeField]
	private int amountSpawned;

	[SerializeField]
	private OpponentConfig impConfig;

	[SerializeField]
	private OpponentConfig markImpConfig;

	[SerializeField]
	private GameObject gemTemplate;

	[SerializeField]
	private float size;

	[SerializeField]
	private Shaker bodyShaker;

	[SerializeField]
	private ParticleSystem burstPS;

	private float count;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		toSpawn = new List<PotSpawn>();
		spawnAngles = new List<int>();
		int num = Mathf.RoundToInt(1f / spawnPercent) * amountSpawned;
		for (int i = 0; i < num; i++)
		{
			if (i % 2 == 0)
			{
				toSpawn.Add(PotSpawn.fire);
			}
			else
			{
				toSpawn.Add((PotSpawn)UnityEngine.Random.Range(0, 3));
			}
			int item = UnityEngine.Random.Range(0, num + 1);
			while (spawnAngles.Contains(item))
			{
				item = UnityEngine.Random.Range(0, num + 1);
			}
			spawnAngles.Add(item);
		}
	}

	public override float TakeDamage(float _amount, bool _contact)
	{
		if (hp <= 0f)
		{
			return 0f;
		}
		if (_amount <= 0f)
		{
			return _amount;
		}
		hp -= _amount;
		count += _amount;
		if (count > maxHp * spawnPercent * (float)toSpawn.Count)
		{
			count = maxHp * spawnPercent * (float)toSpawn.Count;
		}
		while (count > maxHp * spawnPercent && toSpawn.Count > 0)
		{
			for (int i = 0; i < amountSpawned; i++)
			{
				Spawn(toSpawn[0], spawnAngles[0]);
				toSpawn.RemoveAt(0);
				spawnAngles.RemoveAt(0);
				bodyShaker.Shake(0.2f, 0.05f);
				if (burstPS != null)
				{
					burstPS.Play();
				}
			}
			count -= maxHp * spawnPercent;
		}
		return _amount;
	}

	private void Spawn(PotSpawn spawned, int angle)
	{
		Vector3 positionFromAngle = GetPositionFromAngle(30 * angle, size);
		if (positionFromAngle.x < -3.4f)
		{
			positionFromAngle.x = -3.4f;
		}
		else if (positionFromAngle.x > 3.4f)
		{
			positionFromAngle.x = 3.4f;
		}
		FX_PotFireSpawn obj = FXManager.PlayFX("PotFireSpawn", base.transform.position) as FX_PotFireSpawn;
		obj.target = positionFromAngle;
		obj.spawnPos = positionFromAngle + base.transform.position;
		obj.spawned = spawned;
		obj.incrementID = behavior.incrementID;
		obj.slotID = behavior.slotID;
		obj.segmentID = behavior.segmentID;
		obj.impConfig = ((spawned == PotSpawn.markImp) ? markImpConfig : impConfig);
	}

	public Vector3 GetPositionFromAngle(float angle, float distance)
	{
		float f = angle * (MathF.PI / 180f);
		return new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f)) * distance;
	}
}
