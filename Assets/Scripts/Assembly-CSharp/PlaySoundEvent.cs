using UnityEngine;

public class PlaySoundEvent : MonoBehaviour
{
	public void PlaySound(string arg)
	{
		SoundManager.PlaySound(arg);
	}
}
