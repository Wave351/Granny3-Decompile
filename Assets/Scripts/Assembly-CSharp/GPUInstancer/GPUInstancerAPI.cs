using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace GPUInstancer
{
	public static class GPUInstancerAPI
	{
		public static void InitializeGPUInstancer(GPUInstancerManager manager, bool forceNew = true)
		{
		}

		public static void SetCamera(GPUInstancerManager manager, Camera camera)
		{
		}

		public static void SetCamera(Camera camera)
		{
		}

		public static List<GPUInstancerManager> GetActiveManagers()
		{
			return null;
		}

		public static void StartListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
		{
		}

		public static void StopListeningGPUIEvent(GPUInstancerEventType eventType, UnityAction callback)
		{
		}

		public static void SetGlobalPositionOffset(GPUInstancerManager manager, Vector3 offsetPosition)
		{
		}

		public static void RemoveInstancesInsideBounds(GPUInstancerManager manager, Bounds bounds, float offset = 0f, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public static void RemoveInstancesInsideCollider(GPUInstancerManager manager, Collider collider, float offset = 0f, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public static ComputeBuffer GetTransformDataBuffer(GPUInstancerManager manager, GPUInstancerPrototype prototype)
		{
			return null;
		}

		public static void SetLODBias(GPUInstancerManager manager, float newLODBias, List<GPUInstancerPrototype> prototypeFilter = null)
		{
		}

		public static void ChangeMaterial(GPUInstancerManager manager, GPUInstancerPrototype prototype, Material material, int lodLevel = 0, int rendererIndex = 0, int subMeshIndex = 0)
		{
		}

		public static void ChangeMesh(GPUInstancerManager manager, GPUInstancerPrototype prototype, Mesh mesh, int lodLevel = 0, int rendererIndex = 0, int subMeshIndex = 0)
		{
		}

		public static void SetInstanceCount(GPUInstancerManager manager, GPUInstancerPrototype prototype, int instanceCount)
		{
		}

		public static Matrix4x4[] GetInstanceDataArray(GPUInstancerManager manager, GPUInstancerPrototype prototype)
		{
			return null;
		}

		public static List<GPUInstancerPrototype> GetPrototypeList(GPUInstancerManager manager)
		{
			return null;
		}

		public static void RegisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
		}

		public static void UnregisterPrefabInstanceList(GPUInstancerPrefabManager manager, IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
		}

		public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager)
		{
		}

		public static void ClearRegisteredPrefabInstances(GPUInstancerPrefabManager manager, GPUInstancerPrototype prototype)
		{
		}

		public static void AddPrefabInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
		{
		}

		public static void RemovePrefabInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
		}

		public static void DisableIntancingForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
		}

		public static void EnableInstancingForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, bool setRenderersDisabled = true)
		{
		}

		public static void UpdateTransformDataForInstance(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance)
		{
		}

		public static void DefinePrototypeVariationBuffer<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName)
		{
		}

		public static void AddVariation<T>(GPUInstancerPrefab prefabInstance, string bufferName, T value)
		{
		}

		public static void UpdateVariation<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefab prefabInstance, string bufferName, T value)
		{
		}

		public static PrefabVariationData<T> DefineAndAddVariationFromArray<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray)
		{
			return null;
		}

		public static void UpdateVariationFromArray<T>(GPUInstancerPrefabManager manager, GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
		{
		}

		public static void InitializeWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array)
		{
		}

		public static void InitializePrototype(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, int bufferSize, int instanceCount = 0)
		{
		}

		public static void UpdateVisibilityBufferWithMatrix4x4Array(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, Matrix4x4[] matrix4x4Array, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
		{
		}

		public static void UpdateVisibilityBufferWithNativeArray<T>(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype, NativeArray<T> float4x4Array, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0) where T : struct
		{
		}

		public static GPUInstancerPrefabPrototype DefineGameObjectAsPrefabPrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GameObject prototypeGameObject, bool attachScript = true)
		{
			return null;
		}

		public static GPUInstancerRuntimeData InitializeGPUInstancer(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prototype)
		{
			return null;
		}

		public static void AddInstancesToPrefabPrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prefabPrototype, IEnumerable<GameObject> instances)
		{
		}

		public static void RemovePrototypeAtRuntime(GPUInstancerPrefabManager prefabManager, GPUInstancerPrefabPrototype prefabPrototype)
		{
		}

		public static void SetupManagerWithTerrain(GPUInstancerTerrainManager manager, Terrain terrain)
		{
		}

		public static void UpdateDetailInstances(GPUInstancerDetailManager manager, bool updateMeshes = false)
		{
		}

		public static List<int[,]> GetDetailMapData(GPUInstancerDetailManager manager)
		{
			return null;
		}

		public static int[,] GetDetailLayer(GPUInstancerDetailManager manager, int layerIndex)
		{
			return null;
		}

		public static void SetDetailMapData(GPUInstancerDetailManager manager, List<int[,]> detailMapData)
		{
		}

		public static void AddTerrainToManager(GPUInstancerTreeManager manager, Terrain terrain)
		{
		}

		public static void RemoveTerrainFromManager(GPUInstancerTreeManager manager, Terrain terrain)
		{
		}
	}
}
