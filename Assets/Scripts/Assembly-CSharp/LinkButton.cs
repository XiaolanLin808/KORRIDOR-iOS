using UnityEngine;

public class LinkButton : MonoBehaviour
{
	public string link;

	public void Click()
	{
		Application.OpenURL(link);
	}
}
