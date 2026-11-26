using UnityEngine;
using UnityEngine.UI;

public class UIColorer : MonoBehaviour
{
	[SerializeField]
	private Image[] images;

	private void Update()
	{
		for (int i = 0; i < images.Length; i++)
		{
			images[i].color = CorridorManager.I.uiColor;
		}
	}
}
