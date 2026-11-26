using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu(fileName = "LevelConfig_", menuName = "Configs/Level", order = 0)]
public class LevelConfig : ScriptableObject
{
	public string levelID;

	public string levelName;

	public string bossName;

	public float baseAcceleration;

	public AudioClip music;

	public AnimationCurve musicCurve;

	public int ambianceID;

	[Header("Segments")]
	public float segmentLength;

	public SegmentSpawnParameters[] segmentSpawnParameters;

	public SegmentSpawnParameters[] epiphanySegments_11;

	public SegmentSpawnParameters[] epiphanySegments_22;

	[Header("Boss")]
	public float bossFightDuration;

	public OpponentConfig bossConfig;

	public BestiaryParameters bossParameters;

	[Header("Dancing and Lights")]
	public VolumeProfile epiphanyVolumeProfile;

	public float[] pulsatingLightSpeeds;

	public int[] dancingChunks;

	[Header("Altar")]
	public Material altarBorderMaterial;

	public float epiphanyDuration;

	public float[] epiphanyValues;

	[SerializeField]
	private string[] unlockableItems;

	public float epiphanyChargeMultiplier;

	[Header("Colors")]
	public CorridorLightConfig lightConfig_phase1;

	public CorridorLightConfig lightConfig_phase2;

	public CorridorLightConfig lightConfig_phase2_firstBuildup;

	public CorridorLightConfig lightConfig_phase2_secondBuildup;

	public CorridorLightConfig lightConfig_phase3;

	public CorridorLightConfig lightConfig_phase3_firstBuildup;

	public CorridorLightConfig lightConfig_preBoss;

	public CorridorLightConfig lightConfig_boss;

	public CorridorLightConfig lightConfig_preEpiphany;

	public CorridorLightConfig lightConfig_epiphany;

	public CorridorLightConfig lightConfig_end;

	public CorridorLightConfig lightConfig_catacombs;

	public CorridorLightConfig lightConfig_phase1_alt;

	public CorridorLightConfig lightConfig_phase2_alt;

	public CorridorLightConfig lightConfig_phase3_alt;

	public Material levelDoorMaterial;

	public Color bossColor;

	[Header("Stats")]
	public LevelStatConfig[] statConfigs;

	[Header("Trivia")]
	public int associatedYear;

	public int historicalSequenceYear;

	public Color shortcutColor_progression;

	public Color shortcutColor_trivia;

	public Color shortcutColor_bossTrivia;

	public Color cadreColor;

	[Header("Drawing")]
	public string drawingTitle;

	public Sprite drawing_plan;

	public Sprite[] drawings_color;

	public Sprite[] drawings_line;

	public Sprite[] drawings_shape;

	[Header("Bestiary")]
	public Sprite bestiaryFrame;

	public Sprite bestiaryFrame_line;

	public int bestiaryDescriptionType;

	public BestiaryParameters[] bestiaryParameters;

	public Vector2 bestiaryDescriptionPosition;

	public string[] UnlockableItems()
	{
		if (R.gs.gameMode == GameMode.demo && !R.InTutorial())
		{
			return R.ls.unlockableItems_demo;
		}
		return unlockableItems;
	}

	public void GetMusicCurve()
	{
		musicCurve = WaveformToCurve.BuildCurve(music, 10000, normalize: true);
	}

	public OpponentConfig[] UniqueOpponentConfigs()
	{
		List<OpponentConfig> list = new List<OpponentConfig>();
		for (int i = 0; i < segmentSpawnParameters.Length; i++)
		{
			for (int j = 0; j < segmentSpawnParameters[i].segments.Length; j++)
			{
				if (segmentSpawnParameters[i].segments[j].priestParameters != null && segmentSpawnParameters[i].segments[j].priestParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].priestParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].priestParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].impParameters != null && segmentSpawnParameters[i].segments[j].impParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].impParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].impParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].bossImpParameters != null && segmentSpawnParameters[i].segments[j].bossImpParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].bossImpParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].bossImpParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].markImpParameters != null && segmentSpawnParameters[i].segments[j].markImpParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].markImpParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].markImpParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].goldenImpParameters != null && segmentSpawnParameters[i].segments[j].goldenImpParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].goldenImpParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].goldenImpParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].gruntParameters != null && segmentSpawnParameters[i].segments[j].gruntParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].gruntParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].gruntParameters.opponent);
				}
				if (segmentSpawnParameters[i].segments[j].trollParameters != null && segmentSpawnParameters[i].segments[j].trollParameters.opponent != null && !list.Contains(segmentSpawnParameters[i].segments[j].trollParameters.opponent))
				{
					list.Add(segmentSpawnParameters[i].segments[j].trollParameters.opponent);
				}
				for (int k = 0; k < segmentSpawnParameters[i].segments[j].opponentSpawnParameters.Length; k++)
				{
					if (!list.Contains(segmentSpawnParameters[i].segments[j].opponentSpawnParameters[k].opponent))
					{
						list.Add(segmentSpawnParameters[i].segments[j].opponentSpawnParameters[k].opponent);
					}
				}
			}
		}
		for (int l = 0; l < R.ls.mercenariesConfigs.Length; l++)
		{
			list.Add(R.ls.mercenariesConfigs[l]);
		}
		return list.ToArray();
	}

	public float MeasureDuration()
	{
		return 14f * (1f / baseAcceleration);
	}
}
