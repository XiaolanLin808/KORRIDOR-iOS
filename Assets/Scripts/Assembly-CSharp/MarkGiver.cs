using UnityEngine;

public class MarkGiver : MonoBehaviour
{
	private bool gave;

	private void Start()
	{
		gave = false;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!gave && other.tag == "Player")
		{
			gave = true;
			FXManager.PlayFX("Mark", base.transform.position);
			Player.GainMark(1);
			Object.Destroy(base.gameObject);
		}
	}
}
