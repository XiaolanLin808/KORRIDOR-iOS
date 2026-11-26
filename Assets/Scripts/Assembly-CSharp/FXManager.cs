using System.Collections.Generic;
using UnityEngine;

public static class FXManager
{
	public static FXPool[] fxPools;

	public static List<FX> activeFXs;

	private static Dictionary<string, int> poolIndexByName = new Dictionary<string, int>();

	private static FX depooled;

	private static FX_TextMessage tm;

	private static FX_UI_TextMessage tm_ui;

	private static FX playedFX;

	public static void Initialize()
	{
		GameObject gameObject = new GameObject("FXPoolParent");
		Object.DontDestroyOnLoad(gameObject);
		fxPools = new FXPool[R.fx.fxDatas.Length];
		for (int i = 0; i < R.fx.fxDatas.Length; i++)
		{
			GameObject gameObject2 = new GameObject("FXPool_" + R.fx.fxDatas[i].fxName);
			gameObject2.transform.parent = gameObject.transform;
			FXPool fXPool = gameObject2.AddComponent<FXPool>();
			fXPool.Initialize(R.fx.fxDatas[i]);
			fXPool.uid = i;
			fxPools[i] = fXPool;
			poolIndexByName.Add(R.fx.fxDatas[i].fxName, i);
		}
		activeFXs = new List<FX>();
	}

	public static void ManageLevelExclusiveFXs()
	{
		for (int i = 0; i < fxPools.Length; i++)
		{
			if (fxPools[i].data.exclusiveLevel >= 0)
			{
				if (!MainManager.I)
				{
					fxPools[i].gameObject.SetActive(value: false);
				}
				else
				{
					fxPools[i].gameObject.SetActive(R.fx.fxDatas[i].exclusiveLevel == Data.saveFile.currentGameSave.currentLevel);
				}
			}
		}
	}

	public static void FXUpdate()
	{
		for (int i = 0; i < activeFXs.Count; i++)
		{
			activeFXs[i].UpdateFX();
		}
	}

	private static FXPool FindPool(string fxName)
	{
		return fxPools[poolIndexByName[fxName]];
	}

	public static FX PlayFX(string fxName, Vector3 _position)
	{
		if (FindPool(fxName) == null)
		{
			return null;
		}
		return PlayFXFromPool(FindPool(fxName), _position);
	}

	public static FX PrepareFX(string fxName, Vector3 _position)
	{
		if (FindPool(fxName) == null)
		{
			return null;
		}
		depooled = FindPool(fxName).Depool();
		depooled.transform.position = _position;
		activeFXs.Add(depooled);
		return depooled;
	}

	public static FX PlayParentedFX(string fxName, Vector3 _position, Transform _parent)
	{
		return PlayFXFromPool(FindPool(fxName), _position, _parent);
	}

	public static void PlayTextMessage(string fxName, Vector3 _position, Transform _parent, string text, Color color, float size, float multiplier = 1f)
	{
		tm = PlayFXFromPool(FindPool(fxName), _position, _parent) as FX_TextMessage;
		tm.Setup(text, color, size, multiplier);
	}

	public static FX_UI_TextMessage PlayUITextMessage(string fxName, Vector3 _position, Transform _parent, string text, Color color, float size)
	{
		tm_ui = PlayFXFromPool(FindPool(fxName), _position, _parent) as FX_UI_TextMessage;
		tm_ui.Setup(text, color, size);
		return tm_ui;
	}

	private static FX PlayFXFromPool(FXPool pool, Vector3 _position, Transform _parent = null)
	{
		playedFX = pool.Depool();
		if (!playedFX)
		{
			return null;
		}
		playedFX.transform.position = _position;
		playedFX.parented = _parent != null;
		playedFX.followedParent = _parent;
		playedFX.transform.rotation = Quaternion.identity;
		if (!activeFXs.Contains(playedFX))
		{
			activeFXs.Add(playedFX);
		}
		playedFX.Play();
		return playedFX;
	}

	public static void StopAllFXs()
	{
		for (int i = 0; i < fxPools.Length; i++)
		{
			fxPools[i].PoolAllFXs();
		}
	}

	public static void RemoveAllDamageZones()
	{
		for (int num = activeFXs.Count - 1; num >= 0; num--)
		{
			if (activeFXs[num] is DamageZone)
			{
				activeFXs[num].Repool();
			}
		}
	}

	public static FX ActiveFXFromUID(int uid)
	{
		for (int i = 0; i < activeFXs.Count; i++)
		{
			if (activeFXs[i].pool.uid == uid)
			{
				return activeFXs[i];
			}
		}
		return null;
	}
}
