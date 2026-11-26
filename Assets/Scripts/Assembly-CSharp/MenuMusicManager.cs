using DG.Tweening;
using UnityEngine;

public class MenuMusicManager : MonoBehaviour
{
	public static MenuMusicManager I;

	private bool playing;

	[SerializeField]
	private AudioSource audiosource_music;

	private float t;

	private bool pausing;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		audiosource_music.Stop();
		t = 0f;
		playing = false;
	}

	public void Stop()
	{
		if (playing)
		{
			playing = false;
			audiosource_music.DOFade(0f, 0.3f);
		}
	}

	private void Update()
	{
		t += Time.deltaTime;
		if (playing)
		{
			if (pausing)
			{
				audiosource_music.volume = 0f;
				if (t > audiosource_music.clip.length)
				{
					t = 0f;
					pausing = false;
				}
			}
			else
			{
				audiosource_music.volume = Data.saveFile.musicVolume * Data.saveFile.masterVolume * R.music.baseVolume * 0.18f;
				if (t > audiosource_music.clip.length)
				{
					t = 0f;
					pausing = true;
				}
			}
		}
		else if (t > 20f)
		{
			playing = true;
			audiosource_music.Play();
			t = 0f;
		}
	}
}
