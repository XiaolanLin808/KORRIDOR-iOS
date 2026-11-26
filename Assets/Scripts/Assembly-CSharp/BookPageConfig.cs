using UnityEngine;

[CreateAssetMenu(fileName = "BookPageConfig_", menuName = "Configs/Book Page", order = 6)]
public class BookPageConfig : ScriptableObject
{
	public BookPageType type;

	public Sprite sprite;

	public int id;

	public string title;

	public string triviaID;

	public bool shortcut;
}
