using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "GraphicsSettings", menuName = "Settings/Graphics", order = 6)]
public class GraphicSettings : ScriptableObject
{
	public float blackScreenFadeSpeed;

	[Header("PLAYER ANIMATION")]
	public float playerAttackResetTimer;

	public float debug_animatorCombatSpeedMultiplier;

	public float attackDistance_left_x;

	public float attackDistance_left_z;

	[Header("Colors")]
	public Color[] damageColorByType;

	public Color moneyColor;

	public Color markColor;

	public Color bulletColor_fire;

	public Color bulletColor_plague;

	public Color bulletColor_scar;

	public Color bulletColor_firePlague;

	public Color bulletColor_fireScar;

	public Color bulletColor_plagueScar;

	public Color bulletColor_firePlagueScar;

	public Color bulletColor_silver;

	public Color bulletColor_normal;

	public Color auraColor_base;

	public Color[] itemFamiliesColors;

	[Header("Fonts")]
	public TMP_FontAsset font_health;

	public TMP_FontAsset font_danger;

	public TMP_FontAsset font_health_armorkillable;

	[Header("CAMERA")]
	public bool debugCameraModes;

	[Header("Camera Modes")]
	public CameraModeConfig cameraMode_normal;

	public CameraModeConfig cameraMode_epiphany;

	public CameraModeConfig cameraMode_choice;

	public CameraModeConfig cameraMode_boss;

	public CameraModeConfig cameraMode_bossIntense;

	public CameraModeConfig cameraMode_bossFinisher;

	public CameraModeConfig cameraMode_finalBossSecondPhase;

	public CameraModeConfig cameraMode_end;

	public CameraModeConfig cameraMode_start;

	public CameraModeConfig cameraMode_pact;

	public CameraModeConfig cameraMode_catacombsMenu;

	[Header("Shaking")]
	public float shakeStrength_damage;

	public float shakeDuration_damage;

	public float shakeStrength_pray;

	public float shakeDuration_pray;

	public float shakeStrength_holyBullet;

	public float shakeDuration_holyBullet;

	public float shakeStrength_bossArrival;

	public float shakeDuration_bossArrival;

	public float shakeStrength_boss;

	public float shakeStrength_troll;

	public float shakeDuration_troll;

	public float shakeStrength_bossDeath;

	[Header("Other")]
	public Sprite sprite_altarClock;

	public Sprite sprite_banPage;

	public CorridorLightConfig corridorLight_endless_phase1;

	public CorridorLightConfig corridorLight_endless_phase2;

	public CorridorLightConfig corridorLight_endless_phase3;

	public CorridorLightConfig corridorLight_endless_epiphany;

	public Material mat_playersun;

	[Header("Volume Profiles")]
	public VolumeProfile[] profiles_colorblindness;

	[Header("Localization Fonts")]
	public TMP_FontAsset font_korean;

	public TMP_FontAsset font_japanese;

	public TMP_FontAsset font_turkish;

	public TMP_FontAsset font_russian;

	public TMP_FontAsset font_chinese;
}
