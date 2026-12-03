public class FX_ChunkyBlood : FX
{
	public override void Play()
	{
		base.Play();
		VfxCompat.SetFloat(vfx, "GroundSpeed", MainManager.I.ScrollSpeed() * R.gs.corridorScrollSpeedMultiplier);
	}
}
