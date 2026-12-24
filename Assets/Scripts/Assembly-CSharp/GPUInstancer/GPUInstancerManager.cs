using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace GPUInstancer
{
	public abstract class GPUInstancerManager : MonoBehaviour
	{
		public class GPUIThreadData
		{
			public Thread thread;

			public object parameter;
		}

		public List<GPUInstancerPrototype> prototypeList;

		public bool autoSelectCamera;

		public GPUInstancerCameraData cameraData;

		public bool useFloatingOriginHandler;

		public Transform floatingOriginTransform;

		public GPUInstancerFloatingOriginHandler floatingOriginHandler;

		public List<GPUInstancerRuntimeData> runtimeDataList;

		public Bounds instancingBounds;

		public bool isFrustumCulling;

		public bool isOcclusionCulling;

		public float minCullingDistance;

		protected GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData;

		public static List<GPUInstancerManager> activeManagerList;

		public static bool showRenderedAmount;

		protected static ComputeShader _cameraComputeShader;

		protected static int[] _cameraComputeKernelIDs;

		protected static ComputeShader _visibilityComputeShader;

		protected static int[] _instanceVisibilityComputeKernelIDs;

		protected static ComputeShader _bufferToTextureComputeShader;

		protected static int _bufferToTextureComputeKernelID;

		public int maxThreads;

		public readonly List<Thread> activeThreads;

		public readonly Queue<GPUIThreadData> threadStartQueue;

		public readonly Queue<Action> threadQueue;

		public static int lastTreePositionUpdate;

		public static GameObject treeProxyParent;

		public static Dictionary<GameObject, Transform> treeProxyList;

		public static int lastDrawCallFrame;

		public static float lastDrawCallTime;

		public static float timeSinceLastDrawCall;

		protected static Vector4 _windVector;

		protected bool isInitial;

		public bool isInitialized;

		public bool isQuiting;

		public Dictionary<GPUInstancerPrototype, GPUInstancerRuntimeData> runtimeDataDictionary;

		public LayerMask layerMask;

		public bool lightProbeDisabled;

		public Exception threadException;

		public virtual void Awake()
		{
		}

		public virtual void Start()
		{
		}

		public virtual void OnEnable()
		{
		}

		public virtual void Update()
		{
		}

		public virtual void LateUpdate()
		{
		}

		public virtual void OnDestroy()
		{
		}

		public virtual void Reset()
		{
		}

		public virtual void OnDisable()
		{
		}

		private void OnApplicationQuit()
		{
		}

		public virtual void ClearInstancingData()
		{
		}

		public virtual void GeneratePrototypes(bool forceNew = false)
		{
		}

		public virtual void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
		}

		public virtual void InitializeSpatialPartitioning()
		{
		}

		public virtual void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
		{
		}

		public virtual void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
		}

		public virtual void RemoveInstancesInsideBounds(Bounds bounds, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public virtual void RemoveInstancesInsideCollider(Collider collider, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public virtual void SetGlobalPositionOffset(Vector3 offsetPosition)
		{
		}

		public void ClearCompletedThreads()
		{
		}

		public void InitializeCameraData()
		{
		}

		public void SetupOcclusionCulling(GPUInstancerCameraData renderingCameraData)
		{
		}

		public void UpdateBuffers()
		{
		}

		public void UpdateBuffers(GPUInstancerCameraData renderingCameraData)
		{
		}

		public void SetCamera(Camera camera)
		{
		}

		public ComputeBuffer GetTransformDataBuffer(GPUInstancerPrototype prototype)
		{
			return null;
		}

		public void SetLODBias(float newLODBias, List<GPUInstancerPrototype> prototypeFilter)
		{
		}

		public void UpdateTreeMPB()
		{
		}

		public static void AddTreeProxy(GPUInstancerPrototype treePrototype, GPUInstancerRuntimeData runtimeData)
		{
		}

		public static void InstantiateTreeProxyObject(GameObject treePrefab, GameObject proxyObjectParent, Material[] proxyMaterials, Mesh proxyMesh, bool setBounds)
		{
		}

		public static Vector4 GetWindVector()
		{
			return default;
		}

		public static void UpdateSceneWind()
		{
		}

		public void LogThreadException()
		{
		}

		public GPUInstancerRuntimeData GetRuntimeData(GPUInstancerPrototype prototype, bool logError = false)
		{
			return null;
		}
	}
}
