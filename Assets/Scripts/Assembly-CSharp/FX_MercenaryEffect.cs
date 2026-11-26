using UnityEngine;

public class FX_MercenaryEffect : FX
{
	public MercenaryEffect effect;

	public float power;

	[SerializeField]
	private string sound;

	public override void Play()
	{
		base.Play();
		parented = false;
		if (sound != "")
		{
			SoundManager.PlaySound(sound);
		}
		switch (effect)
		{
		case MercenaryEffect.holy:
			parented = true;
			if (Player.HasHoly() && Player.holyCharges < 1)
			{
				Player.holyCharges = 1;
			}
			break;
		case MercenaryEffect.giant:
			parented = true;
			Player.mercenaryEffects.Add(this);
			Player.GainHP(power);
			break;
		case MercenaryEffect.reroll:
			Data.saveFile.currentGameSave.rerolls += Mathf.RoundToInt(power);
			break;
		case MercenaryEffect.fireRate:
		case MercenaryEffect.fireAndCombust:
		case MercenaryEffect.damage:
		case MercenaryEffect.movementSpeed:
			parented = true;
			Player.mercenaryEffects.Add(this);
			break;
		}
		if (parented)
		{
			followedParent = PlayerMovement.I.transform;
			base.transform.position = PlayerMovement.I.transform.position;
		}
	}

	public override void Repool()
	{
		if (Player.mercenaryEffects.Contains(this))
		{
			Player.mercenaryEffects.Remove(this);
		}
		base.Repool();
	}
}
