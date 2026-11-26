using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class BulletManager : MonoBehaviour
{
	public static BulletManager I;

	private Queue<BulletBehavior> bulletPool;

	public List<BulletBehavior> activeBullets;

	public List<BulletTrajectory> bulletTrajectories;

	public List<BulletProjectedPositionData> projectedPositions;

	[SerializeField]
	private VisualEffect aura;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		activeBullets = new List<BulletBehavior>();
		bulletTrajectories = new List<BulletTrajectory>();
		projectedPositions = new List<BulletProjectedPositionData>();
		bulletPool = new Queue<BulletBehavior>();
		for (int i = 0; i < Data.saveFile.currentGameSave.currentStage; i++)
		{
			FillBulletPool();
		}
		aura.gameObject.SetActive(value: false);
	}

	private void FillBulletPool()
	{
		for (int i = 0; i < 50; i++)
		{
			BulletBehavior component = Object.Instantiate(R.player.bulletTemplate, base.transform).GetComponent<BulletBehavior>();
			PoolBullet(component);
		}
	}

	public void PoolBullet(BulletBehavior toPool)
	{
		if (!bulletPool.Contains(toPool))
		{
			if (toPool.holy)
			{
				_ = toPool.hitOpponents.Count;
			}
			toPool.transform.parent = base.transform;
			toPool.transform.position = Vector3.one * 100f;
			bulletPool.Enqueue(toPool);
			if (activeBullets.Contains(toPool))
			{
				activeBullets.Remove(toPool);
			}
		}
	}

	public BulletBehavior DepoolBullet()
	{
		if (bulletPool.Count < 1)
		{
			FillBulletPool();
		}
		BulletBehavior bulletBehavior = bulletPool.Dequeue();
		bulletBehavior.transform.parent = null;
		if (Player.Aura() > 0f && bulletBehavior.aura == null)
		{
			bulletBehavior.aura = Object.Instantiate(aura.gameObject, bulletBehavior.transform).GetComponent<VisualEffect>();
			bulletBehavior.aura.gameObject.SetActive(value: true);
		}
		activeBullets.Add(bulletBehavior);
		return bulletBehavior;
	}

	public void RepoolAllBullets()
	{
		for (int num = activeBullets.Count - 1; num >= 0; num--)
		{
			PoolBullet(activeBullets[num]);
		}
	}

	public void BulletUpdate()
	{
		for (int i = 0; i < activeBullets.Count; i++)
		{
			activeBullets[i].BulletUpdate();
		}
		TrajectoryUpdate();
	}

	public void DetermineTrajectoriesActivity()
	{
		for (int i = 0; i < bulletTrajectories.Count; i++)
		{
			for (int j = 0; j < activeBullets.Count; j++)
			{
				if (activeBullets[j].trajectory.RoughlyEquals(bulletTrajectories[i]))
				{
					bulletTrajectories[i].active = true;
					break;
				}
			}
		}
	}

	public void TrajectoryUpdate()
	{
		for (int num = bulletTrajectories.Count - 1; num >= 0; num--)
		{
			bulletTrajectories[num].timer -= Time.deltaTime;
			if (bulletTrajectories[num].timer <= 0f)
			{
				bulletTrajectories.RemoveAt(num);
			}
			else
			{
				bulletTrajectories[num].active = false;
			}
		}
	}

	public BulletTrajectory FindTrajectory(Vector2 origin, bool side, Vector2 proj, float size)
	{
		for (int i = 0; i < bulletTrajectories.Count; i++)
		{
			if (bulletTrajectories[i].RoughlyEquals(origin, side, proj, size))
			{
				bulletTrajectories[i].timer = 0.3f;
				return bulletTrajectories[i];
			}
		}
		BulletTrajectory bulletTrajectory = new BulletTrajectory(origin, side, proj, size);
		bulletTrajectories.Add(bulletTrajectory);
		return bulletTrajectory;
	}

	public BulletProjectedPositionData FindProjectedPosition(float xPos, float yEuler)
	{
		for (int i = 0; i < projectedPositions.Count; i++)
		{
			if (!(projectedPositions[i].yEuler - 0.1f > yEuler) && !(projectedPositions[i].yEuler + 0.1f < yEuler))
			{
				return projectedPositions[i];
			}
		}
		BulletProjectedPositionData bulletProjectedPositionData = new BulletProjectedPositionData(xPos, yEuler);
		projectedPositions.Add(bulletProjectedPositionData);
		return bulletProjectedPositionData;
	}
}
