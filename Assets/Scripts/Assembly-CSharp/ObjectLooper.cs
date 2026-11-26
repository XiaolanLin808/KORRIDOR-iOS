using UnityEngine;

public class ObjectLooper : MonoBehaviour
{
	[Header("Movement Settings")]
	public Transform pointA;

	public Transform pointB;

	public Vector3 offset;

	public float speed = 5f;

	private void Start()
	{
		if (pointA != null)
		{
			base.transform.position = pointA.position + offset;
		}
	}

	private void Update()
	{
		if (!(pointA == null) && !(pointB == null))
		{
			base.transform.position = Vector3.MoveTowards(base.transform.position, pointB.position, speed * Time.deltaTime);
			if (Vector3.Distance(base.transform.position, pointB.position) < 0.001f)
			{
				base.transform.position = pointA.position;
			}
		}
	}
}
