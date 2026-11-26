using System;
using UnityEngine;

[Serializable]
public class BulletDamageData
{
	public BulletBehavior bullet;

	public float damage;

	public float distance;

	[SerializeField]
	private float lastBulletMove;

	[SerializeField]
	private float lastMobMove;

	public void ElapseDelay(float mobMovement)
	{
		lastMobMove = mobMovement;
		lastBulletMove = bullet.CurrentSpeed() * Time.deltaTime;
		distance -= bullet.CurrentSpeed() * Time.deltaTime;
		distance += mobMovement;
	}

	public BulletDamageData(BulletBehavior _b, float _da, float _di)
	{
		bullet = _b;
		damage = _da;
		distance = _di;
	}
}
