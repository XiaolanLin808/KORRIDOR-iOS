using UnityEngine;
using UnityEngine.VFX;

public class FX_PersistentEffect_Scar : FX_PersistentEffect
{
	[SerializeField]
	private Transform transform_scarScale;

	[SerializeField]
	private float scarScaleMultiplier;

	public OpponentHealth trackedHealth;

	[SerializeField]
	private VisualEffect extra;

	public override void Play()
	{
		base.Play();
		VfxCompat.Play(extra);
	}

	public override void UpdateFX()
	{
		if (!(transform_scarScale == null) && !(trackedHealth == null))
		{
			float num = (float)trackedHealth.scar * scarScaleMultiplier;
			transform_scarScale.localScale = num * Vector3.one;
			if ((bool)followedParent)
			{
				base.transform.position = followedParent.transform.position + offset;
			}
		}
	}

	public override void Repool()
	{
		VfxCompat.Stop(extra);
		base.Repool();
	}
}
