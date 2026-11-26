using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
	public static MusicManager I;

	[SerializeField]
	private AudioSource audioSource;

	public bool tutorialWaitingToStart;

	public bool playing;

	private bool stopped;

	private float offset;

	public float offset_tutorial;

	private bool starting;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		if (MainManager.I.endlessLevel > 0)
		{
			audioSource.clip = R.ls.levels[0].music;
		}
		else
		{
			audioSource.clip = R.CurrentLevelConfig().music;
		}
		if (R.InTutorial())
		{
			offset = offset_tutorial;
			return;
		}
		if (Data.saveFile.currentGameSave.currentLevel == 5)
		{
			audioSource.pitch = Player.Acceleration();
		}
		else
		{
			audioSource.pitch = 1f + MainManager.I.replayedLevelAcceleration + (R.LevelIsInHistoricalOrder() ? 0.05f : 0f);
		}
		offset = 0f;
	}

	public void MusicUpdate()
	{
		audioSource.volume = Data.saveFile.musicVolume * Data.saveFile.masterVolume;
		if (R.InTutorial())
		{
			audioSource.volume *= R.music.tutorialMusicVolume;
		}
		if (stopped || !playing)
		{
			return;
		}
		switch (MainManager.I.gameState)
		{
		case GameState.pause:
			audioSource.Pause();
			break;
		case GameState.play:
		case GameState.boss:
		case GameState.cinematic:
			if (!audioSource.isPlaying)
			{
				audioSource.Play();
			}
			break;
		case GameState.defeat:
		case GameState.win:
			if (!R.InTutorial())
			{
				audioSource.Pause();
			}
			break;
		case GameState.choosePermanentRune:
			break;
		}
	}

	public void SetMusicAtCorrectTime()
	{
		if (R.InTutorial() && MainManager.I.bossKillCount > 0)
		{
			return;
		}
		if (!playing && !starting)
		{
			StartCoroutine(WaitThenPlayCoroutine());
			return;
		}
		float num = R.CurrentLevelConfig().MeasureDuration() * (float)MainManager.I.currentSegment - offset;
		if (num < 0f)
		{
			offset = num;
			WaitThenPlayCoroutine();
		}
		else if (audioSource.time - 0.1f > num || audioSource.time + 0.1f < num)
		{
			JumpToTime(num);
		}
	}

	private IEnumerator WaitThenPlayCoroutine()
	{
		starting = true;
		yield return new WaitForSeconds(offset);
		playing = true;
		starting = false;
		audioSource.Play();
	}

	public void StopMusic()
	{
		playing = false;
		stopped = true;
		audioSource.Stop();
	}

	public void TryStartMusic()
	{
		if (!playing)
		{
			playing = true;
		}
	}

	public void JumpToTime(float timeInSeconds)
	{
		audioSource.time = timeInSeconds;
	}

	public float MusicPlaytimeRatio()
	{
		return audioSource.time / audioSource.clip.length;
	}
}
