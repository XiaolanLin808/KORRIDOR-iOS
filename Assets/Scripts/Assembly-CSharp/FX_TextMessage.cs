using DG.Tweening;
using TMPro;
using UnityEngine;

public class FX_TextMessage : FX
{
	[SerializeField]
	private TextMeshPro tm;

	[SerializeField]
	private Transform parent;

	[SerializeField]
	private float startingHeight;

	[SerializeField]
	private TextMessagePhase[] phases;

	private float multiplier;

	private float t;

	[SerializeField]
	private int phase;

	private float fade;

	private Color color;

	[SerializeField]
	private FontSwitcher switcher;

	public virtual void Setup(string text, Color _color, float size, float _multiplier = 1f)
	{
		if ((bool)switcher)
		{
			switcher.RefreshFont();
		}
		tm.text = text;
		tm.fontSize = size;
		color = _color;
		tm.color = color;
		multiplier = _multiplier;
		fade = 0f;
	}

	public override void UpdateFX()
	{
		base.UpdateFX();
		if (!(parent == null))
		{
			t -= Time.deltaTime;
			if (t <= 0f && phase < phases.Length - 1)
			{
				phase++;
				SetPhase();
			}
			parent.localPosition = Vector3.MoveTowards(parent.transform.localPosition, new Vector3(0f, phases[phase].height, 0f), phases[phase].speed * Time.deltaTime);
			if (fade > 0f)
			{
				fade -= Time.deltaTime * 1f / phases[phase].duration;
				tm.color = new Color(color.r, color.g, color.b, fade);
			}
		}
	}

	private void SetPhase()
	{
		t = phases[phase].duration * multiplier;
		if (phases[phase].fades)
		{
			fade = 1f;
		}
		if (phases[phase].scalesIn)
		{
			parent.transform.localScale = Vector3.one * 2f;
			parent.transform.DOScale(Vector3.one, phases[phase].duration);
		}
	}

	public override void Play()
	{
		base.Play();
		if ((bool)switcher)
		{
			switcher.RefreshFont();
		}
		tm.sortingOrder = 10000 - Mathf.RoundToInt(base.transform.position.z * 100f);
		parent.localPosition = new Vector3(0f, startingHeight, 0f);
		multiplier = 1f;
		phase = 0;
		SetPhase();
	}
}
