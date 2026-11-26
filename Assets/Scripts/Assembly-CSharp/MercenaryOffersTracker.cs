using UnityEngine;

public class MercenaryOffersTracker : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private CatacombsDeal_Mercenary[] offers;

	private void Start()
	{
		parent.SetActive(value: true);
	}

	private void Update()
	{
		if (!parent.activeInHierarchy)
		{
			return;
		}
		for (int i = 0; i < offers.Length; i++)
		{
			if (offers[i].bought)
			{
				parent.SetActive(value: false);
				break;
			}
		}
	}
}
