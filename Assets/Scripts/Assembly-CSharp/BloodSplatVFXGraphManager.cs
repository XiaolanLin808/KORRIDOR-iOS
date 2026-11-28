using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class BloodSplatVFXGraphManager : MonoBehaviour
{
	[Serializable]
	[VFXType(VFXTypeAttribute.Usage.GraphicsBuffer, null)]
	private struct SplatData
	{
		public Vector3 Position;

		public int Size;

		public Vector4 Color;

		public uint TextureIndex;

		public uint MeshIndex;

		public Vector2 GibbletAmountRange;

		public uint SpawnBloodSplat;

		public float Filler;
	}

	private const int Stride = 56;

	[SerializeField]
	private VisualEffect vfx;

	[SerializeField]
	private string bufferProperty = "SplatBuffer";

	[SerializeField]
	private string groundSpeedProperty = "GroundSpeed";

	[SerializeField]
	private string playEvent = "OnPlay";

	[SerializeField]
	private int initialCapacity = 64;

	private int bufferPropertyID;

	private int groundSpeedPropertyID;

	private int playEventID;

	private readonly List<SplatData> requests = new List<SplatData>();

	private GraphicsBuffer buffer;

	private SplatData[] uploadArray;

	private void Awake()
	{
		bufferPropertyID = Shader.PropertyToID(bufferProperty);
		groundSpeedPropertyID = Shader.PropertyToID(groundSpeedProperty);
		playEventID = Shader.PropertyToID(playEvent);
		AllocateBuffer(Mathf.Max(1, initialCapacity));
	}

	private void OnEnable()
	{
		if (BloodsplatManager.I != null)
		{
			BloodsplatManager.I.OnSplatRequested += OnSplatRequested;
		}
	}

	private void OnDisable()
	{
		if (BloodsplatManager.I != null)
		{
			BloodsplatManager.I.OnSplatRequested -= OnSplatRequested;
		}
	}

	private void OnDestroy()
	{
		buffer?.Release();
		buffer = null;
	}

	private void OnSplatRequested(Vector3 position, OpponentConfig config)
	{
		requests.Add(new SplatData
		{
			Position = position,
			Size = config.size,
			Color = config.bloodColor,
			TextureIndex = config.splatTextureIndex,
			MeshIndex = config.gibbletMeshIndex,
			GibbletAmountRange = config.gibbletAmountRange,
			SpawnBloodSplat = (config.spawnBloodSplat ? 1u : 0u)
		});
	}

	private void Update()
	{
		float f = ((MainManager.I.gameState != GameState.play) ? 0f : (MainManager.I.ScrollSpeed() * R.gs.corridorScrollSpeedMultiplier));
		VfxCompat.SetFloat(vfx, groundSpeedPropertyID, f);
		if (requests.Count != 0 && vfx != null && vfx.visualEffectAsset == null)
		{
			// Port: the splat VFX graph is gone; burst the particle stand-in at each request.
			foreach (SplatData d in requests)
			{
				VfxCompat.EmitAt(vfx, d.Position, (Color)d.Color, Mathf.Max(1, d.Size) * 0.5f);
			}
			requests.Clear();
		}
		if (requests.Count != 0)
		{
			int count = requests.Count;
			if (buffer == null || buffer.count < count)
			{
				AllocateBuffer(Mathf.NextPowerOfTwo(count));
			}
			if (uploadArray.Length < count)
			{
				uploadArray = new SplatData[buffer.count];
			}
			for (int i = 0; i < count; i++)
			{
				uploadArray[i] = requests[i];
			}
			buffer.SetData(uploadArray);
			VfxCompat.SetGraphicsBuffer(vfx, bufferPropertyID, buffer);
			VfxCompat.SendEvent(vfx, playEventID);
			requests.Clear();
		}
	}

	private void AllocateBuffer(int capacity)
	{
		buffer?.Release();
		buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, capacity, 56);
		uploadArray = new SplatData[capacity];
	}
}
