using UnityEngine;

[CreateAssetMenu(fileName = "SegmentConfig_", menuName = "Configs/Segment", order = 3)]
public class SegmentConfig : ScriptableObject
{
	public OpponentSpawnParameters priestParameters;

	public OpponentSpawnParameters impParameters;

	public OpponentSpawnParameters bossImpParameters;

	public OpponentSpawnParameters goldenImpParameters;

	public OpponentSpawnParameters markImpParameters;

	public OpponentSpawnParameters gruntParameters;

	public OpponentSpawnParameters trollParameters;

	public OpponentSpawnParameters[] opponentSpawnParameters;
}
