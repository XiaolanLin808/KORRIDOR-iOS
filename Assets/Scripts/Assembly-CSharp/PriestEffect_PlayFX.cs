using UnityEngine;

public class PriestEffect_PlayFX : PriestEffect
{
	[SerializeField]
	private string fxName;

	public override void Trigger()
	{
		base.Trigger();
		FXManager.PlayParentedFX(fxName, base.transform.position, base.transform);
	}
}
