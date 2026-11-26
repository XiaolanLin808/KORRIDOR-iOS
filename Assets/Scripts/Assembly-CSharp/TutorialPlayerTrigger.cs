using UnityEngine;

public class TutorialPlayerTrigger : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			GetComponent<Animator>().SetTrigger("confirm");
			MainManager.I.playerAlignedInTutorial = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player" && !MusicManager.I.playing)
		{
			GetComponent<Animator>().SetTrigger("infirm");
		}
	}
}
