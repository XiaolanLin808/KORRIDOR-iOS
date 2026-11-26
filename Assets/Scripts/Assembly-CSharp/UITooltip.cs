using UnityEngine;

public class UITooltip : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private GameObject demoParent;

	private void Awake()
	{
		parent.SetActive(value: false);
		if ((bool)demoParent)
		{
			demoParent.SetActive(value: false);
		}
	}

	public void Hover()
	{
		if ((bool)demoParent && R.gs.gameMode == GameMode.demo)
		{
			demoParent.SetActive(value: true);
		}
		else
		{
			parent.SetActive(value: true);
		}
	}

	public void StopHovering()
	{
		parent.SetActive(value: false);
		if ((bool)demoParent)
		{
			demoParent.SetActive(value: false);
		}
	}
}
