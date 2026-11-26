using UnityEngine;

[CreateAssetMenu(fileName = "FXSettings", menuName = "Settings/FX", order = 101)]
public class FXSettings : ScriptableObject
{
	public FXConfig[] fxDatas;
}
