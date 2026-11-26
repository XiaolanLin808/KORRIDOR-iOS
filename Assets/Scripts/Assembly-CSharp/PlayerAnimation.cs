using System;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerAnimation : MonoBehaviour
{
	private static readonly int WalkingParameter = Animator.StringToHash("walking");

	private static readonly int WalkIndexParameter = Animator.StringToHash("WalkIndex");

	private static readonly int WalkSpeedRatioParameter = Animator.StringToHash("WalkSpeedRatio");

	private static readonly int ResetParameter = Animator.StringToHash("reset");

	private static readonly int StrikeParameter = Animator.StringToHash("Strike");

	public static readonly int StrikeAngleParameter = Animator.StringToHash("StrikeAngle");

	public static readonly int EnableIKLHParameter = Animator.StringToHash("EnableIK_LH");

	public static readonly int EnableIKRHParameter = Animator.StringToHash("EnableIK_RH");

	public static PlayerAnimation I;

	[NonSerialized]
	public AnimatorOverrideController AnimatorOverrideController;

	public Animator animator;

	[SerializeField]
	private float upperBodyNormalZ;

	[SerializeField]
	private float upperBodyShotZ;

	[SerializeField]
	private float animSpeed_base;

	[SerializeField]
	private float animSpeed_lateralMove;

	[SerializeField]
	private float animSpeed_lateralMove_boss;

	[SerializeField]
	private float lateralMoveRot_left;

	[SerializeField]
	private float lateralMoveRot_right;

	[SerializeField]
	private float legsTurnSpeed;

	[SerializeField]
	private Transform legsTransform;

	[SerializeField]
	private Transform gunTransform;

	[SerializeField]
	private Shaker gunShaker;

	[SerializeField]
	private TwoBoneIKConstraint leftHandIKConstraint;

	[SerializeField]
	private TwoBoneIKConstraint rightHandIKConstraint;

	[SerializeField]
	private float handIKAlphaDampingSpeed;

	private float dampenedLeftHandIKAlpha;

	private float leftHandIKAlphaDampingVelocity;

	private float dampenedRightHandIKAlpha;

	private float rightHandIKAlphaDampingVelocity;

	private float legsAngle;

	public float walkBlend;

	private float combatT;

	private void Awake()
	{
		I = this;
	}

	public void Start()
	{
		AnimatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
		animator.runtimeAnimatorController = AnimatorOverrideController;
	}

	public void PauseUpdate()
	{
		animator.speed = 0f;
	}

	public void AnimationUpdate()
	{
		if (animator.speed <= 0f)
		{
			animator.speed = 1f;
		}
		if ((bool)MainManager.I)
		{
			if (MainManager.I.leavingScene)
			{
				IdleUpdate();
				return;
			}
			HandIKUpdate();
			GunUpdate();
			switch (MainManager.I.gameState)
			{
			case GameState.cinematic:
			case GameState.win:
				IdleUpdate();
				break;
			case GameState.forgive:
				if (ForgivenessManager.I.walking)
				{
					WalkingUpdate();
				}
				else
				{
					IdleUpdate();
				}
				break;
			case GameState.play:
			case GameState.boss:
			case GameState.pause:
				WalkingUpdate();
				CombatUpdate();
				break;
			case GameState.defeat:
			case GameState.choosePermanentRune:
				break;
			}
		}
		else
		{
			MenuIdleUpdate();
		}
	}

	private void HandIKUpdate()
	{
		float num = animator.GetFloat(EnableIKLHParameter);
		float num2 = animator.GetFloat(EnableIKRHParameter);
		if (PlayerDisplay.I.GunHidden())
		{
			num = 0f;
			num2 = 0f;
		}
		leftHandIKAlphaDampingVelocity = ((num > 0f) ? num : 0f);
		dampenedLeftHandIKAlpha = ((num > 0f) ? Mathf.SmoothDamp(dampenedLeftHandIKAlpha, num, ref leftHandIKAlphaDampingVelocity, handIKAlphaDampingSpeed) : num);
		leftHandIKConstraint.weight = dampenedLeftHandIKAlpha;
		rightHandIKAlphaDampingVelocity = ((num2 > 0f) ? num2 : 0f);
		dampenedRightHandIKAlpha = ((num2 > 0f) ? Mathf.SmoothDamp(dampenedRightHandIKAlpha, num2, ref rightHandIKAlphaDampingVelocity, handIKAlphaDampingSpeed) : num2);
		rightHandIKConstraint.weight = dampenedRightHandIKAlpha;
	}

	public void PickupItem()
	{
		if (!(Time.timeSinceLevelLoad < 2f) && (bool)MainManager.I && !PlayerWeapon.I.preventShooting && MainManager.I.gameState != GameState.choosePermanentRune)
		{
			animator.SetTrigger("pickup");
		}
	}

	private void MenuIdleUpdate()
	{
		animator.SetBool(WalkingParameter, value: false);
		animator.SetBool("noWeapon", value: true);
	}

	private void IdleUpdate()
	{
		animator.SetBool(WalkingParameter, value: false);
	}

	private void WalkingUpdate()
	{
		animator.SetBool(WalkingParameter, value: true);
		animator.SetBool("noWeapon", PlayerDisplay.I.GunHidden());
		float num = animSpeed_base;
		bool flag = MainManager.I.gameState == GameState.boss;
		if (PlayerMovement.I.moveDelta < 0f)
		{
			num = (flag ? animSpeed_lateralMove_boss : animSpeed_lateralMove);
			legsAngle = Mathf.MoveTowards(legsAngle, lateralMoveRot_left, Time.deltaTime * legsTurnSpeed);
			walkBlend = Mathf.MoveTowards(walkBlend, 0f, Time.deltaTime * ((walkBlend > 0.5f) ? 8f : 4f));
		}
		else if (PlayerMovement.I.moveDelta > 0f)
		{
			num = (flag ? animSpeed_lateralMove_boss : animSpeed_lateralMove);
			legsAngle = Mathf.MoveTowards(legsAngle, lateralMoveRot_right, Time.deltaTime * legsTurnSpeed);
			walkBlend = Mathf.MoveTowards(walkBlend, 1f, Time.deltaTime * ((walkBlend > 0.5f) ? 4f : 8f));
		}
		else
		{
			if (flag)
			{
				animator.SetBool(WalkingParameter, value: false);
			}
			legsAngle = Mathf.MoveTowards(legsAngle, 0f, Time.deltaTime * legsTurnSpeed * 2f);
			walkBlend = Mathf.MoveTowards(walkBlend, 0.5f, Time.deltaTime * 4f);
		}
		animator.SetFloat(WalkIndexParameter, walkBlend);
		if (MainManager.I.gameState != GameState.pause && MainManager.I.gameState != GameState.forgive && MainManager.I.gameState != GameState.win && !Mathf.Approximately(PlayerMovement.I.moveDelta, 0f))
		{
			num *= 1f + (Player.Acceleration() - 1f) * 0.3f;
		}
		if (Player.Acceleration() < 0.6f)
		{
			num *= Player.Acceleration();
		}
		animator.SetFloat(WalkSpeedRatioParameter, num);
	}

	private void LateUpdate()
	{
	}

	private void CombatUpdate()
	{
		if (!(combatT <= 0f))
		{
			combatT -= Time.deltaTime;
			if (combatT <= 0f)
			{
				animator.ResetTrigger(ResetParameter);
				animator.SetTrigger(ResetParameter);
				animator.speed = 1f;
				combatT = 0f;
			}
			else
			{
				animator.speed = R.graphic.debug_animatorCombatSpeedMultiplier;
			}
		}
	}

	public void StrikeAnim(Vector2 mobPos)
	{
		animator.ResetTrigger(StrikeParameter);
		animator.SetTrigger(StrikeParameter);
		mobPos.Normalize();
		float value = -1f * (Mathf.Atan2(mobPos.y, mobPos.x) * 57.29578f - 90f);
		animator.SetFloat(StrikeAngleParameter, value);
		combatT = R.graphic.playerAttackResetTimer;
	}

	private void GunUpdate()
	{
		bool flag = true;
		if (PlayerWeapon.I.preventShooting)
		{
			flag = false;
		}
		if (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss)
		{
			flag = false;
		}
		animator.SetFloat("ShootingBlend", flag ? 1f : 0f);
	}

	public void Revenge()
	{
		animator.SetTrigger("revenge");
	}

	public void PickupGun()
	{
		animator.SetTrigger("pickupGun");
	}
}
