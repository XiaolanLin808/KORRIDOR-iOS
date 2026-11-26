using UnityEngine;

public class StepSound : MonoBehaviour
{
	[SerializeField]
	private AudioSource mailSource;

	[SerializeField]
	private float baseMailVolume;

	private float count;

	private void Start()
	{
		if ((bool)mailSource)
		{
			if ((bool)MainManager.I && !R.InTutorial())
			{
				mailSource.volume = baseMailVolume * Data.saveFile.sfxVolume * Data.saveFile.masterVolume;
			}
			else
			{
				mailSource.volume = 0f;
			}
		}
	}

	private void Update()
	{
		if (R.InTutorial() && MainManager.I.birthStage >= 0)
		{
			mailSource.volume = 0f;
		}
	}

	public void PlayStepSound()
	{
		if (!mailSource || !MainManager.I || MainManager.I.gameState == GameState.pause || (R.InTutorial() && MainManager.I.birthStage >= 0))
		{
			return;
		}
		count += Time.deltaTime;
		float num = (30f - count) / 30f;
		if (R.InTutorial())
		{
			num = (150f - count) / 150f;
		}
		if (num > 1f)
		{
			num = 1f;
		}
		if ((bool)MainManager.I && MainManager.I.altarRaised)
		{
			num = 0.7f;
		}
		if (!(num < 0f))
		{
			AudioSource audioSource = SoundManager.PlaySoundReturnSource("Step");
			if (audioSource != null)
			{
				audioSource.volume *= num;
			}
			mailSource.volume = baseMailVolume * num * Data.saveFile.sfxVolume * Data.saveFile.masterVolume;
		}
	}
}
