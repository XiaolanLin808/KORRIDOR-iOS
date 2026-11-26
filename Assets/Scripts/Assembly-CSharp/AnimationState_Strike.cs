using System;
using System.Collections.Generic;
using UnityEngine;

public class AnimationState_Strike : StateMachineBehaviour
{
	[Serializable]
	public class DirectionalAnimationClip
	{
		public List<AnimationClip> clip;

		public Vector2 angleRange;
	}

	public List<DirectionalAnimationClip> directionalAnimationData = new List<DirectionalAnimationClip>();

	private AnimatorOverrideController animatorOverrideController;

	private AnimationClip defaultClip;

	private AnimationClip lastPlayedClip;

	private float cachedStrikeAngle;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!MainManager.I)
		{
			return;
		}
		if (animatorOverrideController == null)
		{
			animatorOverrideController = PlayerAnimation.I.AnimatorOverrideController;
		}
		cachedStrikeAngle = animator.GetFloat(PlayerAnimation.StrikeAngleParameter);
		foreach (DirectionalAnimationClip directionalAnimationDatum in directionalAnimationData)
		{
			if (!(cachedStrikeAngle > directionalAnimationDatum.angleRange.x) || !(cachedStrikeAngle < directionalAnimationDatum.angleRange.y))
			{
				continue;
			}
			if (defaultClip == null)
			{
				AnimatorClipInfo[] nextAnimatorClipInfo = animator.GetNextAnimatorClipInfo(layerIndex);
				if (nextAnimatorClipInfo.Length != 0)
				{
					AnimatorClipInfo animatorClipInfo = nextAnimatorClipInfo[0];
					defaultClip = animatorClipInfo.clip;
				}
				else
				{
					AnimatorClipInfo animatorClipInfo2 = animator.GetCurrentAnimatorClipInfo(layerIndex)[0];
					defaultClip = animatorClipInfo2.clip;
				}
			}
			AnimationClip animationClip;
			do
			{
				animationClip = directionalAnimationDatum.clip[UnityEngine.Random.Range(0, directionalAnimationDatum.clip.Count)];
			}
			while (directionalAnimationDatum.clip.Count > 1 && lastPlayedClip == animationClip);
			animatorOverrideController[defaultClip] = animationClip;
			lastPlayedClip = animationClip;
			break;
		}
		UpdateHandIK(animator, 0f);
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		UpdateHandIK(animator, 0f);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		UpdateHandIK(animator, 1f);
	}

	private void UpdateHandIK(Animator animator, float alpha)
	{
		if ((bool)MainManager.I)
		{
			int id = ((cachedStrikeAngle > directionalAnimationData[0].angleRange.y) ? PlayerAnimation.EnableIKRHParameter : PlayerAnimation.EnableIKLHParameter);
			animator.SetFloat(id, alpha);
		}
	}
}
