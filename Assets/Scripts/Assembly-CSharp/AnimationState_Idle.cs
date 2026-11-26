using UnityEngine;

public class AnimationState_Idle : StateMachineBehaviour
{
	private static readonly int NormalizedIdleTime = Animator.StringToHash("NormalizedIdleTime");

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		animator.SetFloat(NormalizedIdleTime, stateInfo.normalizedTime);
	}
}
