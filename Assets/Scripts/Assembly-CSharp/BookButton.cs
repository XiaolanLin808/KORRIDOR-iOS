using UnityEngine;

public class BookButton : MonoBehaviour
{
	public void Click()
	{
		if (!BookManagerUI.I.parent.activeInHierarchy)
		{
			BookManagerUI.I.Display();
		}
	}
}
