using System.Collections;
using UnityEngine;

public class SoundReceptacle : MonoBehaviour
{
	public AudioSource source;

	public bool playing;

	public float timeSignature;

	public string soundName;

	public void PlaySound(SoundConfig _sound, bool loops = false, bool bypassAudioListener = false)
	{
		StartCoroutine(PlaySoundCoroutine(_sound, Vector3.zero));
	}

	public AudioSource PlaySoundReturnSource(SoundConfig _sound)
	{
		StartCoroutine(PlaySoundCoroutine(_sound, Vector3.zero));
		return source;
	}

	public AudioSource PlaySoundAtPosition(SoundConfig _sound, Vector3 pos)
	{
		StartCoroutine(PlaySoundCoroutine(_sound, pos));
		return source;
	}

	public IEnumerator PlaySoundCoroutine(SoundConfig _sound, Vector3 pos)
	{
		playing = true;
		soundName = _sound.soundName;
		SoundData soundData = SoundManager.SoundDataByName(soundName);
		if (_sound.clips.Length > 1)
		{
			if (!_sound.randomizeClips)
			{
				source.clip = _sound.clips[soundData.currentClip];
				int currentClip = soundData.currentClip;
				while (soundData.currentClip == currentClip)
				{
					soundData.currentClip = Random.Range(0, _sound.clips.Length);
				}
			}
			else
			{
				source.clip = _sound.clips[Random.Range(0, _sound.clips.Length)];
			}
		}
		else
		{
			source.clip = _sound.clips[0];
		}
		if (_sound.minDelayBetweenOccurences > 0f)
		{
			soundData.delay = _sound.minDelayBetweenOccurences;
		}
		source.enabled = true;
		source.volume = Random.Range(_sound.minVolume, _sound.maxVolume) * Data.saveFile.sfxVolume * Data.saveFile.masterVolume;
		source.pitch = Random.Range(_sound.minPitch, _sound.maxPitch);
		source.loop = _sound.loops;
		source.gameObject.transform.position = pos;
		source.spatialBlend = _sound.spatialBlend;
		source.maxDistance = 100f;
		source.minDistance = 3.5f;
		timeSignature = SoundManager.timeSignature;
		source.Play();
		if (!_sound.loops)
		{
			yield return new WaitForSeconds(source.clip.length + 0.1f);
			playing = false;
			SoundManager.RepoolReceptacle(this);
		}
	}
}
