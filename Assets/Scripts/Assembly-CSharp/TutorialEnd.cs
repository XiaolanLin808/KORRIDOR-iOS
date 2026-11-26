using UnityEngine;

public class TutorialEnd : MonoBehaviour
{
	private bool triggered;

	private void Start()
	{
		triggered = false;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!triggered && other.tag == "Player")
		{
			triggered = true;
			MainManager.I.EndTutorial();
			Object.Destroy(base.gameObject);
		}
	}
}
