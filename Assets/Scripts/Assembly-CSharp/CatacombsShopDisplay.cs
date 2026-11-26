using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class CatacombsShopDisplay : MonoBehaviour
{
	private CatacombsInteractionManager_Shop shopManager;

	[SerializeField]
	private SkinnedMeshRenderer[] mrs_gems;

	[SerializeField]
	private GameObject displayTemplate;

	[SerializeField]
	private GameObject displayParent;

	private List<ShopOfferingDisplay> displays = new List<ShopOfferingDisplay>();

	[SerializeField]
	private float displayDistance;

	[SerializeField]
	private Transform[] offeringPositions;

	public bool displaysGems;

	public bool playsPutDownSound;

	[SerializeField]
	private UnityEvent OnShopDeployed;

	[SerializeField]
	private UnityEvent OnShopRerolled;

	[SerializeField]
	private string deploySound;

	[SerializeField]
	private float rerollDelay;

	private float offeringScale;

	public bool inSequence;

	public bool puff;

	[SerializeField]
	private float displaysAssignmentDelay;

	private void Awake()
	{
		shopManager = base.transform.parent.GetComponentInParent<CatacombsInteractionManager_Shop>();
		displayTemplate.SetActive(value: false);
		offeringScale = displayTemplate.transform.localScale.x;
	}

	private void Update()
	{
		if (displaysGems)
		{
			DisplayGems();
		}
	}

	public void RerollSequence()
	{
		StartCoroutine(RerollCoroutine());
	}

	private IEnumerator RerollCoroutine()
	{
		inSequence = true;
		for (int i = 0; i < displays.Count; i++)
		{
			displays[i].transform.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack);
		}
		yield return new WaitForSeconds(0.15f);
		OnShopRerolled.Invoke();
		yield return new WaitForSeconds(0.15f);
		for (int j = 0; j < displays.Count; j++)
		{
			displays[j].gameObject.SetActive(value: false);
			displays[j].transform.localScale = Vector3.one * offeringScale;
		}
		yield return new WaitForSeconds(rerollDelay);
		Deploy();
	}

	public void Deploy()
	{
		DisplayGems();
		int count = shopManager.currentOfferings.Count;
		for (int i = 0; i < count; i++)
		{
			if (displays.Count <= i)
			{
				displays.Add(Object.Instantiate(displayTemplate, displayParent.transform).GetComponent<ShopOfferingDisplay>());
				displays[i].currentItem = null;
			}
			displays[i].gameObject.SetActive(value: true);
		}
		if (displays.Count > count)
		{
			for (int j = count; j < displays.Count; j++)
			{
				displays[j].gameObject.SetActive(value: false);
				displays[j].currentItem = null;
			}
		}
		OnShopDeployed.Invoke();
		AssignDisplaysToPositions();
		AssignConfigsToDisplays();
		if (deploySound != "")
		{
			SoundManager.PlaySound(deploySound);
		}
	}

	private void DisplayGems()
	{
		if (displaysGems)
		{
			for (int i = 0; i < shopManager.requirementCount; i++)
			{
				mrs_gems[i].material = shopManager.currentGems[i].material;
			}
		}
	}

	private void AssignDisplaysToPositions()
	{
		for (int i = 0; i < displays.Count; i++)
		{
			if (offeringPositions.Length >= i)
			{
				displays[i].transform.position = offeringPositions[i].transform.position;
				displays[i].transform.eulerAngles = offeringPositions[i].transform.eulerAngles;
				if (displays[i].currentItem != null && displays[i].currentItem.putDownSoundName != "" && playsPutDownSound)
				{
					SoundManager.PlaySound(displays[i].currentItem.putDownSoundName);
				}
			}
			else
			{
				displays[i].transform.position = offeringPositions[0].transform.position + new Vector3(i - offeringPositions.Length, 0f, 0f);
			}
		}
	}

	private void AssignConfigsToDisplays()
	{
		StartCoroutine(AssignConfigsToDisplaysCoroutine());
	}

	private IEnumerator AssignConfigsToDisplaysCoroutine()
	{
		inSequence = true;
		List<ItemConfig> list = new List<ItemConfig>();
		for (int i = 0; i < displays.Count; i++)
		{
			if (displays[i].currentItem != null)
			{
				if (shopManager.currentOfferings.Contains(displays[i].currentItem))
				{
					list.Add(displays[i].currentItem);
				}
				else
				{
					displays[i].currentItem = null;
				}
			}
		}
		for (int j = 0; j < displays.Count; j++)
		{
			if (!displays[j].gameObject.activeInHierarchy)
			{
				continue;
			}
			if (displays[j].currentItem == null)
			{
				for (int k = 0; k < shopManager.currentOfferings.Count; k++)
				{
					if (!list.Contains(shopManager.currentOfferings[k]))
					{
						displays[j].currentItem = shopManager.currentOfferings[k];
						list.Add(shopManager.currentOfferings[k]);
						break;
					}
					if (shopManager.currentOfferings[k].offeringAmount <= 1)
					{
						continue;
					}
					bool flag = false;
					int num = 0;
					for (int l = 0; l < list.Count; l++)
					{
						if (list[l].ItemId == shopManager.currentOfferings[k].ItemId)
						{
							num++;
						}
					}
					if (num >= shopManager.currentOfferings[k].offeringAmount)
					{
						flag = true;
					}
					if (!flag)
					{
						displays[j].currentItem = shopManager.currentOfferings[k];
						list.Add(shopManager.currentOfferings[k]);
						break;
					}
				}
			}
			displays[j].DisplayConfig();
			if (displaysAssignmentDelay > 0f)
			{
				displays[j].transform.localScale = Vector3.zero;
			}
		}
		if (displaysAssignmentDelay > 0f)
		{
			for (int m = 0; m < displays.Count; m++)
			{
				if (displays[m].currentItem != null)
				{
					displays[m].transform.DOScale(Vector3.one * offeringScale, 0.09f);
					if (displays[m].currentItem.putDownSoundName != "")
					{
						SoundManager.PlaySoundAtPosition(displays[m].currentItem.putDownSoundName, displays[m].transform.position);
					}
					if (puff)
					{
						FXManager.PlayFX("Puff", displays[m].transform.position);
					}
					yield return new WaitForSeconds(displaysAssignmentDelay);
				}
			}
		}
		yield return new WaitForSeconds(0.7f);
		inSequence = false;
	}

	public void Clear()
	{
		for (int i = 0; i < displays.Count; i++)
		{
			displays[i].gameObject.SetActive(value: false);
		}
	}
}
