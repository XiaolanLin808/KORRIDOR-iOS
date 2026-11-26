using UnityEngine;

public class OpponentLowerLance : MonoBehaviour
{
	[SerializeField]
	private Animator anim;

	[SerializeField]
	private GameObject lanceFX;

	[SerializeField]
	private OpponentMovement movement;

	private void Update()
	{
		anim.SetBool("lanceDown", movement.charging);
		lanceFX.SetActive(movement.charging);
	}
}
