using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Settings/Player", order = 5)]
public class PlayerSettings : ScriptableObject
{
	[Header("Base Stats")]
	public float baseSpeed;

	public float weightSpeedDividerFactor;

	public float baseHP;

	public float baseHP_tutorial;

	public float baseRegen;

	public float baseRegen_tutorial;

	public float baseDamage;

	public int basePierce;

	public float baseReloadTime;

	public float baseReloadSpeed;

	public float baseBulletSpeed;

	public float baseBulletNoise;

	public float baseBulletSize;

	public float bulletSizeDamageMultiplier;

	public float holyBulletSizeBonus;

	public float silverBulletSizeBonus;

	public Material bulletMaterial_basic;

	public Material bulletMaterial_fire;

	public Material bulletMaterial_holy;

	public Material bulletMaterial_silver;

	public Material bulletMaterial_holySilver;

	public Material bulletMaterial_aura;

	public Material bulletMaterial_auraBullet;

	public Material bulletMaterial_aura_fire;

	public Material bulletMaterial_auraBullet_fire;

	public Material bulletMaterial_shadow;

	public float baseSideCannonSpread;

	public float baseSideCannonMultiplier;

	public float minCannonSpread;

	public float baseHolyCooldown;

	public float baseHolyDuration;

	public float baseRerollCost;

	public float baseBloodlustDuration;

	public float baseBloodlustRange;

	public float baseBloodbileSlow;

	public float bloodBatRange;

	public float baseHPPerMark;

	[Header("Firing")]
	public GameObject bulletTemplate;

	public float bulletBound;

	public float gunRadius;

	public float gunShakeStrength;

	public float gunShakeDuration;

	public float impactShakeStrength;

	public float impactShakeDuration;

	public Vector2 percentHealthOffset;

	public float maxDamageFeedbackOffset;

	public float baseBurstDelay;

	public AnimationCurve auraCurve;

	[Header("Tutorial stats")]
	public float tutorialReloadSpeedBonus;

	public float tutorialRegenBonus;

	[Header("Epiphany & Boss")]
	public float epiphanyDuration;

	public float[] epiphanyBonusRegenPerEpiphany;

	public float[] epiphanyHolyCooldownReductionPerStage;

	public float bossBonusRegen;

	public float bossBonusFireRate;

	public float bossBonusHolyCooldownReduction;

	[Header("Item Effects")]
	public float highHPThreshold;

	public float lowHPThreshold;

	public float maxHoldFireMultiplier;

	public float holyBashRange;

	public float holyBashWidth;

	public float holyBashDelay;

	public float damoclesRange;

	public float baseDamoclesMultiplier;

	[Header("Other")]
	public float killZoneDamageThreshold;
}
