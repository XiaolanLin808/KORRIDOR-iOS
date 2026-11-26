using System.Collections.Generic;
using UnityEngine;

public class OpponentPool : MonoBehaviour
{
	public Queue<OpponentBehavior> pool;

	public OpponentConfig config;

	public void Initialize(OpponentConfig _config)
	{
		config = _config;
		CreatePool();
	}

	public void CreatePool()
	{
		pool = new Queue<OpponentBehavior>();
		FillPool();
	}

	public void FillPool()
	{
		for (int i = 0; i < config.poolingAmount; i++)
		{
			OpponentBehavior component = Object.Instantiate(config.prefab, base.transform).GetComponent<OpponentBehavior>();
			component.pool = this;
			Pool(component);
		}
	}

	public void Pool(OpponentBehavior opponent)
	{
		opponent.transform.parent = base.transform;
		opponent.transform.position = new Vector3(30f, 0f, 0f);
		opponent.gameObject.SetActive(value: false);
		pool.Enqueue(opponent);
	}

	public OpponentBehavior Depool()
	{
		if (pool.Count < 1)
		{
			FillPool();
		}
		OpponentBehavior opponentBehavior = pool.Dequeue();
		opponentBehavior.gameObject.SetActive(value: true);
		return opponentBehavior;
	}
}
