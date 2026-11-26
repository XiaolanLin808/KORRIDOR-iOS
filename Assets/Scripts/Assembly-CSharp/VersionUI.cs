using TMPro;
using UnityEngine;

public class VersionUI : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI tm_version;

	[SerializeField]
	private Animator anim_save;

	public static VersionUI I;

	private void Awake()
	{
		I = this;
	}

	private void Start()
	{
		tm_version.text = ((R.gs.gameMode == GameMode.full) ? "" : R.gs.gameMode.ToString()) + R.gs.version + "." + R.gs.majorPatch + "." + R.gs.minorPatch;
	}

	public void SaveAnimation()
	{
		anim_save.SetTrigger("save");
	}
}
