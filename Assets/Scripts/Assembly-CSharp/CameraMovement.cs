using System.Collections;
using DG.Tweening;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
	public static CameraMovement I;

	[SerializeField]
	private Transform movedTransform;

	private Vector3 target;

	[SerializeField]
	private float t;

	[SerializeField]
	private Camera camera;

	[SerializeField]
	private Camera camera_intro;

	public float endSpeed;

	[SerializeField]
	private Shaker shaker;

	[SerializeField]
	private CameraModeConfig[] cameraConfigs_birth;

	public bool block;

	private CameraModeConfig currentMode;

	private Tween cameraTween_move;

	private Tween cameraTween_rotate;

	private Tween cameraTween_fov;

	private void Awake()
	{
		I = this;
	}

	public void SorbonneZoom()
	{
		StartCoroutine(SorbonneZoomCoroutine());
	}

	private IEnumerator SorbonneZoomCoroutine()
	{
		block = true;
		camera.DOFieldOfView(camera.fieldOfView - 10f, R.graphic.blackScreenFadeSpeed);
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed);
		camera.DOFieldOfView(camera.fieldOfView + 10f, R.graphic.blackScreenFadeSpeed);
		block = false;
	}

	private void Update()
	{
		if (block)
		{
			return;
		}
		if (!Data.saveFile.screenshakes && shaker.ShakeCount() > 0)
		{
			shaker.StopAllShakes();
		}
		if (!MainManager.I)
		{
			if (CatacombsManager.I.menuMode)
			{
				SetToMode(R.graphic.cameraMode_catacombsMenu);
			}
			else
			{
				SetToModeInstantly(CatacombsManager.I.currentInteractionManager.cameraMode);
			}
		}
		else
		{
			if (MainManager.I.gameState == GameState.pause || MainManager.I.leavingScene)
			{
				return;
			}
			if (R.InTutorial() && MainManager.I.birthStage >= 0)
			{
				camera_intro.enabled = true;
				camera.enabled = false;
				return;
			}
			camera_intro.enabled = false;
			camera.enabled = true;
			if (R.graphic.debugCameraModes)
			{
				SetToMode(CurrentMode());
			}
			else if (CurrentMode() != currentMode)
			{
				currentMode = CurrentMode();
				SetToMode(currentMode);
			}
		}
	}

	private CameraModeConfig CurrentMode()
	{
		if (Player.epiphanyT > 0f)
		{
			return R.graphic.cameraMode_epiphany;
		}
		if (MainManager.I.gameState == GameState.choosePermanentRune)
		{
			return R.graphic.cameraMode_pact;
		}
		if (MainManager.I.gameState == GameState.forgive)
		{
			return R.graphic.cameraMode_choice;
		}
		if (MainManager.I.bossT > 0f || MainManager.I.bossApproachingMult < 1f || MainManager.I.bossDying)
		{
			if (MainManager.I.IsFinalBossSecondPhase())
			{
				return R.graphic.cameraMode_finalBossSecondPhase;
			}
			if (MainManager.I.bossApproachingMult < 1f)
			{
				return R.graphic.cameraMode_bossFinisher;
			}
			if (MainManager.I.bossT <= R.CurrentLevelConfig().MeasureDuration() * 2f)
			{
				return R.graphic.cameraMode_bossIntense;
			}
			return R.graphic.cameraMode_boss;
		}
		return R.graphic.cameraMode_normal;
	}

	private void FixedUpdate()
	{
		if ((bool)PlayerMovement.I)
		{
			target = new Vector3(0f, 0f, 0f);
			target.x = PlayerMovement.I.transform.position.x / 15f;
			movedTransform.position = Vector3.Lerp(base.transform.position, target, t);
		}
	}

	public void SetToMode(CameraModeConfig mode)
	{
		if (cameraTween_move != null)
		{
			cameraTween_move.Kill();
		}
		if (cameraTween_rotate != null)
		{
			cameraTween_rotate.Kill();
		}
		if (cameraTween_fov != null)
		{
			cameraTween_fov.Kill();
		}
		cameraTween_move = camera.transform.DOLocalMove(mode.position, mode.transitionTime);
		cameraTween_rotate = camera.transform.DORotate(mode.eulerRotation, mode.transitionTime);
		cameraTween_fov = camera.DOFieldOfView(mode.fov, mode.transitionTime);
	}

	public void SetToModeInstantly(CameraModeConfig mode)
	{
		if (cameraTween_move != null)
		{
			cameraTween_move.Kill();
		}
		if (cameraTween_rotate != null)
		{
			cameraTween_rotate.Kill();
		}
		if (cameraTween_fov != null)
		{
			cameraTween_fov.Kill();
		}
		camera.transform.position = mode.position;
		camera.transform.eulerAngles = mode.eulerRotation;
		camera.fieldOfView = mode.fov;
	}

	public void ShakeCamera(float strength, float duration)
	{
		if (Data.saveFile.screenshakes && shaker.ShakeCount() <= 4)
		{
			shaker.Shake(duration, strength);
		}
	}

	public void StopAllShakes()
	{
		shaker.StopAllShakes();
	}
}
