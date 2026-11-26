using DG.Tweening;
using UnityEngine;

public class AxisZPingPongPreserved : MonoBehaviour
{
	[Header("Rotation Settings")]
	[SerializeField]
	private float minZAngle = -45f;

	[SerializeField]
	private float maxZAngle = 45f;

	[SerializeField]
	private float duration = 2f;

	[SerializeField]
	private Ease easeType = Ease.InOutQuad;

	private Tween rotateTween;

	private void Start()
	{
		float x = base.transform.eulerAngles.x;
		float y = base.transform.eulerAngles.y;
		base.transform.eulerAngles = new Vector3(x, y, minZAngle);
		rotateTween = ShortcutExtensions.DORotate(endValue: new Vector3(x, y, maxZAngle), target: base.transform, duration: duration, mode: RotateMode.FastBeyond360).SetEase(easeType).SetLoops(-1, LoopType.Yoyo);
	}

	private void OnDestroy()
	{
		rotateTween?.Kill();
	}
}
