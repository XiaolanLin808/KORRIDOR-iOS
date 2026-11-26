using UnityEngine;

[CreateAssetMenu(fileName = "CameraModeConfig_", menuName = "Configs/Camera Mode", order = 9)]
public class CameraModeConfig : ScriptableObject
{
	public Vector3 position;

	public Vector3 eulerRotation;

	public float fov;

	public float transitionTime;
}
