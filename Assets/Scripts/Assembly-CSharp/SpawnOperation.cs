using System;
using UnityEngine;

[Serializable]
public class SpawnOperation
{
	public OpponentConfig config;

	public Vector3 pos;

	public int segmentID;

	public int slot;

	public int increment;

	public float movement;

	public bool insert;

	public SpawnOperation(OpponentConfig _config, Vector3 _pos, int _segmentID, int _slot, int _increment, bool _insert)
	{
		config = _config;
		pos = _pos;
		segmentID = _segmentID;
		slot = _slot;
		increment = _increment;
		movement = 0f;
		insert = _insert;
	}

	public bool SpawnUpdate()
	{
		float num = MainManager.I.ScrollSpeed();
		if ((segmentID == 11 || segmentID == 22) && Player.epiphanyT > 0f)
		{
			num *= 1f + R.CurrentLevelConfig().epiphanyChargeMultiplier;
		}
		movement += num;
		if (pos.z - movement < 60f)
		{
			return true;
		}
		return false;
	}
}
