using System.Collections.Generic;
using UnityEngine;

public static class SoundManager
{
	public static Queue<SoundReceptacle> receptaclePool;

	private static GameObject receptacleParent;

	private static GameObject templateReceptacle;

	public static List<SoundReceptacle> activeReceptacles;

	private static List<SoundData> soundData;

	private static Dictionary<string, int> poolIndexByName = new Dictionary<string, int>();

	public static float timeSignature;

	public static void Initialize()
	{
		receptacleParent = new GameObject("SoundReceptacleParent");
		Object.DontDestroyOnLoad(receptacleParent);
		templateReceptacle = new GameObject();
		templateReceptacle.transform.parent = receptacleParent.transform;
		templateReceptacle.AddComponent<SoundReceptacle>();
		templateReceptacle.GetComponent<SoundReceptacle>().source = templateReceptacle.AddComponent<AudioSource>();
		receptaclePool = new Queue<SoundReceptacle>();
		activeReceptacles = new List<SoundReceptacle>();
		for (int i = 0; i < 5; i++)
		{
			FillReceptaclePool();
		}
		SoundManager.soundData = new List<SoundData>();
		for (int j = 0; j < R.sound.sounds.Length; j++)
		{
			poolIndexByName.Add(R.sound.sounds[j].soundName, j);
			if (!R.sound.sounds[j].randomizeClips || R.sound.sounds[j].minDelayBetweenOccurences > 0f)
			{
				SoundData soundData = new SoundData();
				soundData.soundName = R.sound.sounds[j].soundName;
				SoundManager.soundData.Add(soundData);
			}
		}
	}

	public static SoundData SoundDataByName(string soundName)
	{
		for (int i = 0; i < soundData.Count; i++)
		{
			if (soundData[i].soundName == soundName)
			{
				return soundData[i];
			}
		}
		Debug.Log("No Sound Data for soundName");
		return null;
	}

	public static void SoundUpdate()
	{
		timeSignature += Time.deltaTime;
		if (timeSignature > 1000f)
		{
			timeSignature = 0f;
		}
		for (int i = 0; i < soundData.Count; i++)
		{
			if (soundData[i].delay > 0f)
			{
				soundData[i].delay -= Time.deltaTime;
				if (soundData[i].delay <= 0f)
				{
					soundData[i].delay = 0f;
				}
			}
		}
	}

	public static void StopAllSources()
	{
		SoundReceptacle[] componentsInChildren = receptacleParent.GetComponentsInChildren<SoundReceptacle>();
		foreach (SoundReceptacle soundReceptacle in componentsInChildren)
		{
			if (soundReceptacle.playing)
			{
				RepoolReceptacle(soundReceptacle);
			}
		}
	}

	public static SoundConfig GetSoundByName(string soundName)
	{
		int num = 0;
		for (int i = 0; i < activeReceptacles.Count; i++)
		{
			if (activeReceptacles[i].timeSignature == timeSignature && !(activeReceptacles[i].soundName != soundName))
			{
				num++;
				if (num > 2)
				{
					return null;
				}
			}
		}
		SoundConfig soundConfig = R.sound.sounds[poolIndexByName[soundName]];
		if (soundConfig == null)
		{
			Debug.LogError("No Sound named " + soundName + " !");
			return null;
		}
		SoundData soundData = SoundDataByName(soundName);
		if (soundConfig.minDelayBetweenOccurences > 0f && soundData.delay > 0f)
		{
			return null;
		}
		return soundConfig;
	}

	public static void FillReceptaclePool()
	{
		for (int i = 0; i < R.sound.poolingAmount; i++)
		{
			SoundReceptacle component = Object.Instantiate(templateReceptacle, receptacleParent.transform).GetComponent<SoundReceptacle>();
			receptaclePool.Enqueue(component);
		}
	}

	private static SoundReceptacle DequeueReceptacle()
	{
		if (receptaclePool.Count < 1)
		{
			FillReceptaclePool();
		}
		SoundReceptacle soundReceptacle = receptaclePool.Dequeue();
		activeReceptacles.Add(soundReceptacle);
		return soundReceptacle;
	}

	public static void PlaySound(string soundName, bool loops = false)
	{
		if (!Data.saveFile.sfxMuted)
		{
			SoundConfig soundByName = GetSoundByName(soundName);
			if (!(soundByName == null) && soundByName.clips.Length != 0)
			{
				DequeueReceptacle().PlaySound(soundByName);
			}
		}
	}

	public static AudioSource PlaySoundReturnSource(string soundName, bool loops = false)
	{
		if (Data.saveFile.sfxMuted)
		{
			return null;
		}
		SoundConfig soundByName = GetSoundByName(soundName);
		if (soundByName == null)
		{
			return null;
		}
		if (soundByName.clips.Length == 0)
		{
			return null;
		}
		return DequeueReceptacle().PlaySoundReturnSource(soundByName);
	}

	public static AudioSource PlaySoundAtPosition(string soundName, Vector3 pos)
	{
		if (Data.saveFile.sfxMuted)
		{
			return null;
		}
		SoundConfig soundByName = GetSoundByName(soundName);
		if (soundByName == null)
		{
			return null;
		}
		if (soundByName.clips.Length == 0)
		{
			return null;
		}
		return DequeueReceptacle().PlaySoundAtPosition(soundByName, pos);
	}

	public static void RepoolReceptacle(SoundReceptacle toRepool)
	{
		toRepool.playing = false;
		toRepool.source.enabled = false;
		toRepool.source.Stop();
		activeReceptacles.Remove(toRepool);
		receptaclePool.Enqueue(toRepool);
	}
}
