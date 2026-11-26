using UnityEngine;

public class AdjustVolume : MonoBehaviour
{
	private AudioSource source;

	private float baseVolume;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
		baseVolume = source.volume;
	}

	private void Update()
	{
		source.volume = baseVolume * Data.saveFile.sfxVolume * Data.saveFile.masterVolume;
	}
}
