using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BloodsplatManager : MonoBehaviour
{
	public static BloodsplatManager I;

	[SerializeField]
	private GameObject template;

	private Queue<GameObject> pool;

	[SerializeField]
	private Sprite[] sprites;

	[SerializeField]
	private Sprite[] sprites_large;

	[SerializeField]
	private float minSize;

	[SerializeField]
	private float maxSize;

	[SerializeField]
	private float minSize_large;

	[SerializeField]
	private float maxSize_large;

	private List<SpriteRenderer> activeSRs;

	public event Action<Vector3, OpponentConfig> OnSplatRequested;

	public static void RequestSplat(Vector3 position, OpponentConfig config)
	{
		I?.OnSplatRequested?.Invoke(position, config);
	}

	private void Awake()
	{
		I = this;
	}

	private void OnEnable()
	{
		OnSplatRequested += SpawnSplat;
	}

	private void OnDisable()
	{
		OnSplatRequested -= SpawnSplat;
	}

	public void Setup()
	{
		pool = new Queue<GameObject>();
		FillPool();
		activeSRs = new List<SpriteRenderer>();
		template.SetActive(value: false);
	}

	private void FillPool()
	{
		for (int i = 0; i < 100; i++)
		{
			GameObject toPool = UnityEngine.Object.Instantiate(template, base.transform);
			Pool(toPool);
		}
	}

	public void Pool(GameObject toPool)
	{
		toPool.SetActive(value: false);
		pool.Enqueue(toPool);
	}

	private GameObject Depool()
	{
		if (pool.Count < 1)
		{
			FillPool();
		}
		GameObject obj = pool.Dequeue();
		obj.SetActive(value: true);
		return obj;
	}

	private void SpawnSplat(Vector3 position, OpponentConfig config)
	{
		GameObject obj = Depool();
		SpriteRenderer componentInChildren = obj.GetComponentInChildren<SpriteRenderer>();
		obj.transform.position = position;
		obj.transform.localScale = Vector3.one * ((float)config.size * ((config.size <= 1) ? UnityEngine.Random.Range(minSize, maxSize) : UnityEngine.Random.Range(minSize_large, maxSize_large)));
		obj.transform.localEulerAngles = new Vector3(0f, UnityEngine.Random.Range(0f, 360f), 0f);
		activeSRs.Add(componentInChildren);
		componentInChildren.color = config.bloodColor;
		if (config.size > 1)
		{
			componentInChildren.sprite = sprites_large[UnityEngine.Random.Range(0, sprites_large.Length)];
		}
		else
		{
			componentInChildren.sprite = sprites[UnityEngine.Random.Range(0, sprites.Length)];
		}
	}

	public void FadeOutAllSplats()
	{
		for (int i = 0; i < activeSRs.Count; i++)
		{
			activeSRs[i].DOFade(0f, 0f);
		}
	}
}
