using UnityEngine;

[CreateAssetMenu(fileName = "SoundConfig_", menuName = "Configs/Sound", order = 13)]
public class SoundConfig : ScriptableObject
{
	public string soundName;

	public AudioClip[] clips;

	[Header("Volume")]
	[Range(0f, 1f)]
	public float minVolume = 1f;

	[Range(0f, 1f)]
	public float maxVolume = 1f;

	[Header("Pitch")]
	[Range(0f, 2f)]
	public float minPitch = 1f;

	[Range(0f, 2f)]
	public float maxPitch = 1f;

	[Header("3D")]
	[Range(0f, 1f)]
	public float spatialBlend;

	[Header("Limits")]
	public bool loops;

	public bool randomizeClips;

	public float minDelayBetweenOccurences;
}
