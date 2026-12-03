using System.Collections;
using DG.Tweening;
using UnityEngine;

public class FX_ArcherArrow : FX
{
	[SerializeField]
	private float telegraphTime;

	[SerializeField]
	private float strikeTime;

	[SerializeField]
	private float strikeRange;

	[SerializeField]
	private float[] damagePerStage;

	[SerializeField]
	private Transform arrowParent;

	[SerializeField]
	private AnimationCurve arrowYCurve;

	[SerializeField]
	private Vector3 baseEuler;

	[SerializeField]
	private Vector3 endEuler;

	[SerializeField]
	private Color telegraphColor_appear;

	[SerializeField]
	private Color telegraphColor_strike;

	[SerializeField]
	private Color telegraphColor_impact;

	private Tween tween_x;

	private Tween tween_y;

	private Tween tween_z;

	private Tween tween_circle;

	private Tween tween_rotate;

	private float t;

	private bool paused;

	private float currentAcceleration;

	public override void Play()
	{
		duration = pool.data.duration;
		count = duration;
		t = strikeTime + telegraphTime;
		VfxCompat.Play(vfx);
	}

	public override void UpdateFX()
	{
		base.UpdateFX();
		if (MainManager.I.gameState == GameState.pause)
		{
			tween_x.Pause();
			tween_y.Pause();
			tween_z.Pause();
			tween_circle.Pause();
			tween_rotate.Pause();
			paused = true;
			return;
		}
		if (paused)
		{
			tween_x.Play();
			tween_y.Play();
			tween_z.Play();
			tween_circle.Play();
			tween_rotate.Play();
			paused = false;
		}
		if (!(t <= 0f))
		{
			t -= Time.deltaTime;
			if (t <= 0f)
			{
				Strike();
			}
		}
	}

	public void PlayArrowAnimation(Transform impTransform, float acceleration)
	{
		StartCoroutine(ArrowCoroutine(impTransform, acceleration));
	}

	private IEnumerator ArrowCoroutine(Transform impTransform, float acceleration)
	{
		currentAcceleration = acceleration;
		t *= acceleration;
		arrowParent.gameObject.SetActive(value: false);
		yield return new WaitForSeconds(telegraphTime * acceleration);
		if (impTransform.gameObject.activeInHierarchy)
		{
			while (MainManager.I.gameState == GameState.pause)
			{
				yield return new WaitForSeconds(0.01f);
			}
			arrowParent.gameObject.SetActive(value: true);
			arrowParent.transform.position = impTransform.position + new Vector3(0f, 2f, 0f);
			arrowParent.transform.eulerAngles = baseEuler;
			tween_y = arrowParent.DOLocalMoveY(0f, strikeTime * acceleration).SetEase(arrowYCurve);
			tween_x = arrowParent.DOLocalMoveX(0f, strikeTime * acceleration);
			tween_z = arrowParent.DOLocalMoveZ(0f, strikeTime * acceleration);
			tween_rotate = arrowParent.transform.DORotate(endEuler, strikeTime * acceleration);
			yield return new WaitForSeconds(strikeTime * acceleration);
			while (MainManager.I.gameState == GameState.pause)
			{
				yield return new WaitForSeconds(0.01f);
			}
			yield return new WaitForSeconds(0.3f * acceleration);
			while (MainManager.I.gameState == GameState.pause)
			{
				yield return new WaitForSeconds(0.01f);
			}
			arrowParent.gameObject.SetActive(value: false);
		}
	}

	private void Strike()
	{
		if (!Player.CantTakeDamageZone() && Vector3.Distance(base.transform.position, PlayerMovement.I.transform.position) < strikeRange)
		{
			Analytics.SetLastNameThatDamagedPlayer("Jareed");
			SoundManager.PlaySoundAtPosition("SpearHit", PlayerMovement.I.transform.position);
			Player.TakeDamage(damagePerStage[Data.saveFile.currentGameSave.currentStage]);
			PlayerMovement.I.stun += 0.2f;
			CameraMovement.I.ShakeCamera(0.1f, 0.05f);
		}
	}
}
