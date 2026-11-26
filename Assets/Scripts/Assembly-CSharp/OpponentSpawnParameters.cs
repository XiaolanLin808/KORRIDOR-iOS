using System;
using UnityEngine;

[Serializable]
public class OpponentSpawnParameters
{
	public OpponentConfig opponent;

	public Vector2 amounts;

	public OpponentForcedSpawnRange[] forcedSpawnRanges;

	public OpponentSpawnParameters(OpponentSpawnParameters copied)
	{
		opponent = copied.opponent;
		amounts = new Vector2(copied.amounts.x, copied.amounts.y);
		forcedSpawnRanges = new OpponentForcedSpawnRange[copied.forcedSpawnRanges.Length];
		for (int i = 0; i < forcedSpawnRanges.Length; i++)
		{
			forcedSpawnRanges[i] = new OpponentForcedSpawnRange(copied.forcedSpawnRanges[i]);
		}
	}

	public bool SpawnsByCurve()
	{
		if (!(amounts.x > 0f))
		{
			return amounts.y > 0f;
		}
		return true;
	}
}
