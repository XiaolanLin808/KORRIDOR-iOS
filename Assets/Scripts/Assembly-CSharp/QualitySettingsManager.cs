using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class QualitySettingsManager : MonoBehaviour
{
	[HideInInspector]
	public int pickedQualityLevel = 1;

	private int[] antiAliasing = new int[3] { 0, 4, 8 };

	private float[] resScale = new float[3] { 0.75f, 0.85f, 1f };

	public void SetGlobalSettings(int targetQualityLevel)
	{
		pickedQualityLevel = targetQualityLevel;
		QualitySettings.antiAliasing = antiAliasing[targetQualityLevel];
		((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline).renderScale = resScale[targetQualityLevel];
	}

	public void SaveGlobalSettings()
	{
		Data.saveFile.qualityLevel = pickedQualityLevel;
	}

	public void LoadGlobalSettings()
	{
		pickedQualityLevel = Data.saveFile.qualityLevel;
	}
}
