using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CatacombsInteractionManager_LevelDoor : CatacombsInteractionManager
{
	private int currentSequenceIndex;

	[SerializeField]
	private Animator doorAnimator;

	[SerializeField]
	private string soundName;

	[SerializeField]
	private AudioSource portalSound;

	private float portalVolume;

	public void AdvanceSequence()
	{
		if (currentSequenceIndex < 2)
		{
			currentSequenceIndex++;
			switch (currentSequenceIndex)
			{
			case 1:
				StartCoroutine(OpenDoorCoroutine());
				break;
			case 2:
				SoundManager.PlaySound("Passage_Hallway");
				CatacombsManager.I.NextLevel();
				break;
			}
		}
	}

	private void Update()
	{
		if ((bool)portalSound)
		{
			portalSound.volume = portalVolume * Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
		}
	}

	private IEnumerator OpenDoorCoroutine()
	{
		if ((bool)doorAnimator)
		{
			doorAnimator.SetTrigger("open");
		}
		if (soundName != "")
		{
			SoundManager.PlaySound(soundName);
		}
		yield return new WaitForSeconds(0.6f);
		DOTween.To(() => portalVolume, (float x) =>
		{
			portalVolume = x;
		}, 0.4f, 1f);
	}
}
