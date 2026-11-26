using UnityEngine;

public class BoatBuoyancy : MonoBehaviour
{
	[Header("Vertical Motion (Heave)")]
	[SerializeField]
	private float verticalAmplitude = 0.5f;

	[SerializeField]
	private float verticalSpeed = 1f;

	[Header("Rotation (Roll)")]
	[SerializeField]
	private float rollAmplitude = 5f;

	[SerializeField]
	private float rollSpeed = 0.8f;

	private Vector3 startPosition;

	private Quaternion startRotation;

	private void Start()
	{
		startPosition = base.transform.localPosition;
		startRotation = base.transform.localRotation;
	}

	private void Update()
	{
		ApplyHeave();
		ApplyRoll();
	}

	private void ApplyHeave()
	{
		float y = Mathf.Sin(Time.time * verticalSpeed) * verticalAmplitude;
		base.transform.localPosition = startPosition + new Vector3(0f, y, 0f);
	}

	private void ApplyRoll()
	{
		float x = Mathf.Sin(Time.time * rollSpeed) * rollAmplitude;
		base.transform.localRotation = startRotation * Quaternion.Euler(x, 0f, 0f);
	}
}
