using UnityEngine;

public class DiegeticItemDisplay : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer mr;

	[SerializeField]
	private MeshFilter mf;

	[SerializeField]
	private Transform positionParent;

	[SerializeField]
	private bool troll;

	public bool spinning;

	public Animator anim;

	private ItemConfig itemConfig;

	private void Awake()
	{
		anim = GetComponent<Animator>();
	}

	private void Start()
	{
		if (troll)
		{
			if (Player.TrollsDropAGem())
			{
				base.gameObject.SetActive(value: true);
				Display(R.ls.gemItemPool.items[3]);
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
		if (!(itemConfig == null))
		{
			Display(itemConfig);
			anim.SetBool("spinning", spinning);
		}
	}

	public void Display(ItemConfig config)
	{
		itemConfig = config;
		mf.mesh = itemConfig.mesh;
		if (config.type == ItemType.trinket)
		{
			mf.transform.localScale = Vector3.one;
		}
		else
		{
			mf.transform.localScale = Vector3.one * 100f;
		}
		mr.material = itemConfig.material;
		positionParent.transform.localPosition = itemConfig.meshOffset;
		positionParent.transform.localEulerAngles = itemConfig.meshRotation;
	}
}
