using UnityEngine;
using UnityEngine.VFX;

public class FX_InstantAttack : FX
{
	[SerializeField]
	private GameObject telegraphParent;

	[SerializeField]
	private GameObject damageParent;

	public float telegraphDuration;

	private float t;

	public float size;

	public float length;

	public float[] damagePerStage;

	private bool telegraph;

	[SerializeField]
	private float shakeStrength;

	[SerializeField]
	private float shakeDuration;

	[SerializeField]
	private Animator anim;

	[SerializeField]
	private VisualEffect vfx_telegraph;

	public string soundName;

	public float stunDuration;

	public override void Play()
	{
		duration = pool.data.duration;
		count = duration;
		telegraph = true;
		telegraphParent.SetActive(value: true);
		damageParent.SetActive(value: false);
		if ((bool)vfx_telegraph)
		{
			VfxCompat.Play(vfx_telegraph);
		}
		// Port: the VFX Graph warnings are gone; draw the hit area as a red box where nothing else shows it.
		TelegraphBox.Show(telegraphParent, base.transform, size, length, telegraphDuration);
		t = 0f;
	}

	private void Update()
	{
		if ((duration <= 0f || (MainManager.I.gameState == GameState.pause && pauseInterrupt)) && anim != null)
		{
			anim.speed = 0f;
		}
	}

	public override void UpdateFX()
	{
		if (MainManager.I.gameState == GameState.pause && pauseInterrupt)
		{
			if (anim != null)
			{
				anim.speed = 0f;
			}
			return;
		}
		t += Time.deltaTime;
		if (anim != null)
		{
			anim.speed = 1f;
		}
		if (telegraph)
		{
			if (t >= telegraphDuration)
			{
				if ((bool)vfx_telegraph)
				{
					VfxCompat.Stop(vfx_telegraph);
				}
				telegraph = false;
				t = 0f;
				telegraphParent.SetActive(value: false);
				damageParent.SetActive(value: true);
				DealDamage();
				SoundManager.PlaySound(soundName);
				if (shakeStrength > 0f)
				{
					CameraMovement.I.ShakeCamera(shakeStrength, shakeDuration);
				}
			}
			if (!parented)
			{
				return;
			}
			if ((bool)followedParent)
			{
				if (!followedParent.gameObject.activeInHierarchy)
				{
					Repool();
					return;
				}
				Debug.Log(base.gameObject.name + " following parent " + followedParent.gameObject.name);
				base.transform.position = followedParent.transform.position + offset;
			}
			else
			{
				Repool();
			}
		}
		else
		{
			base.UpdateFX();
		}
	}

	public override void Repool()
	{
		if ((bool)vfx_telegraph)
		{
			VfxCompat.Stop(vfx_telegraph);
		}
		base.Repool();
	}

	private void DealDamage()
	{
		if (MainManager.I.gameState != GameState.win && MainManager.I.gameState != GameState.choosePermanentRune && !Player.CantTakeDamageZone() && base.transform.position.z - PlayerMovement.I.transform.position.z < length && Mathf.Abs(base.transform.position.x - PlayerMovement.I.transform.position.x) < size / 2f)
		{
			Analytics.SetLastNameThatDamagedPlayer("A devious strike");
			Player.TakeDamage(damagePerStage[Data.saveFile.currentGameSave.currentStage]);
			if (stunDuration > 0f)
			{
				PlayerMovement.I.stun += stunDuration;
			}
		}
	}
}
