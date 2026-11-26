using System.Collections.Generic;
using UnityEngine;

public class FXPool : MonoBehaviour
{
	public List<FX> allFXs;

	public Queue<FX> pool;

	public FXConfig data;

	public int uid;

	private Vector3 hiddenPos = new Vector3(100f, 0f, 0f);

	public void Initialize(FXConfig _data)
	{
		data = _data;
		allFXs = new List<FX>();
		CreatePool();
	}

	public void CreatePool()
	{
		pool = new Queue<FX>();
		FillPool();
	}

	public void FillPool()
	{
		int poolingAmount = data.poolingAmount;
		for (int i = 0; i < poolingAmount; i++)
		{
			FX component = Object.Instantiate(data.fx, base.transform).GetComponent<FX>();
			allFXs.Add(component);
			component.pool = this;
			component.transform.position = new Vector3(100f, 0f, 0f);
			Pool(component);
		}
	}

	public void Pool(FX fx)
	{
		if (!(fx == null))
		{
			pool.Enqueue(fx);
		}
	}

	public void PoolAllFXs()
	{
		for (int i = 0; i < allFXs.Count; i++)
		{
			if (!pool.Contains(allFXs[i]))
			{
				allFXs[i].Repool();
			}
		}
	}

	public FX Depool()
	{
		if (pool.Count < 1)
		{
			FX fX = FXManager.ActiveFXFromUID(uid);
			if (fX == null)
			{
				fX = Object.Instantiate(data.fx, base.transform).GetComponent<FX>();
				fX.pool = this;
				allFXs.Add(fX);
			}
			return fX;
		}
		FX fX2 = pool.Dequeue();
		if (fX2 == null)
		{
			Debug.LogError("FX missing in " + data.fxName + " pool - instantiating");
			fX2 = Object.Instantiate(data.fx, base.transform).GetComponent<FX>();
			fX2.pool = this;
			allFXs.Add(fX2);
		}
		return fX2;
	}
}
