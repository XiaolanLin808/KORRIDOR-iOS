using UnityEngine;

public class CameraLooker : MonoBehaviour
{
	[SerializeField]
	private Transform lookingTransform;

	private void Update()
	{
		Vector3 position = Camera.main.transform.position;
		lookingTransform.LookAt(position);
	}
}
