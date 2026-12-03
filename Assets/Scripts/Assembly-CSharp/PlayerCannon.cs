using UnityEngine;
using UnityEngine.VFX;

public class PlayerCannon : MonoBehaviour
{
	[SerializeField]
	private Transform bulletSpawningPoint;

	[SerializeField]
	private Shaker gunShaker;

	[SerializeField]
	private VisualEffect ps_fire;

	[SerializeField]
	private ParticleSystem ps_holy;

	[SerializeField]
	private MeshRenderer[] mrs_guns;

	[SerializeField]
	private Material material_gun_regular;

	[SerializeField]
	private Material material_gun_bloodlust;

	[SerializeField]
	private Vector3 sideBulletSpawningPointPos;

	private bool side;

	private int barrelCount;

	public void Setup(bool _side)
	{
		side = _side;
		ps_fire.transform.localScale = Vector3.one * (side ? 0.75f : 1f);
	}

	public void SetBloodlust()
	{
		for (int i = 0; i < mrs_guns.Length; i++)
		{
			mrs_guns[i].material = material_gun_bloodlust;
		}
	}

	public void SetNormal()
	{
		for (int i = 0; i < mrs_guns.Length; i++)
		{
			mrs_guns[i].material = material_gun_regular;
		}
	}

	public void Fire()
	{
		BulletBehavior bulletBehavior = BulletManager.I.DepoolBullet();
		Vector3 vector = R.HexAngle(barrelCount);
		barrelCount = ((barrelCount < 5) ? (barrelCount + 1) : 0);
		vector *= Player.GunRadius();
		if (Player.ShootsFromPortals())
		{
			bulletBehavior.transform.position = PlayerDisplay.I.portals[Random.Range(0, PlayerDisplay.I.portals.Length)].transform.position + vector;
		}
		if (Player.ShootsFromPortals())
		{
			bulletBehavior.transform.position = PlayerDisplay.I.portals[Random.Range(0, PlayerDisplay.I.portals.Length)].transform.position + vector;
		}
		else
		{
			Vector3 position = bulletSpawningPoint.position + vector;
			if (position.z < 0.2f)
			{
				position.z = 0.1f;
			}
			bulletBehavior.transform.position = position;
		}
		if (bulletBehavior.transform.position.y <= 0.2f)
		{
			bulletBehavior.transform.position = new Vector3(bulletBehavior.transform.position.x, 0.2f, bulletBehavior.transform.position.z);
		}
		bulletBehavior.transform.eulerAngles = bulletSpawningPoint.eulerAngles + new Vector3(Random.Range(0f - Player.BulletNoise(), Player.BulletNoise()), Random.Range(0f - Player.BulletNoise(), Player.BulletNoise()), 0f);
		bulletBehavior.cannon = this;
		bulletBehavior.Setup(side);
		if (!Player.ShootsFromPortals())
		{
			VfxCompat.Play(ps_fire);
			if (bulletBehavior.holy)
			{
				ps_holy.Play();
			}
		}
		if (Player.ShadowDamageMultiplier() > 0f)
		{
			Vector3 position2 = bulletBehavior.transform.position;
			Vector3 eulerAngles = bulletBehavior.transform.eulerAngles;
			bulletBehavior = BulletManager.I.DepoolBullet();
			position2.x *= -1f;
			bulletBehavior.transform.position = position2;
			eulerAngles.y *= -1f;
			bulletBehavior.transform.eulerAngles = eulerAngles;
			bulletBehavior.cannon = this;
			bulletBehavior.Setup(side, _shadow: true);
		}
		gunShaker.StopAllShakes();
		gunShaker.Shake(R.player.gunShakeDuration, R.player.gunShakeStrength);
	}
}
