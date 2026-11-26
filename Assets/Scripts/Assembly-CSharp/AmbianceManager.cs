using System.Collections;
using DG.Tweening;
using UnityEngine;

public class AmbianceManager : MonoBehaviour
{
	public static AmbianceManager I;

	[SerializeField]
	private AudioSource audioSource;

	private float volume;

	[SerializeField]
	private AudioSource transitioningSource;

	public AudioSource audioSource_torch;

	private float torchVolume;

	private bool transitioning;

	private void Awake()
	{
		I = this;
		volume = audioSource.volume;
		torchVolume = audioSource_torch.volume;
		audioSource_torch.volume = 0f;
	}

	public void Setup()
	{
		if ((bool)MainManager.I)
		{
			audioSource.clip = R.sound.ambianceClips[R.CurrentLevelConfig().ambianceID];
		}
		else
		{
			audioSource.clip = null;
		}
	}

	private float VolumeMultiplier()
	{
		return Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
	}

	public void VolumeUpdate()
	{
		if (transitioning)
		{
			return;
		}
		audioSource.volume = volume * VolumeMultiplier();
		audioSource_torch.volume = 0f;
		if ((bool)MainManager.I)
		{
			return;
		}
		audioSource_torch.volume = torchVolume * VolumeMultiplier();
		if (!MenuManager.I && (bool)CatacombsManager.I)
		{
			CatacombsInteractionManager currentInteractionManager = CatacombsManager.I.currentInteractionManager;
			if (currentInteractionManager.ambianceID >= 0 && audioSource.clip != R.sound.ambianceClips[currentInteractionManager.ambianceID])
			{
				transitioningSource.clip = R.sound.ambianceClips[currentInteractionManager.ambianceID];
				StartCoroutine(ChangeClipCoroutine());
			}
		}
	}

	private IEnumerator ChangeClipCoroutine()
	{
		transitioning = true;
		this.audioSource.DOFade(0f, 0.5f);
		transitioningSource.DOFade(volume * VolumeMultiplier(), 0.5f);
		this.audioSource.Play();
		transitioningSource.Play();
		yield return new WaitForSeconds(0.5f);
		AudioSource audioSource = this.audioSource;
		this.audioSource = transitioningSource;
		transitioningSource = audioSource;
		transitioning = false;
	}
}
