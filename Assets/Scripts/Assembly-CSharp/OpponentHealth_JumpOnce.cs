using UnityEngine;

public class OpponentHealth_JumpOnce : OpponentHealth
{
	[SerializeField]
	private float jumpLength;

	[SerializeField]
	private float jumpSpeed;

	[SerializeField]
	private GameObject cloud;

	[SerializeField]
	private float maxPos;

	private bool triggered;

	private void OnEnable()
	{
		triggered = false;
	}

	public override void HealthDisplayUpdate()
	{
		base.HealthDisplayUpdate();
		cloud.SetActive(!triggered && base.transform.position.z < maxPos);
	}

	public override void ExtraDamageEffect()
	{
		base.ExtraDamageEffect();
		if (!triggered && !(base.transform.position.z >= maxPos) && MainManager.I.gameState == GameState.play)
		{
			triggered = true;
			float num = base.transform.position.z + jumpLength;
			if (num != 0f && !behavior.movement.dashing)
			{
				SoundManager.PlaySoundAtPosition("Assassinate", base.transform.position);
				behavior.movement.ForwardDash(num, jumpSpeed);
				cloud.SetActive(value: false);
			}
		}
	}
}
