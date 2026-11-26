using UnityEngine;

[CreateAssetMenu(fileName = "SoundSettings", menuName = "Settings/Sound")]
public class SoundSettings : ScriptableObject
{
	public float baseVolume = 1f;

	public int poolingAmount = 50;

	public SoundConfig[] sounds;

	[Header("Ambiance")]
	public AudioClip[] ambianceClips;

	[Header("Steps")]
	public float stepSoundBaseVolume;
}
