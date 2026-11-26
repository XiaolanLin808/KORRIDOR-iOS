using UnityEngine;

public class BookPageUI : MonoBehaviour
{
	public GameObject parent;

	public virtual void DisplayUpdate()
	{
	}

	public virtual void Display()
	{
		parent.SetActive(value: true);
	}

	public virtual void Hide()
	{
		parent.SetActive(value: false);
	}
}
