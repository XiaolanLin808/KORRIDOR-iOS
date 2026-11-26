using UnityEngine;

public class TutorialRestart : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			MainManager.I.Restart();
		}
	}
}
