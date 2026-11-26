using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class MouseToWorldMove : MonoBehaviour
{
	[Header("References")]
	[Tooltip("The Particle System prefab to instantiate.")]
	[SerializeField]
	private GameObject particlePrefab;

	[SerializeField]
	private Transform targetTransform;

	[Header("Movement Settings")]
	[SerializeField]
	private float duration = 1.5f;

	[SerializeField]
	private Ease easeType = Ease.OutQuad;

	[Header("Screen to World Depth")]
	[Tooltip("How far in front of the camera the object should spawn relative to the screen.")]
	[SerializeField]
	private float cameraDepth = 10f;

	[Header("Events")]
	[SerializeField]
	public UnityEvent OnParticleReachPosition;

	private Camera mainCamera;

	private void Start()
	{
		mainCamera = Camera.main;
	}

	public void LaunchParticleInstance(Color particleColor)
	{
		if (!(mainCamera == null) && !(particlePrefab == null) && !(targetTransform == null))
		{
			Vector3 mousePosition = Input.mousePosition;
			mousePosition.z = cameraDepth;
			Vector3 position = mainCamera.ScreenToWorldPoint(mousePosition);
			GameObject spawnedInstance = Object.Instantiate(particlePrefab, position, Quaternion.identity);
			spawnedInstance.SetActive(value: true);
			ParticleSystem pSystem = spawnedInstance.GetComponent<ParticleSystem>();
			if (pSystem != null)
			{
				ParticleSystem.MainModule main = pSystem.main;
				main.startColor = particleColor;
				pSystem.Play();
			}
			spawnedInstance.transform.DOMove(targetTransform.position, duration).SetEase(easeType).OnComplete(() =>
			{
				OnParticleArrived(spawnedInstance, pSystem);
			});
		}
	}

	private void OnParticleArrived(GameObject instance, ParticleSystem pSystem)
	{
		OnParticleReachPosition.Invoke();
		if (!(instance == null))
		{
			if (pSystem != null)
			{
				pSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
				float t = pSystem.main.duration;
				Object.Destroy(instance, t);
			}
			else
			{
				Object.Destroy(instance);
			}
		}
	}
}
