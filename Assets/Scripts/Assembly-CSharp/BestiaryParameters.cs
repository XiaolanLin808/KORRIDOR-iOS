using System;
using UnityEngine;

[Serializable]
public class BestiaryParameters
{
	public string dataName;

	public string opponentName;

	public string latinName;

	public int goldValue;

	public Sprite opponentSprite;

	public Sprite opponentSprite_line;

	[TextArea(0, 300)]
	public string opponentDescription;

	public Vector2 positionOnPage;

	public int killGoal = 10000;

	public string triviaName;
}
