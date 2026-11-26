public class FX_ChunkyBlood : FX
{
	public override void Play()
	{
		base.Play();
		vfx.SetFloat("GroundSpeed", MainManager.I.ScrollSpeed() * R.gs.corridorScrollSpeedMultiplier);
	}
}
