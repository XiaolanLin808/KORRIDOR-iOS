using UnityEngine;

[CreateAssetMenu(fileName = "OpponentConfig_", menuName = "Configs/Opponent", order = 2)]
public class OpponentConfig : ScriptableObject
{
	public string opponentName;

	public GameObject prefab;

	public int poolingAmount;

	public int[] baseHpPerStage;

	public int hpPerSegment;

	public int hpPerSegmentPerStage;

	public float moneyGiven;

	public int size;

	public int lockedVerticalIncrements;

	public bool locksInFront;

	public bool locksInBack;

	public bool locksAllSlotsOnLine;

	public bool alwaysDisplayHP;

	public OpponentType type;

	public bool doNotDance;

	public string deathSound;

	public float deathDuration;

	public GameObject objectSpawnedOnDeath;

	public string[] extraDeathFXNames;

	public Color bloodColor;

	public uint splatTextureIndex;

	public uint gibbletMeshIndex;

	public Vector2 gibbletAmountRange = new Vector2(4f, 10f);

	public bool spawnBloodSplat = true;
}
