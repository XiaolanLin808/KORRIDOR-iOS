public class FX_PersistentEffect : FX
{
	public DamageType damageType;

	public override void Play()
	{
		if ((bool)vfx)
		{
			VfxCompat.Play(vfx);
		}
	}

	public override void UpdateFX()
	{
		if ((bool)followedParent)
		{
			base.transform.position = followedParent.transform.position + offset;
		}
		else
		{
			base.transform.position = hiddenPos;
		}
	}
}
