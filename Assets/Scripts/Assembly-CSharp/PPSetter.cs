using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PPSetter : MonoBehaviour
{
	private float gain;

	private Volume volume;

	private void Awake()
	{
		volume = GetComponent<Volume>();
	}

	private void Start()
	{
		gain = Data.saveFile.brightness;
	}

	private void Update()
	{
		if (gain != Data.saveFile.brightness)
		{
			gain = Data.saveFile.brightness;
			volume.profile.TryGet<LiftGammaGain>(out var component);
			component.gain.SetValue(new Vector4Parameter(new Vector4(0f, 0f, 0f, gain), overrideState: true));
		}
	}
}
