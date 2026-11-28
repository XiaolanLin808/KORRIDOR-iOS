using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class ShadowDisplay : MonoBehaviour
{
	public static ShadowDisplay I;

	public GameObject shadow;

	[SerializeField]
	private Animator anim_shadow;

	[SerializeField]
	private GameObject mainCannon;

	[SerializeField]
	private List<GameObject> cannons;

	[SerializeField]
	private PlayerLaser mainLaser;

	[SerializeField]
	private List<PlayerLaser> lasers;

	[SerializeField]
	private Transform sideCannonsParent;

	[SerializeField]
	private Transform sideLasersParent;

	[SerializeField]
	private GameObject holyHammer;

	[SerializeField]
	private GameObject holyBashOutline;

	[SerializeField]
	private GameObject holyBashOutline_cross;

	[SerializeField]
	private GameObject holyBash;

	[SerializeField]
	private GameObject holyBash_cross;

	[SerializeField]
	private VisualEffect vfx_holybash;

	[SerializeField]
	private VisualEffect vfx_holybash_cross;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		cannons = new List<GameObject>();
		cannons.Add(mainCannon);
		lasers = new List<PlayerLaser>();
		lasers.Add(mainLaser);
		RefreshSideCannons();
		holyHammer.SetActive(value: false);
	}

	public void RefreshSideCannons()
	{
		while (cannons.Count < 1 + Player.SideCannonsPairAmount() * 2)
		{
			GameObject gameObject = Object.Instantiate(mainCannon, sideCannonsParent);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			cannons.Add(gameObject);
			PlayerLaser component = Object.Instantiate(mainLaser.gameObject, sideLasersParent).GetComponent<PlayerLaser>();
			component.transform.localScale = Vector3.one;
			component.transform.localPosition = Vector3.zero;
			lasers.Add(component);
		}
		if (Player.SideCannonsPairAmount() > 0)
		{
			for (int i = 1; i <= Player.SideCannonsPairAmount(); i++)
			{
				cannons[i * 2 - 1].transform.localEulerAngles = new Vector3(0f, Player.SideCannonSpread() * (float)i, 0f);
				cannons[i * 2].transform.localEulerAngles = new Vector3(0f, (0f - Player.SideCannonSpread()) * (float)i, 0f);
				lasers[i * 2 - 1].transform.localEulerAngles = new Vector3(0f, Player.SideCannonSpread() * (float)i, 0f);
				lasers[i * 2].transform.localEulerAngles = new Vector3(0f, (0f - Player.SideCannonSpread()) * (float)i, 0f);
			}
		}
		if (cannons.Count > 1 + Player.SideCannonsPairAmount() * 2)
		{
			for (int num = cannons.Count - 1; num >= 1 + Player.SideCannonsPairAmount() * 2; num--)
			{
				GameObject obj = cannons[num];
				cannons.RemoveAt(num);
				Object.Destroy(obj.gameObject);
			}
			for (int num2 = lasers.Count - 1; num2 >= 1 + Player.SideCannonsPairAmount() * 2; num2--)
			{
				PlayerLaser playerLaser = lasers[num2];
				lasers.RemoveAt(num2);
				Object.Destroy(playerLaser.gameObject);
			}
		}
	}

	public void DisplayUpdate()
	{
		if (!shadow.activeInHierarchy)
		{
			shadow.SetActive(value: true);
			RefreshSideCannons();
		}
		Vector3 position = PlayerMovement.I.transform.position;
		position.x *= -1f;
		shadow.transform.position = position;
		anim_shadow.SetFloat("WalkIndex", PlayerAnimation.I.animator.GetFloat("WalkIndex"));
		anim_shadow.SetBool("walking", PlayerAnimation.I.animator.GetBool("walking"));
		if ((float)Player.HolyBashAmount() <= 0f || MainManager.I.altarRaised || PlayerWeapon.I.preventShooting)
		{
			holyBashOutline.SetActive(value: false);
			holyBashOutline_cross.gameObject.SetActive(value: false);
			holyBash.gameObject.SetActive(value: false);
			holyBash_cross.gameObject.SetActive(value: false);
		}
		else if ((bool)MainManager.I)
		{
			holyBash.gameObject.SetActive(value: true);
			holyBash_cross.gameObject.SetActive(Player.WiderHolyBash());
			if (Player.holyCharges > 0)
			{
				holyBashOutline.SetActive(value: true);
				holyBashOutline_cross.gameObject.SetActive(Player.WiderHolyBash());
			}
			else
			{
				holyBashOutline.SetActive(value: false);
				holyBashOutline_cross.gameObject.SetActive(value: false);
			}
		}
		holyHammer.SetActive(Player.HolyEffectOn() && Player.HolyHammerDamage() > 0f);
		holyHammer.transform.localScale = Vector3.one * Player.HolyHammerSize();
	}

	public void HolyBash()
	{
		VfxCompat.Play(vfx_holybash);
		if (Player.WiderHolyBash())
		{
			VfxCompat.Play(vfx_holybash_cross);
		}
	}

	public void HideUpdate()
	{
		shadow.SetActive(value: false);
	}

	public void FireLasers()
	{
		for (int i = 0; i < lasers.Count; i++)
		{
			lasers[i].Strike(i > 0);
		}
	}
}
