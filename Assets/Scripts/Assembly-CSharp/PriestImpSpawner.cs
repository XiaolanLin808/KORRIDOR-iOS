using System.Collections;
using UnityEngine;

public class PriestImpSpawner : MonoBehaviour
{
	[SerializeField]
	private OpponentConfig impConfig;

	[SerializeField]
	private float impZOffset;

	[SerializeField]
	private float[] spawnDistances;

	[SerializeField]
	private int spawnAmount;

	[SerializeField]
	private float delayBetweenImps;

	private int distanceCount;

	private OpponentBehavior behavior;

	private void Awake()
	{
		behavior = GetComponent<OpponentBehavior>();
	}

	private void Start()
	{
		distanceCount = 0;
	}

	private void Update()
	{
		SpawnUpdate();
	}

	public void SpawnUpdate()
	{
		if (distanceCount < spawnDistances.Length && base.transform.position.z < spawnDistances[distanceCount])
		{
			distanceCount++;
			SpawnImps();
		}
	}

	private void SpawnImps()
	{
		StartCoroutine(SpawnImpsCoroutine());
	}

	private IEnumerator SpawnImpsCoroutine()
	{
		for (int i = 0; i < spawnAmount; i++)
		{
			SpawnImp();
			yield return new WaitForSeconds(delayBetweenImps);
		}
	}

	private void SpawnImp()
	{
		OpponentsManager.I.SpawnOpponent(impConfig, base.transform.position.x, base.transform.position.z + impZOffset, behavior.segmentID);
	}
}
