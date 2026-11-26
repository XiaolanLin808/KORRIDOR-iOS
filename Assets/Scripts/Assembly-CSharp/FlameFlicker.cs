using UnityEngine;

public class FlameFlicker : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private Light fireLight;

	[SerializeField]
	private Renderer meshRenderer;

	[SerializeField]
	private int materialIndex;

	[Header("Settings")]
	[SerializeField]
	private float minIntensity = 0.8f;

	[SerializeField]
	private float maxIntensity = 1.5f;

	[SerializeField]
	private float minSpeed = 1f;

	[SerializeField]
	private float maxSpeed = 5f;

	private float currentSpeed;

	private Material targetMaterial;

	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	private Color baseEmissionColor;

	private void Start()
	{
		if (fireLight == null)
		{
			fireLight = GetComponent<Light>();
		}
		currentSpeed = Random.Range(minSpeed, maxSpeed);
		if (meshRenderer != null)
		{
			targetMaterial = meshRenderer.materials[materialIndex];
			baseEmissionColor = targetMaterial.GetColor(EmissionColor);
		}
	}

	private void Update()
	{
		float t = Mathf.PerlinNoise(Time.time * currentSpeed, 0f);
		float num = Mathf.Lerp(minIntensity, maxIntensity, t);
		if (fireLight != null)
		{
			fireLight.intensity = num;
		}
		if (targetMaterial != null)
		{
			targetMaterial.SetColor(EmissionColor, baseEmissionColor * num);
		}
	}
}
