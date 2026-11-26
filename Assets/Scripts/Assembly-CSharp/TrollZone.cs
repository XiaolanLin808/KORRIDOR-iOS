using TMPro;
using UnityEngine;

public class TrollZone : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer sr_zone;

	[SerializeField]
	private TextMeshPro tm_health;

	private void Start()
	{
		sr_zone.color = new Color(0f, 0f, 0f, 0f);
	}

	private void Update()
	{
		if (tm_health.text == "")
		{
			sr_zone.color = new Color(0f, 0f, 0f, 0f);
		}
		else if (!tm_health.text.Contains("!"))
		{
			sr_zone.color = tm_health.color;
		}
	}
}
