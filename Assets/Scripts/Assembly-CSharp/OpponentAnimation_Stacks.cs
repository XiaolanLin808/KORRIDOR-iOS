using System.Collections;
using UnityEngine;

public class OpponentAnimation_Stacks : OpponentAnimation
{
	[SerializeField]
	private Animator[] stackAnims;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		for (int i = 0; i < stackAnims.Length; i++)
		{
			stackAnims[i].SetBool("dancing", value: false);
		}
	}

	public override void Dance()
	{
		StartCoroutine(DanceCoroutine());
	}

	private IEnumerator DanceCoroutine()
	{
		for (int i = 0; i < stackAnims.Length; i++)
		{
			stackAnims[i].SetBool("dancing", value: true);
			yield return new WaitForSeconds(0.15f);
		}
	}
}
