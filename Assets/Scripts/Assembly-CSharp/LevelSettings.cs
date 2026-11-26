using UnityEngine;

[CreateAssetMenu(fileName = "LevelSettings", menuName = "Settings/Level", order = 1)]
public class LevelSettings : ScriptableObject
{
	public LevelConfig tutorialLevel;

	public LevelConfig[] levels;

	public SegmentSpawnParameters[] altLevel0SegmentSpawnParameters;

	public BossPatternConfig finalBossSecondPhasePatterns;

	[Header("Segments")]
	public int segmentGenerationAmount;

	public float firstSegmentAddedDistance;

	public float firstSegmentAddedDistance_tutorial;

	public float[] pulsatingLightSpeeds;

	public int[] dancingChunks;

	[Header("Opponents")]
	public int opponentSpawnIncrementCount;

	public int opponentSlotsAmount;

	public float opponentSpawnWidth;

	public float opponentDistanceFromSegmentStart;

	public float opponentDistanceFromSegmentEnd;

	public OpponentConfig mammonConfig;

	public OpponentConfig[] mercenariesConfigs;

	[Header("Segment Gates")]
	public float gateBound;

	[Header("Items")]
	public ItemPool gemItemPool;

	public ItemPool runeItemPool;

	[Header("Altars")]
	public GameObject altar;

	public int[] altarSegments;

	public int maxSpawnIncrementBeforeAltar;

	public int maxSpawnIncrementBeforeMammon;

	[Header("Runes")]
	public int[] runeSegments;

	public Color runeGateColor;

	public int[] runeSegments_endlessLevel1;

	public int[] runeSegments_endlessLevel2;

	public int[] runeSegments_endlessLevel3;

	public int[] runeSegments_endlessLevel4;

	public int[] runeSegments_endlessLevel5;

	public string[] unlockableItems_demo;

	[Header("Shop")]
	public ShopConfig[] shops;

	[Header("Bosses")]
	public float bossFightDistance;

	public float bossSpawnDistance;

	public float bossHalfLifeMultiplier;

	public int bossKilledGoldBonus;

	public float FirstSegmentAddedDistanceFromStageID(int id)
	{
		if (id < 0)
		{
			return firstSegmentAddedDistance_tutorial;
		}
		return firstSegmentAddedDistance;
	}
}
