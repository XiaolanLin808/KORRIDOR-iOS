using UnityEngine;

public class TutorialLoot : MonoBehaviour
{
	public bool book;

	private ObjectRaiser raiser;

	[SerializeField]
	private GameObject loot;

	private void Awake()
	{
		raiser = GetComponent<ObjectRaiser>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			if (book)
			{
				MainManager.I.GetBook();
				Object.Destroy(loot);
			}
			else
			{
				MainManager.I.GetGun();
				Object.Destroy(loot);
			}
			raiser.LowerBody();
		}
	}
}
