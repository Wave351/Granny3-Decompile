using GPUInstancer;
using UnityEngine;

public class BoidController : MonoBehaviour
{
	public static class BoidProperties
	{
		public static readonly int BP_boidsData;

		public static readonly int BP_bufferSize;

		public static readonly int BP_controllerTransform;

		public static readonly int BP_controllerVelocity;

		public static readonly int BP_controllerVelocityVariation;

		public static readonly int BP_controllerRotationCoeff;

		public static readonly int BP_controllerNeighborDist;

		public static readonly int BP_time;

		public static readonly int BP_deltaTime;

		public static readonly int BP_noiseTexture;
	}

	public int spawnCount;

	public float spawnRadius;

	[Range(0.1f, 20f)]
	public float velocity;

	[Range(0f, 0.9f)]
	public float velocityVariation;

	[Range(0.1f, 20f)]
	public float rotationCoeff;

	[Range(0.1f, 10f)]
	public float neighborDist;

	public Transform centerTransform;

	public Texture2D noiseTexture;

	public string variationBufferName;

	private Matrix4x4[] _spawnArray;

	private Vector4[] _variationArray;

	private GPUInstancerPrefabManager _prefabManager;

	private ComputeShader _gpuiBoidsCS;

	private float[] _centerTransformArray;

	private ComputeBuffer _transformDataBuffer;

	private void Start()
	{
	}

	public void Spawn(int index)
	{
	}

	private void Update()
	{
	}
}
