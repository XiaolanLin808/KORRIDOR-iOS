using DG.Tweening;
using UnityEngine;

public class UniversalTransformer : MonoBehaviour
{
	public enum AnimationMode
	{
		Rotation = 0,
		Movement = 1
	}

	[Header("Target")]
	[SerializeField]
	private Transform targetObject;

	[SerializeField]
	private AnimationMode mode = AnimationMode.Movement;

	[Header("Initial State")]
	[Tooltip("If left at 0,0,0 and 'Capture On Start' is true, this will be set automatically.")]
	[SerializeField]
	private Vector3 initialValue;

	[SerializeField]
	private bool captureOnStart = true;

	[Header("Animation Parameters")]
	[SerializeField]
	private Vector3 offset;

	[SerializeField]
	private Vector3 unlockedOffset;

	[SerializeField]
	private float duration = 0.5f;

	[SerializeField]
	private AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private bool _isAtTarget;

	private Tween _activeTween;

	private void Start()
	{
		if (targetObject == null)
		{
			targetObject = base.transform;
		}
		if (captureOnStart)
		{
			initialValue = ((mode == AnimationMode.Movement) ? targetObject.localPosition : targetObject.localEulerAngles);
		}
	}

	public void SetToUnlockedOffset()
	{
		if (unlockedOffset != Vector3.zero)
		{
			targetObject.localPosition = initialValue + unlockedOffset;
		}
	}

	public void Toggle()
	{
		_activeTween?.Kill();
		Vector3 endValue = (_isAtTarget ? initialValue : (initialValue + offset));
		if (mode == AnimationMode.Movement)
		{
			_activeTween = targetObject.DOLocalMove(endValue, duration).SetEase(animationCurve);
		}
		else
		{
			_activeTween = targetObject.DOLocalRotate(endValue, duration).SetEase(animationCurve);
		}
		_activeTween.OnComplete(() =>
		{
			_isAtTarget = !_isAtTarget;
		});
	}

	public void ResetToInitial()
	{
		_activeTween?.Kill();
		if (mode == AnimationMode.Movement)
		{
			targetObject.localPosition = initialValue;
		}
		else
		{
			targetObject.localEulerAngles = initialValue;
		}
		_isAtTarget = false;
	}
}
