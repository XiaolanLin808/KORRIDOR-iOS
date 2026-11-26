using DG.Tweening;
using UnityEngine;

public class ShopOfferingDisplay_Rome : ShopOfferingDisplay
{
	[Header("Rome Specific References")]
	[Tooltip("The relative offset added to the current position during the animation")]
	[SerializeField]
	private Vector3 movementOffset;

	[Header("Timeline References")]
	[Range(0f, 10f)]
	[SerializeField]
	private float minTravelTime = 1f;

	[Range(0f, 10f)]
	[SerializeField]
	private float maxTravelTime = 2f;

	[SerializeField]
	private AnimationCurve travelTweenAnimation;

	public override void DisplayConfig()
	{
		base.DisplayConfig();
		if (!(currentItem == null))
		{
			AnimateWithOffset();
		}
	}

	private void AnimateWithOffset()
	{
		base.transform.DOKill();
		Vector3 endValue = base.transform.position + movementOffset;
		float duration = Random.Range(minTravelTime, maxTravelTime);
		base.transform.DOMove(endValue, duration).SetEase(travelTweenAnimation);
	}
}
