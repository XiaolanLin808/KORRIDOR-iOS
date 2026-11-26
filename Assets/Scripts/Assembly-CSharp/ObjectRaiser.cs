using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ObjectRaiser : MonoBehaviour
{
	[SerializeField]
	private GameObject bodyParent;

	[SerializeField]
	private float raisingSpeed;

	[SerializeField]
	private float loweringSpeed;

	[SerializeField]
	private float raisingDistance;

	[SerializeField]
	private float unlockDistance;

	[SerializeField]
	private Animator animator;

	private bool unlocked;

	[SerializeField]
	private float loweringAnimDelay;

	public bool raised;

	public Altar altar;

	[SerializeField]
	private Light light;

	private float lightIntensity;

	[SerializeField]
	private float lightSpeed;

	private void Start()
	{
		bodyParent.transform.localPosition = new Vector3(0f, -4f, 0f);
		lightIntensity = light.intensity;
		light.intensity = 0f;
		light.gameObject.SetActive(value: false);
	}

	public void RaiseBody()
	{
		StartCoroutine(RaisingSequence());
	}

	private IEnumerator RaisingSequence()
	{
		if (altar != null)
		{
			MainManager.I.altarRaised = true;
		}
		raised = true;
		if (animator != null)
		{
			animator.SetTrigger("raise");
			if (altar != null)
			{
				SoundManager.PlaySound("SlideStone");
			}
		}
		bodyParent.transform.DOLocalMoveY(0f, raisingSpeed);
		yield return new WaitForSeconds(raisingSpeed);
		if (OpponentsManager.I != null)
		{
			OpponentsManager.I.RefreshAllOpponentsHPDisplay();
		}
		if (!R.InTutorial())
		{
			CorridorManager.I.DimLights();
			if (light != null)
			{
				light.gameObject.SetActive(value: true);
				light.DOIntensity(lightIntensity, lightSpeed);
			}
		}
		if (altar != null)
		{
			altar.rewardDisplay.gameObject.SetActive(value: true);
			altar.rewardDisplay.DisplayAnimation();
		}
	}

	private void Unlock()
	{
		unlocked = true;
		if (altar != null)
		{
			altar.Unlock();
		}
	}

	public void LowerBody()
	{
		if (!R.InTutorial() && light != null)
		{
			light.DOIntensity(0f, loweringSpeed).OnComplete(() =>
			{
				light.gameObject.SetActive(value: false);
			});
		}
		bodyParent.transform.DOLocalMoveY(-4f, loweringSpeed).OnComplete(() =>
		{
		});
		StartCoroutine(LoweringCoroutine());
	}

	private IEnumerator LoweringCoroutine()
	{
		yield return new WaitForSeconds(loweringAnimDelay);
		if (animator != null)
		{
			animator.SetTrigger("lower");
		}
	}

	private void Update()
	{
		if (unlocked)
		{
			return;
		}
		if (raised)
		{
			if (base.transform.position.z < unlockDistance)
			{
				Unlock();
			}
		}
		else if (base.transform.position.z < raisingDistance)
		{
			RaiseBody();
		}
	}
}
