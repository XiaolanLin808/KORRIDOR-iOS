using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class Shaker : MonoBehaviour
{
	public Transform shookTransform;

	public ParticleSystem ps;

	public float maxStrength;

	public float amplitude = 1.8f;

	public float falloff;

	public float frequency = 40f;

	public float rot;

	public bool log;

	private readonly List<ShakeInstance> shakes = new List<ShakeInstance>();

	private Vector3 basePos;

	private Quaternion baseRot;

	private bool hasBase;

	private float noiseTime;

	private float seed;

	private void Awake()
	{
		seed = Random.Range(0f, 1000f);
	}

	private void OnDisable()
	{
		StopAllShakes();
	}

	public void Shake(float _duration, float _strength)
	{
		if (ps != null)
		{
			ps.Play();
		}
		if (!(_duration <= 0f) && !(_strength <= 0f))
		{
			if (shakes.Count == 0 && !hasBase)
			{
				GetBase();
			}
			shakes.Add(new ShakeInstance
			{
				duration = _duration,
				remaining = _duration,
				strength = _strength
			});
		}
	}

	public void SwitchTransform(Transform newTransform)
	{
		SetToBase();
		shookTransform = newTransform;
		if (shakes.Count > 0)
		{
			GetBase();
		}
	}

	public int ShakeCount()
	{
		return shakes.Count;
	}

	public void StopAllShakes()
	{
		shakes.Clear();
		SetToBase();
	}

	private void LateUpdate()
	{
		if (shakes.Count == 0)
		{
			if (hasBase)
			{
				SetToBase();
			}
		}
		else
		{
			if ((bool)MainManager.I && MainManager.I.gameState == GameState.pause)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			noiseTime += deltaTime * frequency;
			float num = 0f;
			for (int i = 0; i < shakes.Count; i++)
			{
				ShakeInstance shakeInstance = shakes[i];
				float num2 = ((falloff > 0f) ? Mathf.Pow(shakeInstance.remaining / shakeInstance.duration, falloff) : 1f);
				num += shakeInstance.strength * num2;
			}
			if (maxStrength > 0f && num > maxStrength)
			{
				num = maxStrength;
			}
			if ((bool)shookTransform)
			{
				if (!hasBase)
				{
					GetBase();
				}
				Vector3 vector = new Vector3(Noise(0), Noise(1), 0f) * num * amplitude;
				float z = Noise(2) * num * rot;
				shookTransform.localPosition = basePos + vector;
				shookTransform.localRotation = baseRot * Quaternion.Euler(0f, 0f, z);
			}
			for (int num3 = shakes.Count - 1; num3 >= 0; num3--)
			{
				ShakeInstance value = shakes[num3];
				value.remaining -= deltaTime;
				if (value.remaining <= 0f)
				{
					shakes.RemoveAt(num3);
				}
				else
				{
					shakes[num3] = value;
				}
			}
		}
	}

	private float Noise(int channel)
	{
		return Mathf.PerlinNoise(seed + (float)channel * 17.3f, noiseTime) * 2f - 1f;
	}

	private void GetBase()
	{
		if ((bool)shookTransform)
		{
			basePos = shookTransform.localPosition;
			baseRot = shookTransform.localRotation;
			hasBase = true;
		}
	}

	private void SetToBase()
	{
		if (hasBase && (bool)shookTransform)
		{
			shookTransform.localPosition = basePos;
			shookTransform.localRotation = baseRot;
		}
		hasBase = false;
	}
}
