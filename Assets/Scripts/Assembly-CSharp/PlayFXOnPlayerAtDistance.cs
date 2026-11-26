using UnityEngine;

public class PlayFXOnPlayerAtDistance : MonoBehaviour
{
	private bool fired;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private float distance;

	[SerializeField]
	private string fxName;

	[SerializeField]
	private float fireDelay;

	[SerializeField]
	private float arrowZOffset;

	[SerializeField]
	private OpponentMovement movement;

	private void OnEnable()
	{
		fired = false;
	}

	private void Update()
	{
		if (!(base.transform.position.z < 1f) && !fired && base.transform.position.z <= distance)
		{
			Fire();
		}
	}

	private void Fire()
	{
		SoundManager.PlaySoundAtPosition("ThrowSpear", base.transform.position);
		FX_ArcherArrow obj = FXManager.PlayFX(fxName, new Vector3(base.transform.position.x, 0f, PlayerMovement.I.transform.position.z + ((MainManager.I.bossT <= 0f) ? arrowZOffset : 0f))) as FX_ArcherArrow;
		float acceleration = 1f;
		if (movement.charging)
		{
			acceleration = 1f / (1f + movement.chargeMultiplierBonus);
		}
		obj.PlayArrowAnimation(base.transform, acceleration);
		animator.SetTrigger("throwSpear");
		fired = true;
	}
}
