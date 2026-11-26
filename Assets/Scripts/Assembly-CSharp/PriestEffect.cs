using UnityEngine;

public class PriestEffect : MonoBehaviour
{
	[HideInInspector]
	public OpponentBehavior behavior;

	[SerializeField]
	private string soundName;

	[SerializeField]
	private bool soundOnce;

	private bool soundedOnce;

	public virtual void Setup()
	{
	}

	public virtual void UpdateEffect()
	{
	}

	public virtual void OnDeath()
	{
	}

	public virtual void Trigger()
	{
		if (!soundedOnce && soundName != "")
		{
			SoundManager.PlaySound(soundName);
			if (soundOnce)
			{
				soundedOnce = true;
			}
		}
	}
}
