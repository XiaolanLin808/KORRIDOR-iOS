using UnityEngine;

[CreateAssetMenu(fileName = "CustomStartConfig_", menuName = "Configs/Custom Start", order = 12)]
public class CustomStartConfig : ScriptableObject
{
	public string nickName;

	public int customStart_priestCreditsPerStage;

	public int customStart_goldPerLevel;

	public int customStart_marksPerLevel;

	public string[] customStart_runes;

	public float[] customStart_gemProportions;

	public int customStart_trinketsPerStage;

	public string[] customStart_trinkets;
}
