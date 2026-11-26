using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFader : MonoBehaviour
{
	[Header("Target Light")]
	[SerializeField]
	private Light targetLight;

	[Header("Tween Settings")]
	[SerializeField]
	private float targetIntensity = 1f;

	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private Tween activeTween;

	public void ChangeIntensity()
	{
		if (targetLight == null)
		{
			Debug.LogWarning("No Light component assigned on " + base.gameObject.name, this);
			return;
		}
		activeTween?.Kill();
		activeTween = targetLight.DOIntensity(targetIntensity, duration).SetEase(easeCurve).SetLink(targetLight.gameObject);
	}

	public void ChangeIntensityTo(float customIntensity)
	{
		targetIntensity = customIntensity;
		ChangeIntensity();
	}
}
