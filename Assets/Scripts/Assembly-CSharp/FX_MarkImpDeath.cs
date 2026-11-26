using TMPro;
using UnityEngine;

public class FX_MarkImpDeath : FX
{
	[SerializeField]
	private TextMeshPro tm_markAmount;

	[SerializeField]
	private Animator anim;

	private void Awake()
	{
		anim = GetComponent<Animator>();
	}

	public override void Play()
	{
		base.Play();
		anim.SetTrigger("play");
		Player.GainMark(1);
		tm_markAmount.text = "+" + Player.HPPerMark() * Player.HPMultiplier() + " hp";
	}
}
