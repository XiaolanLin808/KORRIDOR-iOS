using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
	public bool withCorridor;

	public bool dontDestroyDuringCinematic;

	public bool bloodsplat;

	public bool noBound;

	public bool moveWhileBoss;

	private FX fx;

	private void Awake()
	{
		fx = GetComponent<FX>();
	}

	private void Update()
	{
		if ((bool)fx && fx.duration <= 0f)
		{
			return;
		}
		BoundUpdate();
		if (moveWhileBoss)
		{
			if (MainManager.I.gameState != GameState.boss)
			{
				return;
			}
		}
		else if (MainManager.I.gameState != GameState.play || (MainManager.I.currentBoss != null && !bloodsplat))
		{
			return;
		}
		MoveUpdate();
	}

	private void MoveUpdate()
	{
		if (!LevelManager.I.levelBlocked)
		{
			float num = MainManager.I.ScrollSpeed();
			if (withCorridor)
			{
				num *= R.gs.corridorScrollSpeedMultiplier;
			}
			Vector3 vector = new Vector3(0f, 0f, num);
			base.transform.localPosition -= vector;
		}
	}

	private void BoundUpdate()
	{
		if (noBound)
		{
			return;
		}
		if (bloodsplat && !Data.saveFile.blood)
		{
			BloodsplatManager.I.Pool(base.gameObject);
		}
		else if (base.transform.position.z < -3f || (MainManager.I.gameState == GameState.cinematic && !dontDestroyDuringCinematic))
		{
			if (bloodsplat)
			{
				BloodsplatManager.I.Pool(base.gameObject);
			}
			else if ((bool)fx)
			{
				fx.Repool();
			}
			else
			{
				Object.Destroy(base.gameObject);
			}
		}
	}
}
