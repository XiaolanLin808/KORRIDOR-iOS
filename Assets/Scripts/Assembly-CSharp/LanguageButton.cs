using UnityEngine;

public class LanguageButton : MonoBehaviour
{
	public int id;

	public void Click()
	{
		SettingsUI.I.OnLanguageSelected(id);
	}
}
