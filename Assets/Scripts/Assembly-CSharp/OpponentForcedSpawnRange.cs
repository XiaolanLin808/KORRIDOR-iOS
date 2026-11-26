using System;
using UnityEngine;

[Serializable]
public class OpponentForcedSpawnRange
{
	public Vector2Int range;

	public bool slot0;

	public bool slot1;

	public bool slot2;

	public bool slot3;

	public bool slot4;

	public bool slot5;

	public int amount;

	public OpponentForcedSpawnRange(OpponentForcedSpawnRange copied)
	{
		range = new Vector2Int(copied.range.x, copied.range.y);
		slot0 = copied.slot0;
		slot0 = copied.slot1;
		slot0 = copied.slot2;
		slot0 = copied.slot3;
		slot0 = copied.slot4;
		slot0 = copied.slot5;
		amount = copied.amount;
	}
}
