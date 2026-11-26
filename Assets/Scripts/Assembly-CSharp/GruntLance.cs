using UnityEngine;

public class GruntLance : MonoBehaviour
{
	public new bool enabled;

	private void OnEnable()
	{
		enabled = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (enabled && other.tag == "Player")
		{
			enabled = false;
			if (PlayerMovement.I.stun <= 0f)
			{
				PlayerMovement.I.stun += 1.5f;
				PlayerDisplay.I.LanceDamageFeedback();
			}
		}
	}
}
