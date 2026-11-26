using System;
using UnityEngine;

[Serializable]
public struct BossSpawnPattern
{
	public bool spawnsObject;

	public GameObject spawnedObject;

	public bool playsFX;

	public string fxName;

	public string spawnFXName;

	public BossAbility bossAbility;

	public OpponentConfig opponentConfig;

	public int[] slots;

	public float delayBetweenSlots;

	public int launchAmount;

	public float delayBetweenLaunchOnSameSlot;

	public float zOffset;

	public float delayBeforeNextWave;

	public bool animate;
}
