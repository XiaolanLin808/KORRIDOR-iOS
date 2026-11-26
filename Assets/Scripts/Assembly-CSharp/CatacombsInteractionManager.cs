using UnityEngine;
using UnityEngine.Rendering;

public class CatacombsInteractionManager : MonoBehaviour
{
	[SerializeField]
	private CorridorLightConfig lightConfig;

	public VolumeProfile postProfile;

	public CameraModeConfig cameraMode;

	[SerializeField]
	private GameObject parent;

	public GameObject playerDummy;

	public GameObject alternateDummy;

	public bool deployed;

	public int associatedLevel;

	private CatacombsDoor[] doors;

	public int ambianceID;

	public void Deactivate()
	{
		parent.SetActive(value: false);
	}

	public virtual void Activate(bool alternatePlacement = false)
	{
		parent.SetActive(value: true);
		CorridorManager.I.SwitchVolumeProfile(postProfile);
		if (playerDummy != null)
		{
			GameObject gameObject = null;
			if (alternatePlacement && (bool)alternateDummy)
			{
				PlayerDisplay.I.transform.position = alternateDummy.transform.position;
				PlayerDisplay.I.transform.eulerAngles = alternateDummy.transform.eulerAngles;
				gameObject = alternateDummy.GetComponentInChildren<ClickableObject>().gameObject;
			}
			else
			{
				PlayerDisplay.I.transform.position = playerDummy.transform.position;
				PlayerDisplay.I.transform.eulerAngles = playerDummy.transform.eulerAngles;
				gameObject = playerDummy.GetComponentInChildren<ClickableObject>().gameObject;
			}
			gameObject.transform.parent = parent.transform;
			playerDummy.SetActive(value: false);
			if ((bool)alternateDummy)
			{
				alternateDummy.SetActive(value: false);
			}
		}
		doors = GetComponentsInChildren<CatacombsDoor>();
		CatacombsDoor[] array = doors;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Setup();
		}
	}

	public CorridorLightConfig LightConfig()
	{
		if (this is CatacombsInteractionManager_LevelDoor)
		{
			return R.ls.levels[associatedLevel].lightConfig_catacombs;
		}
		return lightConfig;
	}

	public virtual void InteractionUpdate()
	{
	}

	public virtual void TryOfferItem(string itemConfig)
	{
	}

	public virtual void TryOfferMark()
	{
	}
}
