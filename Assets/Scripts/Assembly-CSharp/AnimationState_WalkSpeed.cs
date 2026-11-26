using UnityEngine;

public class AnimationState_WalkSpeed : StateMachineBehaviour
{
	private static readonly int NormalizedWalkTime = Animator.StringToHash("NormalizedWalkTime");

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.SetFloat(NormalizedWalkTime, stateInfo.normalizedTime);
	}
}
