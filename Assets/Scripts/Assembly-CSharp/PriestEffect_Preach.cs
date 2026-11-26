using DG.Tweening;
using UnityEngine;

public class PriestEffect_Preach : PriestEffect
{
	[SerializeField]
	private float rangeGainedPerPreach;

	[SerializeField]
	private float baseRange;

	private float range;

	[SerializeField]
	private GameObject rangeObject;

	[SerializeField]
	private float rangeScaleMultiplier;

	[SerializeField]
	private float speedBonus;

	private bool playedFX;

	public override void Setup()
	{
		base.Setup();
		playedFX = false;
		range = baseRange;
		rangeObject.transform.localScale = Vector3.zero;
	}

	public override void OnDeath()
	{
		base.OnDeath();
		for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.activeOpponents[i];
			if (opponentBehavior.segmentID == behavior.segmentID && !(Vector3.Distance(opponentBehavior.transform.position, base.transform.position) > range))
			{
				opponentBehavior.movement.preachBonus = 0f;
			}
		}
	}

	public override void Trigger()
	{
		base.Trigger();
		if (!playedFX)
		{
			playedFX = true;
			FXManager.PlayParentedFX("PriestPreach", base.transform.position, base.transform);
		}
		range += rangeGainedPerPreach;
		rangeObject.transform.DOScale(Vector3.one * range * rangeScaleMultiplier, 0.3f);
		for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.activeOpponents[i];
			if (opponentBehavior.segmentID == behavior.segmentID && !(Vector3.Distance(opponentBehavior.transform.position, base.transform.position) > range))
			{
				opponentBehavior.movement.preachBonus = speedBonus;
			}
		}
	}
}
