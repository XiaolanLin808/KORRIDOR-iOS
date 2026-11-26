using UnityEngine;

[CreateAssetMenu(fileName = "SoundSettings", menuName = "Settings/Music")]
public class MusicSettings : ScriptableObject
{
	public float baseVolume;

	public float customStartMusicOffset;

	public float tutorialMusicVolume;
}
