using UnityEngine;
using UnityEngine.VFX;

public class PriestGem : MonoBehaviour
{
	private string itemID;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private VisualEffect vfx;

	[SerializeField]
	private GameObject[] destroyedWhenTaken;

	[SerializeField]
	private ObjectMovement movement;

	private bool taken;

	private float appearDistance;

	public void Setup(string _itemID)
	{
		itemID = _itemID;
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		taken = false;
		GetComponent<PriestItemDisplay>().RefreshDisplay(itemID);
		Color color = itemConfig.color;
		VfxCompat.SetVector4(vfx, "Color", new Vector4(color.r, color.g, color.b, color.a));
		movement.withCorridor = false;
	}

	private void Update()
	{
		if (appearDistance > 0f && base.transform.position.z < appearDistance)
		{
			parent.SetActive(value: true);
			appearDistance = 0f;
		}
		if (!movement.withCorridor && base.transform.position.z < 4f)
		{
			movement.withCorridor = true;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!taken && other.tag == "Player")
		{
			taken = true;
			movement.withCorridor = true;
			Player.GetItem(itemID);
			for (int i = 0; i < destroyedWhenTaken.Length; i++)
			{
				Object.Destroy(destroyedWhenTaken[i]);
			}
			vfx.gameObject.SetActive(value: false);
		}
	}

	public void AppearAtADistance(float distance)
	{
		parent.SetActive(value: false);
		appearDistance = distance;
	}
}
