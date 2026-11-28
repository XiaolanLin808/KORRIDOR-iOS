using UnityEngine;
using UnityEngine.VFX;

public class FX : MonoBehaviour
{
	public float count;

	public VisualEffect vfx;

	[HideInInspector]
	public float duration;

	[HideInInspector]
	public FXPool pool;

	public bool pauseInterrupt;

	public bool parented;

	public Transform followedParent;

	public Vector3 offset;

	public Vector3 hiddenPos = new Vector3(100f, 0f, 0f);

	private void Awake()
	{
		if (!vfx)
		{
			vfx = GetComponentInChildren<VisualEffect>();
		}
	}

	public virtual void UpdateFX()
	{
		if (count <= 0f || (pauseInterrupt && (bool)MainManager.I && MainManager.I.gameState == GameState.pause))
		{
			return;
		}
		if (parented)
		{
			if (!followedParent)
			{
				Repool();
				return;
			}
			if (!followedParent.gameObject.activeInHierarchy)
			{
				Repool();
				return;
			}
			base.transform.position = followedParent.transform.position + offset;
		}
		count -= Time.deltaTime;
		if (count < 0f)
		{
			count = 0f;
			Repool();
		}
	}

	public virtual void Play()
	{
		duration = pool.data.duration;
		count = duration;
		if ((bool)vfx)
		{
			VfxCompat.Play(vfx);
		}
	}

	public virtual void Repool()
	{
		if ((bool)vfx)
		{
			VfxCompat.Stop(vfx);
		}
		count = 0f;
		followedParent = null;
		base.transform.position = hiddenPos;
		FXManager.activeFXs.Remove(this);
		if (pool != null)
		{
			pool.Pool(this);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
