using UnityEngine;

[CreateAssetMenu(fileName = "CorridorLightConfig_", menuName = "Configs/Corridor Light", order = 7)]
public class CorridorLightConfig : ScriptableObject
{
	public CorridorLightData lightData_back;

	public CorridorLightData lightData_middle;

	public CorridorLightData lightData_front;

	public Color color_pulsatingLight;

	public Color uiColor;
}
