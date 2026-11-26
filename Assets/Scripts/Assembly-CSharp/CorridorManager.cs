using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

public class CorridorManager : MonoBehaviour
{
	public static CorridorManager I;

	[SerializeField]
	private GameObject tutorialChunkTemplate;

	[SerializeField]
	private GameObject[] chunkTemplates;

	private Transform[] chunkParents;

	[SerializeField]
	private int chunkAmount;

	[SerializeField]
	private float chunkSize;

	[SerializeField]
	private float chunkMaxPosition;

	[SerializeField]
	private Light light_back;

	[SerializeField]
	private Light light_front;

	[SerializeField]
	private Light light_middle;

	public float lightSwitchSpeed;

	[SerializeField]
	private Volume volume_regular;

	[SerializeField]
	private Volume volume_epiphany;

	[SerializeField]
	private Volume volume_boss;

	[SerializeField]
	private VolumeProfile volumeProfile_regular;

	public Animator animator_pulsatingLights;

	[SerializeField]
	private Light light_pulsating;

	[SerializeField]
	private float intensifyBonus;

	[SerializeField]
	private CorridorLightConfig lightConfig_birth;

	public Color uiColor = Color.gray;

	public float pulseT;

	private float pulsatingMultiplier;

	private float acceleratingSpeed;

	private bool epiphany;

	private bool boss;

	private bool dim;

	private void Awake()
	{
		I = this;
	}

	public void Setup(bool hide = false)
	{
		if (chunkParents != null && chunkParents.Length != 0)
		{
			for (int i = 0; i < chunkParents.Length; i++)
			{
				Object.Destroy(chunkParents[i].gameObject);
			}
		}
		chunkParents = new Transform[chunkAmount];
		for (int j = 0; j < chunkTemplates.Length; j++)
		{
			if (j != Data.saveFile.currentGameSave.currentLevel)
			{
				Object.Destroy(chunkTemplates[Data.saveFile.currentGameSave.currentLevel]);
			}
		}
		for (int k = 0; k < chunkAmount; k++)
		{
			chunkParents[k] = new GameObject("ChunkParent_" + k).transform;
			chunkParents[k].parent = base.transform;
			chunkParents[k].transform.localPosition = new Vector3(0f, 0f, chunkSize * (float)k);
			GameObject original = chunkTemplates[Data.saveFile.currentGameSave.currentLevel];
			if (R.InTutorial())
			{
				original = tutorialChunkTemplate;
			}
			if ((bool)CatacombsManager.I)
			{
				original = ((!(CatacombsManager.I.currentInteractionManager != null)) ? chunkTemplates[0] : ((CatacombsManager.I.currentInteractionManager.associatedLevel < 0) ? chunkTemplates[0] : chunkTemplates[CatacombsManager.I.currentInteractionManager.associatedLevel]));
			}
			GameObject gameObject = Object.Instantiate(original, chunkParents[k]);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			if ((bool)CatacombsManager.I & hide)
			{
				gameObject.SetActive(value: false);
			}
		}
		for (int l = 0; l < chunkTemplates.Length; l++)
		{
			chunkTemplates[l].SetActive(value: false);
		}
		if (tutorialChunkTemplate != null)
		{
			tutorialChunkTemplate.SetActive(value: false);
		}
		SetupPostProcessing();
	}

	private void SetupPostProcessing()
	{
		if ((bool)MainManager.I)
		{
			volume_epiphany.profile = R.CurrentLevelConfig().epiphanyVolumeProfile;
		}
		volume_epiphany.weight = 0f;
		volume_boss.weight = 0f;
		if (Data.saveFile.colorblindness != 0)
		{
			volume_regular.weight = 1f;
			volume_regular.profile = R.graphic.profiles_colorblindness[Data.saveFile.colorblindness];
		}
		else
		{
			volume_regular.weight = (Data.saveFile.postProcessing ? 1f : 0f);
		}
	}

	private void Update()
	{
		if (Data.saveFile.colorblindness != 0)
		{
			if (volume_regular.profile != R.graphic.profiles_colorblindness[Data.saveFile.colorblindness])
			{
				volume_regular.profile = R.graphic.profiles_colorblindness[Data.saveFile.colorblindness];
			}
		}
		else if ((bool)MainManager.I)
		{
			if (volume_regular.profile != volumeProfile_regular && (MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss))
			{
				volume_regular.profile = volumeProfile_regular;
			}
		}
		else
		{
			volume_regular.profile = volumeProfile_regular;
		}
		CorridorLightConfig config = R.CurrentLevelConfig().lightConfig_phase1;
		if (!MainManager.I)
		{
			if (!(CatacombsManager.I.currentInteractionManager == null))
			{
				config = CatacombsManager.I.currentInteractionManager.LightConfig();
				SetLightColorFromConfig(config, 0f);
			}
			return;
		}
		if (R.InTutorial())
		{
			if (MainManager.I.birthStage >= 0)
			{
				config = lightConfig_birth;
			}
			else if (MainManager.I.bossT > 0f || MainManager.I.bossApproachingMult < 1f)
			{
				config = R.CurrentLevelConfig().lightConfig_boss;
			}
			else if (MainManager.I.bossKillCount > 0)
			{
				config = R.CurrentLevelConfig().lightConfig_end;
				light_pulsating.intensity = 0f;
			}
		}
		else if (MainManager.I.altarRaised)
		{
			config = R.CurrentLevelConfig().lightConfig_preEpiphany;
		}
		else if (Player.epiphanyT > 0f)
		{
			config = ((MainManager.I.endlessLevel <= 0) ? R.CurrentLevelConfig().lightConfig_epiphany : R.graphic.corridorLight_endless_epiphany);
		}
		else if (MainManager.I.bossT > 0f)
		{
			config = R.CurrentLevelConfig().lightConfig_boss;
		}
		else if (MainManager.I.gameState == GameState.choosePermanentRune || MainManager.I.gameState == GameState.forgive)
		{
			config = R.CurrentLevelConfig().lightConfig_end;
		}
		else
		{
			switch (MainManager.I.CurrentSubstage())
			{
			case 0:
				config = ((MainManager.I.endlessLevel <= 0) ? (R.LevelIsInHistoricalOrder() ? R.CurrentLevelConfig().lightConfig_phase1_alt : R.CurrentLevelConfig().lightConfig_phase1) : R.graphic.corridorLight_endless_phase1);
				break;
			case 1:
				config = ((MainManager.I.currentSegment >= 14) ? ((MainManager.I.currentSegment <= 19) ? ((MainManager.I.endlessLevel <= 0) ? (R.LevelIsInHistoricalOrder() ? R.CurrentLevelConfig().lightConfig_phase2_alt : R.CurrentLevelConfig().lightConfig_phase2) : R.graphic.corridorLight_endless_phase2) : R.CurrentLevelConfig().lightConfig_phase2_secondBuildup) : R.CurrentLevelConfig().lightConfig_phase2_firstBuildup);
				break;
			case 2:
				config = ((MainManager.I.currentSegment <= 30) ? ((MainManager.I.currentSegment >= 25) ? ((MainManager.I.endlessLevel <= 0) ? (R.LevelIsInHistoricalOrder() ? R.CurrentLevelConfig().lightConfig_phase3_alt : R.CurrentLevelConfig().lightConfig_phase3) : R.graphic.corridorLight_endless_phase3) : R.CurrentLevelConfig().lightConfig_phase3_firstBuildup) : R.CurrentLevelConfig().lightConfig_preBoss);
				break;
			}
		}
		SetLightColorFromConfig(config, 0.2f);
		PulsatingLightsUpdate();
	}

	public void ScrollUpdate()
	{
		Vector3 vector = new Vector3(0f, 0f, MainManager.I.ScrollSpeed() * R.gs.corridorScrollSpeedMultiplier);
		if (!MainManager.I.IsFinalBossSecondPhase())
		{
			if (MainManager.I.gameState == GameState.boss || MainManager.I.gameState == GameState.pause)
			{
				return;
			}
		}
		else
		{
			vector = new Vector3(0f, 0f, 1f);
			vector *= acceleratingSpeed;
			acceleratingSpeed += Time.deltaTime * 0.02f;
			MainManager.I.currentBoss.transform.localScale = Vector3.one * (1f + acceleratingSpeed);
		}
		for (int i = 0; i < chunkAmount; i++)
		{
			chunkParents[i].transform.localPosition -= vector;
		}
		for (int j = 0; j < chunkAmount; j++)
		{
			if (chunkParents[j].transform.localPosition.z < chunkMaxPosition)
			{
				int num = ((j == 0) ? (chunkAmount - 1) : (j - 1));
				chunkParents[j].transform.localPosition = chunkParents[num].transform.localPosition + new Vector3(0f, 0f, chunkSize);
			}
		}
	}

	private IEnumerator WaitThenStartRefrainLights()
	{
		yield return new WaitForSeconds(0.6f);
		animator_pulsatingLights.speed = 1f * Player.Acceleration();
		animator_pulsatingLights.SetTrigger("refrain");
	}

	public void DisablePulsatingLights()
	{
		pulseT = 0f;
		animator_pulsatingLights.speed = 0f;
	}

	public void PulsatingLightsUpdate()
	{
		if (R.InTutorial())
		{
			return;
		}
		if (MainManager.I.gameState == GameState.pause)
		{
			animator_pulsatingLights.speed = 0f;
			return;
		}
		animator_pulsatingLights.speed = 1f;
		if (Player.epiphanyT > 0f)
		{
			pulseT = 0f;
			return;
		}
		if (MainManager.I.altarRaised)
		{
			pulseT = 0f;
			return;
		}
		if (MainManager.I.bossT > 0f)
		{
			pulseT = 0f;
			return;
		}
		if (R.CurrentLevelConfig().pulsatingLightSpeeds[MainManager.I.currentSegment] == 0f)
		{
			DisablePulsatingLights();
			pulseT = 0f;
			return;
		}
		if (MainManager.I.gameState != GameState.boss && MainManager.I.gameState != GameState.play)
		{
			DisablePulsatingLights();
			pulseT = 0f;
			return;
		}
		pulsatingMultiplier = R.CurrentLevelConfig().pulsatingLightSpeeds[MainManager.I.currentSegment];
		pulseT += Time.deltaTime * Player.Acceleration();
		if (pulseT >= 3.4992f / pulsatingMultiplier)
		{
			pulseT -= 3.4992f / pulsatingMultiplier;
			animator_pulsatingLights.SetTrigger("pulse");
		}
	}

	public void InstantPulseReset()
	{
		pulseT = 0f;
		if (R.CurrentLevelConfig().pulsatingLightSpeeds[MainManager.I.currentSegment] > 0f)
		{
			animator_pulsatingLights.SetTrigger("pulse");
		}
	}

	private void SetLightColorFromConfig(CorridorLightConfig config, float speed)
	{
		uiColor = config.uiColor;
		light_back.DOColor(config.lightData_back.color, speed);
		light_middle.DOColor(config.lightData_middle.color, speed);
		light_front.DOColor(config.lightData_front.color, speed);
		light_back.DOIntensity(dim ? 0f : config.lightData_back.intensity, speed);
		light_middle.DOIntensity(config.lightData_middle.intensity, speed);
		light_front.DOIntensity(dim ? 0f : config.lightData_front.intensity, speed);
		light_back.transform.DOMove(config.lightData_back.position, speed);
		light_middle.transform.DOMove(config.lightData_middle.position, speed);
		light_front.transform.DOMove(config.lightData_front.position, speed);
		light_pulsating.DOColor(config.color_pulsatingLight, speed);
	}

	public void SetToRegular(float speed)
	{
		dim = false;
		animator_pulsatingLights.ResetTrigger("refrain");
		animator_pulsatingLights.SetTrigger("endRefrain");
		if (Data.saveFile.postProcessing && Data.saveFile.colorblindness == 0)
		{
			if (epiphany)
			{
				StartCoroutine(PostProcessingCoroutine(volume_epiphany, on: false));
				epiphany = false;
			}
			if (boss)
			{
				StartCoroutine(PostProcessingCoroutine(volume_boss, on: false));
				boss = false;
			}
		}
	}

	public void SetToBoss()
	{
		boss = true;
		StartCoroutine(WaitThenStartRefrainLights());
		if (Data.saveFile.colorblindness == 0 && Data.saveFile.postProcessing)
		{
			StartCoroutine(PostProcessingCoroutine(volume_boss, on: true));
		}
	}

	public void SetToEpiphany()
	{
		epiphany = true;
		StartCoroutine(WaitThenStartRefrainLights());
		if (Data.saveFile.colorblindness == 0 && Data.saveFile.postProcessing)
		{
			StartCoroutine(PostProcessingCoroutine(volume_epiphany, on: true));
		}
	}

	private IEnumerator PostProcessingCoroutine(Volume volume, bool on)
	{
		for (int i = 0; i < 7; i++)
		{
			yield return new WaitForSeconds(lightSwitchSpeed / 6f);
			float num = (float)i * (1f / 6f);
			if (num > 1f)
			{
				num = 1f;
			}
			volume_regular.weight = (on ? (1f - num) : num);
			volume.weight = (on ? num : (1f - num));
		}
	}

	public void SwitchVolumeProfile(VolumeProfile profile)
	{
		volume_regular.profile = profile;
	}

	public void DimLights()
	{
		dim = true;
	}
}
