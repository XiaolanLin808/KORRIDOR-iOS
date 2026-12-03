using UnityEngine;
using UnityEngine.VFX;

public class MuzzleFlashEffect : MonoBehaviour
{
	private VisualEffect vfx;

	private void Awake()
	{
		vfx = GetComponent<VisualEffect>();
	}

	private void OnEnable()
	{
		if ((bool)PlayerWeapon.I)
		{
			PlayerWeapon.I.OnFired.AddListener(Play);
		}
	}

	private void OnDisable()
	{
		if ((bool)PlayerWeapon.I)
		{
			PlayerWeapon.I.OnFired.RemoveListener(Play);
		}
	}

	private void Play()
	{
		VfxCompat.Play(vfx);
	}
}
