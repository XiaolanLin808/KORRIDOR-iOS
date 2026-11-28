using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.VFX;

public class PlayerDisplay : MonoBehaviour
{
	public static PlayerDisplay I;

	[SerializeField]
	private BoxCollider col;

	[Space]
	[Header("BODY")]
	[SerializeField]
	private SkinnedMeshRenderer[] skinnedMR_bodyParts;

	[SerializeField]
	private SkinnedMeshRenderer[] skinnedMRs_tabard;

	public GameObject leftShoulder;

	public GameObject rightShoulder;

	[SerializeField]
	private Transform leftShoulderT;

	[SerializeField]
	private Transform rightShoulderT;

	[SerializeField]
	private GameObject book;

	[SerializeField]
	private GameObject bookBone;

	[SerializeField]
	private GameObject chains;

	[SerializeField]
	private GameObject modelScaleParent;

	public Shaker upperBodyShaker;

	[Space]
	[Header("GUN")]
	[SerializeField]
	private GameObject gunModel;

	[SerializeField]
	private MeshRenderer[] mrs_guns;

	[Space]
	[SerializeField]
	private Transform bulletSpawningPointParent;

	[SerializeField]
	private float bulletSpawningPointLengthMultiplier;

	[Space]
	[SerializeField]
	private Transform followedParentParent;

	[SerializeField]
	private Transform barrelParent;

	[SerializeField]
	private float barrelSpinningSpeedMultiplier;

	[Space]
	[SerializeField]
	private Transform lengthParent;

	[SerializeField]
	private float lengthMultiplier;

	[Space]
	[SerializeField]
	private Transform radiusParent;

	[Space]
	[SerializeField]
	private Transform damageScaleParent;

	[SerializeField]
	private float damageScaleMultiplier;

	[Space]
	[SerializeField]
	private GameObject focusObject;

	[SerializeField]
	private Transform laserParent;

	public Shaker gunShaker;

	[SerializeField]
	private Transform upDownParent;

	[SerializeField]
	private GameObject gunDummy;

	[Header("SIDE CANNONS")]
	[SerializeField]
	private GameObject sideCannonTemplate;

	[SerializeField]
	private List<GameObject> sideCannons;

	[SerializeField]
	private Transform sideCannonsParent;

	[Space]
	[SerializeField]
	private GameObject auraGun;

	[Header("BURST")]
	[SerializeField]
	private GameObject burstCircleTemplate;

	[SerializeField]
	private List<MeshRenderer> burstCircles;

	[SerializeField]
	private Transform burstCirclesParent;

	[SerializeField]
	private float burstCirclesOffset;

	[SerializeField]
	private float burstCirclesMaxLength;

	[Space]
	[Header("FEEDBACK")]
	[SerializeField]
	private DiegeticItemDisplay gemDisplay;

	[SerializeField]
	private Animator itemFeedbackAnimator;

	[Space]
	[Header("EFFECTS")]
	[SerializeField]
	private GameObject[] silverBulletCounters;

	[Header("NEGATIVE EFFECTS")]
	[SerializeField]
	private GameObject fire;

	[SerializeField]
	private GameObject plague;

	[SerializeField]
	private GameObject oil;

	[SerializeField]
	private GameObject fire_o;

	private float lastDamageZoneT;

	[SerializeField]
	private GameObject stunDisplay;

	[Header("EPIPHANY & HOLY")]
	[SerializeField]
	private GameObject aureola;

	[SerializeField]
	private Light epiphanyLight;

	[SerializeField]
	private float epiphanyLightIntensity;

	[Header("EPIPHANY & HOLY")]
	[SerializeField]
	private GameObject holyBookHighlight;

	[SerializeField]
	private float holyLightIntensity;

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

	[Header("BLOODLUST")]
	[SerializeField]
	private GameObject bloodlustParent;

	[SerializeField]
	private GameObject bloodBandana;

	[SerializeField]
	private GameObject bloodlustRange;

	[SerializeField]
	private GameObject bloodlustOverlay;

	[SerializeField]
	private SpriteRenderer bloodlustPentagram;

	private bool bloodlust;

	[SerializeField]
	private SpriteRenderer sr_bloodlustRange;

	[SerializeField]
	private Color bloodlustRangeColor_inactive;

	[SerializeField]
	private Color bloodlustRangeColor_active;

	[SerializeField]
	private Transform bloodlustBlood;

	[SerializeField]
	private SpriteRenderer sr_bloodlustBlood;

	[SerializeField]
	private VisualEffect vfx_batHeal;

	[Header("OTHER EFFECTS")]
	[SerializeField]
	private VisualEffect vfx_gem;

	[SerializeField]
	private VisualEffect vfx_rune;

	[SerializeField]
	private GameObject portalsParent;

	public GameObject[] portals;

	[SerializeField]
	private GameObject parisKey;

	[SerializeField]
	private GameObject avignonKey;

	[SerializeField]
	private GameObject constantinopleKey;

	[SerializeField]
	private GameObject maltaKey;

	[SerializeField]
	private GameObject divineShield;

	[SerializeField]
	private VisualEffect scrollBurn;

	[SerializeField]
	private MeshRenderer[] bossScrolls;

	private Tween shootTween;

	[SerializeField]
	private Transform backGunParent;

	[SerializeField]
	private GameObject bookNotification;

	[SerializeField]
	private GameObject abbotHat;

	[SerializeField]
	private GameObject crown;

	[SerializeField]
	private MeshRenderer mr_crown;

	[SerializeField]
	private Material mat_bronze;

	[SerializeField]
	private Material mat_silver;

	[SerializeField]
	private Material mat_gold;

	public bool hasAureola;

	private bool tweeningLight;

	private Vector3 updownpos;

	private MeshRenderer[] mrs_sidecannons;

	private Tween bloodlustTween;

	[SerializeField]
	private Vector3 barrelEul;

	private void Awake()
	{
		I = this;
		epiphanyLight.intensity = 0f;
		for (int i = 0; i < silverBulletCounters.Length; i++)
		{
			silverBulletCounters[i].SetActive(value: false);
		}
		burstCircles = new List<MeshRenderer>();
		burstCircles.Add(burstCircleTemplate.GetComponent<MeshRenderer>());
		sideCannons = new List<GameObject>();
		sideCannonTemplate.SetActive(value: false);
		bloodlustPentagram.DOFade(0f, 0f);
		sr_bloodlustBlood.DOFade(0f, 0f);
		barrelEul = barrelParent.eulerAngles;
	}

	private void Start()
	{
		R.InTutorial();
		aureola.SetActive(value: false);
		bloodBandana.SetActive(value: false);
		bloodlustOverlay.SetActive(value: false);
		bloodlustRange.SetActive(value: false);
		holyHammer.SetActive(value: false);
		holyBashOutline.SetActive(value: false);
		holyBashOutline_cross.SetActive(value: false);
		holyBash.SetActive(value: false);
		holyBash_cross.SetActive(value: false);
		oil.SetActive(value: false);
		plague.SetActive(value: false);
		fire.SetActive(value: false);
		fire_o.SetActive(value: false);
		stunDisplay.SetActive(value: false);
		holyBookHighlight.SetActive(value: false);
		bookNotification.SetActive(value: false);
		if (Data.saveFile.sawLight)
		{
			for (int i = 0; i < skinnedMR_bodyParts.Length; i++)
			{
				skinnedMR_bodyParts[i].material = R.graphic.mat_playersun;
			}
		}
		for (int j = 0; j < bossScrolls.Length; j++)
		{
			bossScrolls[j].gameObject.SetActive(value: false);
		}
		if ((bool)CatacombsManager.I)
		{
			gunModel.transform.parent = backGunParent;
			gunModel.transform.localPosition = Vector3.zero;
			gunModel.transform.localEulerAngles = Vector3.zero;
		}
	}

	public void DisplayUpdate()
	{
		if (MainManager.I != null && MainManager.I.leavingScene)
		{
			return;
		}
		bookBone.transform.localScale = Vector3.one * (R.player.baseHolyCooldown / (R.player.baseHolyCooldown / (1f + Player.TotalAmountFromBonusType(BonusType.holyCooldown) / 333f)));
		for (int i = 0; i < skinnedMR_bodyParts.Length; i++)
		{
			skinnedMR_bodyParts[i].material.SetFloat("_BloodlustStrength", bloodlust ? 1f : 0f);
			skinnedMR_bodyParts[i].material.SetFloat("_HolyStrength", Player.HolyEffectOn() ? 1f : 0f);
			skinnedMR_bodyParts[i].material.SetFloat("_RevengeStrength", (Player.RevengeMultiplier() > 0f) ? 1f : 0f);
		}
		switch (Data.saveFile.championTier)
		{
		case 0:
			crown.SetActive(value: false);
			break;
		case 1:
			crown.SetActive(value: true);
			mr_crown.material = mat_bronze;
			break;
		case 2:
			crown.SetActive(value: true);
			mr_crown.material = mat_silver;
			break;
		case 3:
			crown.SetActive(value: true);
			mr_crown.material = mat_gold;
			break;
		}
		bool flag = false;
		if ((bool)MainManager.I)
		{
			switch (MainManager.I.gameState)
			{
			case GameState.win:
			{
				bloodBandana.SetActive(value: false);
				aureola.SetActive(value: false);
				for (int k = 0; k < 4; k++)
				{
					silverBulletCounters[k].SetActive(value: false);
				}
				bloodlustRange.SetActive(value: false);
				bloodlustOverlay.SetActive(value: false);
				oil.SetActive(value: false);
				plague.SetActive(value: false);
				fire.SetActive(value: false);
				fire_o.SetActive(value: false);
				stunDisplay.SetActive(value: false);
				divineShield.SetActive(value: false);
				break;
			}
			case GameState.play:
			case GameState.boss:
				flag = true;
				if (Player.SilverBulletDamage() > 0f)
				{
					int num = 0;
					num = PlayerWeapon.I.silverBulletCount + 1;
					if (num >= 4)
					{
						num = 0;
					}
					for (int j = 0; j < 4; j++)
					{
						silverBulletCounters[j].SetActive(num >= j);
					}
				}
				fire.SetActive((Player.damageZoneDamage > 0f || Player.damageZoneT > 0f) && Player.lastDamageZoneType == DamageType.fire && Data.saveFile.currentGameSave.currentLevel != 5 && !Player.CantTakeDamageZone());
				fire_o.SetActive((Player.damageZoneDamage > 0f || Player.damageZoneT > 0f) && Player.lastDamageZoneType == DamageType.fire && Data.saveFile.currentGameSave.currentLevel == 5 && !Player.CantTakeDamageZone());
				plague.SetActive((Player.damageZoneDamage > 0f || Player.damageZoneT > 0f) && Player.lastDamageZoneType == DamageType.plague && !Player.CantTakeDamageZone());
				oil.SetActive(PlayerMovement.I.oil > 0f && !Player.CantBeStunnedOrSlowed());
				stunDisplay.SetActive(PlayerMovement.I.stun > 0f && !Player.CantBeStunnedOrSlowed());
				break;
			case GameState.choosePermanentRune:
				oil.SetActive(value: false);
				plague.SetActive(value: false);
				fire.SetActive(value: false);
				fire_o.SetActive(value: false);
				stunDisplay.SetActive(value: false);
				divineShield.SetActive(value: false);
				break;
			}
		}
		if (flag)
		{
			updownpos.z = -0.1f + Mathf.PingPong(Time.time / 9f, 0.075f);
			updownpos.y = Mathf.PingPong(Time.time / 9f, 0.1f);
			upDownParent.transform.localPosition = updownpos;
		}
		else
		{
			upDownParent.transform.localPosition = Vector3.zero;
		}
		DisplayWeaponAndBodyMorphs();
		aureola.SetActive(hasAureola);
		bloodBandana.SetActive(Player.lifesteal.Count > 0);
		bloodlustOverlay.SetActive(Player.BloodlustOn());
		bloodlustRange.SetActive(Player.HasBloodEffect() && (bool)MainManager.I);
		holyBookHighlight.SetActive(Player.HolyEffectOn());
		holyHammer.SetActive(Player.HolyEffectOn() && Player.HolyHammerDamage() > 0f);
		holyHammer.transform.localScale = Vector3.one * Player.HolyHammerSize();
		modelScaleParent.transform.localScale = Vector3.one * Player.BodySize();
		col.size = new Vector3(0.5f * Player.BodySize(), 1f, 1f);
		bloodlustParent.transform.localScale = Vector3.one * Player.BloodlustRange();
		divineShield.SetActive(Player.invincible);
		parisKey.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_clermontParis));
		avignonKey.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_lyonToAvignon));
		constantinopleKey.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_antiochToIstanbul));
		maltaKey.SetActive(Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.key_lisbonToMalta));
		if (Data.saveFile.currentGameSave.bossScrolls.Count > 0 || bossScrolls[0].gameObject.activeInHierarchy)
		{
			for (int l = 0; l < bossScrolls.Length; l++)
			{
				if (l < Data.saveFile.currentGameSave.bossScrolls.Count)
				{
					bossScrolls[l].gameObject.SetActive(value: true);
				}
				else
				{
					bossScrolls[l].gameObject.SetActive(value: false);
				}
			}
		}
		float num2 = 0.85f;
		if (Player.Armor() > 0f)
		{
			num2 = 0.9f;
			if (Player.Armor() > 10f)
			{
				num2 = 1f;
				if (Player.Armor() > 30f)
				{
					num2 = 1.1f;
					if (Player.Armor() > 70f)
					{
						num2 = 1.15f;
						if (Player.Armor() > 120f)
						{
							num2 = 1.18f;
							if (Player.Armor() > 200f)
							{
								num2 = 1.22f;
								if (Player.Armor() > 400f)
								{
									num2 = 1.26f;
									if (Player.Armor() > 800f)
									{
										num2 = 1.3f;
										if (Player.Armor() > 2000f)
										{
											num2 = 1.33f;
											if (Player.Armor() > 10000f)
											{
												num2 = 1.36f;
												if (Player.Armor() > 50000f)
												{
													num2 = 1.39f;
													if (Player.Armor() > 100000f)
													{
														num2 = 1.4f;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		leftShoulderT.localScale = Vector3.one * num2;
		rightShoulderT.localScale = Vector3.one * num2;
		if ((bool)PlayerWeapon.I && !PlayerWeapon.I.preventShooting)
		{
			gunDummy.SetActive(value: false);
		}
		if ((bool)OpponentsManager.I)
		{
			if (MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss)
			{
				focusObject.SetActive(Player.FocusDamage() > 0f);
				laserParent.gameObject.SetActive(OpponentsManager.I.currentFocusTarget != null && !MainManager.I.altarRaised);
				if (OpponentsManager.I.currentFocusTarget != null)
				{
					laserParent.transform.DOScale(new Vector3(1f, 1f, OpponentsManager.I.currentFocusTarget.transform.position.z - focusObject.transform.position.z + 0.4f), 0.1f);
				}
			}
			else
			{
				laserParent.gameObject.SetActive(value: false);
				focusObject.SetActive(value: false);
			}
		}
		else
		{
			focusObject.SetActive(value: false);
			laserParent.gameObject.SetActive(value: false);
		}
		if ((bool)MainManager.I)
		{
			if ((float)Player.HolyBashAmount() <= 0f || MainManager.I.altarRaised || PlayerWeapon.I.preventShooting || (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss))
			{
				holyBashOutline.SetActive(value: false);
				holyBashOutline_cross.gameObject.SetActive(value: false);
				holyBash.gameObject.SetActive(value: false);
				holyBash_cross.gameObject.SetActive(value: false);
			}
			else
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
		}
		else
		{
			holyBashOutline.SetActive(value: false);
			holyBashOutline_cross.gameObject.SetActive(value: false);
			holyBash.gameObject.SetActive(value: false);
			holyBash_cross.gameObject.SetActive(value: false);
		}
		sr_bloodlustRange.color = (Player.BloodlustOn() ? bloodlustRangeColor_active : bloodlustRangeColor_inactive);
		if (bloodlust && !Player.BloodlustOn())
		{
			bloodlust = false;
		}
		_ = Data.saveFile.currentGameSave.hp;
		_ = Player.MaxHP() / 5f;
		float num3 = 0f;
		if (Player.HolyEffectOn())
		{
			num3 = holyLightIntensity;
		}
		if (Player.epiphanyT > 0f)
		{
			num3 += epiphanyLightIntensity;
		}
		if (epiphanyLight.intensity != num3 && !tweeningLight)
		{
			tweeningLight = true;
			epiphanyLight.DOIntensity(num3, 0.1f).OnComplete(() =>
			{
				tweeningLight = false;
			});
		}
	}

	public void RefreshNewNotification()
	{
		if (!CatacombsManager.I)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < R.ls.levels.Length; i++)
		{
			if (BookManagerUI.I.HasNewTrivia(i))
			{
				flag = true;
				break;
			}
		}
		bookNotification.SetActive(Data.saveFile.HasNewItem() | flag);
	}

	public void DisplayWeaponAndBodyMorphs()
	{
		leftShoulder.SetActive(Player.HPMultiplier() > 0.7f);
		rightShoulder.SetActive(Player.HPMultiplier() > 0.4f);
		if (Player.ShootsFromPortals())
		{
			if (gunModel.activeInHierarchy)
			{
				HideGun();
			}
			portalsParent.SetActive(value: true);
			portalsParent.transform.parent = null;
			portalsParent.transform.position = Vector3.zero;
			return;
		}
		portalsParent.SetActive(value: false);
		if (!gunModel.activeInHierarchy && !PlayerWeapon.I.preventShooting)
		{
			DisplayGun();
		}
		if (burstCircles.Count != Player.Burst())
		{
			for (int i = burstCircles.Count; i < Player.Burst(); i++)
			{
				burstCircles.Add(Object.Instantiate(burstCircleTemplate.gameObject, burstCirclesParent).GetComponent<MeshRenderer>());
			}
		}
		float num = burstCirclesMaxLength / (float)(burstCircles.Count + 1);
		for (int j = 0; j < burstCircles.Count; j++)
		{
			burstCircles[j].transform.localPosition = new Vector3(0f, 0f, num * (float)(j + 1));
		}
		for (int k = 0; k < burstCircles.Count; k++)
		{
			burstCircles[k].gameObject.SetActive(Player.Burst() > k);
		}
		radiusParent.localScale = Vector3.one * (1f + Player.GunRadius());
		_ = (float)Player.Pierce() * lengthMultiplier;
		_ = 1.5f;
		auraGun.SetActive(Player.Aura() > 0f);
		float num2 = 1f + damageScaleMultiplier * Player.Damage();
		if (num2 > 1.46f)
		{
			num2 = 1.46f;
		}
		if (Player.Damage() < 6f)
		{
			num2 = 1f - 0.07f * (6f - Player.Damage());
		}
		if (Player.Damage() == 6f)
		{
			num2 = 1f;
		}
		bool flag = false;
		while (sideCannons.Count < 1 + Player.SideCannonsPairAmount() * 2)
		{
			GameObject gameObject = Object.Instantiate(sideCannonTemplate.gameObject, sideCannonsParent);
			gameObject.transform.localScale = Vector3.one * num2;
			gameObject.transform.localPosition = Vector3.zero;
			sideCannons.Add(gameObject);
			flag = true;
		}
		if (Player.SideCannonsPairAmount() > 0)
		{
			for (int l = 1; l <= Player.SideCannonsPairAmount(); l++)
			{
				sideCannons[l * 2 - 1].transform.localEulerAngles = new Vector3(Player.SideCannonSpread() * (float)l, 0f, 0f);
				sideCannons[l * 2 - 1].SetActive(value: true);
				sideCannons[l * 2 - 1].transform.localScale = Vector3.one;
				sideCannons[l * 2].transform.localEulerAngles = new Vector3((0f - Player.SideCannonSpread()) * (float)l, 0f, 0f);
				sideCannons[l * 2].SetActive(value: true);
				sideCannons[l * 2].transform.localScale = Vector3.one;
			}
		}
		if (sideCannons.Count > 1 + Player.SideCannonsPairAmount() * 2)
		{
			for (int num3 = sideCannons.Count - 1; num3 >= 1 + Player.SideCannonsPairAmount() * 2; num3--)
			{
				GameObject obj = sideCannons[num3];
				sideCannons.RemoveAt(num3);
				Object.Destroy(obj.gameObject);
			}
			flag = true;
		}
		if (flag)
		{
			UpdateSideCannonMRList();
		}
		sideCannonTemplate.SetActive(value: false);
	}

	public void UpdateSideCannonMRList()
	{
		mrs_sidecannons = sideCannonsParent.GetComponentsInChildren<MeshRenderer>();
	}

	public void BloodlustAnimation()
	{
		bloodlustPentagram.DOFade(1f, 0f);
		bloodlustTween.Kill();
		bloodlustTween = bloodlustPentagram.DOFade(0f, 0.4f);
		bloodlustBlood.transform.localScale = Vector3.one;
		bloodlustBlood.DOScale(Vector3.zero, 0.4f);
		sr_bloodlustBlood.DOFade(1f, 0f);
		sr_bloodlustBlood.DOFade(0f, 0.4f);
		bloodlust = true;
	}

	private void LateUpdate()
	{
		if (Player.ShootsFromPortals())
		{
			return;
		}
		barrelParent.transform.position = followedParentParent.transform.position;
		barrelParent.transform.eulerAngles = followedParentParent.transform.eulerAngles;
		if ((!PlayerWeapon.I.preventShooting || PlayerWeapon.I.forceBarrelRot) && !(MainManager.I == null) && !MainManager.I.altarRaised && (MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss))
		{
			barrelEul.z += Time.deltaTime * barrelSpinningSpeedMultiplier * Player.ReloadSpeed();
			if (barrelEul.z >= 360f)
			{
				barrelEul.z -= 360f;
			}
			barrelParent.eulerAngles = barrelEul;
		}
	}

	public void BatHeal()
	{
		VfxCompat.Play(vfx_batHeal);
	}

	public void ItemFeedback(string itemID)
	{
		if (!itemID.Contains("trinket"))
		{
			itemFeedbackAnimator.SetTrigger("play");
			gemDisplay.gameObject.SetActive(value: true);
			ItemConfig itemConfig = R.ItemConfigByID(itemID);
			gemDisplay.Display(itemConfig);
			itemFeedbackAnimator.transform.localScale = Vector3.one;
			if (itemID.Contains("rune"))
			{
				VfxCompat.SetVector4(vfx_rune, "Color", new Vector4(itemConfig.color.r, itemConfig.color.g, itemConfig.color.b, 1f));
				VfxCompat.SetTexture(vfx_rune, "RuneMask", itemConfig.mask);
				VfxCompat.Play(vfx_rune);
			}
			else if (itemID.Contains("gem"))
			{
				VfxCompat.SetVector4(vfx_gem, "Color", new Vector4(itemConfig.color.r, itemConfig.color.g, itemConfig.color.b, 1f));
				VfxCompat.Play(vfx_gem);
			}
			else
			{
				itemFeedbackAnimator.transform.localScale = Vector3.one * 0.33f;
			}
		}
	}

	public bool GunHidden()
	{
		return !gunModel.activeInHierarchy;
	}

	public void HideGun()
	{
		gunModel.SetActive(value: false);
	}

	public void DisplayGun(bool animate = false)
	{
		gunModel.SetActive(value: true);
	}

	public void StopWalking()
	{
	}

	public void LanceDamageFeedback()
	{
		CameraMovement.I.ShakeCamera(0.2f, 0.2f);
		SoundManager.PlaySoundAtPosition("LanceHit", base.transform.position);
	}

	public void HolyBash()
	{
		VfxCompat.Play(vfx_holybash);
		if (Player.WiderHolyBash())
		{
			VfxCompat.Play(vfx_holybash_cross);
		}
		if (Player.ShadowDamageMultiplier() > 0f)
		{
			ShadowDisplay.I.HolyBash();
		}
	}

	public void ChangeMaterial(Material material)
	{
		for (int i = 0; i < skinnedMR_bodyParts.Length; i++)
		{
			skinnedMR_bodyParts[i].material = material;
		}
		for (int j = 0; j < skinnedMRs_tabard.Length; j++)
		{
			skinnedMRs_tabard[j].material = material;
		}
		for (int k = 0; k < mrs_guns.Length; k++)
		{
			mrs_guns[k].material = material;
		}
		if (mrs_sidecannons != null && mrs_sidecannons.Length != 0)
		{
			for (int l = 0; l < mrs_sidecannons.Length; l++)
			{
				if (mrs_sidecannons[l] != null)
				{
					mrs_sidecannons[l].material = material;
				}
			}
		}
		if (burstCircles == null || burstCircles.Count <= 0)
		{
			return;
		}
		for (int m = 0; m < burstCircles.Count; m++)
		{
			if (burstCircles[m] != null)
			{
				burstCircles[m].material = material;
			}
		}
	}

	public void LooseScrolls()
	{
		MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("your scrolls are lost"));
		VfxCompat.Play(scrollBurn);
	}

	public void CatacombsGemFeedback(int gemID, int amount)
	{
		string itemId = R.ls.gemItemPool.items[gemID].ItemId;
		MessageUI.I.DisplayCatacombsMessage(R.ItemDescription(itemId, amount));
		gemDisplay.gameObject.SetActive(value: true);
		ItemConfig itemConfig = R.ItemConfigByID(itemId);
		gemDisplay.Display(itemConfig);
		VfxCompat.SetVector4(vfx_gem, "Color", new Vector4(itemConfig.color.r, itemConfig.color.g, itemConfig.color.b, 1f));
		VfxCompat.Play(vfx_gem);
		if (amount < 2)
		{
			SoundManager.PlaySound("CatacombsGemFeedback");
			itemFeedbackAnimator.SetTrigger("play");
		}
		else
		{
			StartCoroutine(CatacombsGemFeedbackCoroutine(amount));
		}
	}

	private IEnumerator CatacombsGemFeedbackCoroutine(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			SoundManager.PlaySound("CatacombsGemFeedback");
			itemFeedbackAnimator.SetTrigger("play");
			yield return new WaitForSeconds(0.1f);
		}
	}
}
