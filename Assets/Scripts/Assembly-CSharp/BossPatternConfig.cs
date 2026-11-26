using UnityEngine;

[CreateAssetMenu(fileName = "BossPatternConfig_", menuName = "Configs/Boss Pattern", order = 11)]
public class BossPatternConfig : ScriptableObject
{
	public BossSpawnPattern[] patterns;

	public BossSpawnPattern[] patterns_phase2;

	public BossSpawnPattern[] patterns_phase3;
}
