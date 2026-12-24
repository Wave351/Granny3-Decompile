using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace GPUInstancer
{
	public static class GPUInstancerUtility
	{
		public static Texture2D dummyHiZTex;

		public static GPUIMatrixHandlingType matrixHandlingType;

		private static Dictionary<GPUInstancerEventType, UnityEvent> _eventDictionary;

		public static void InitializeGPUBuffers<T>(List<T> runtimeDataList) where T : GPUInstancerRuntimeData
		{
		}

		public static void InitializeGPUBuffer<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		public static void SetAppendBuffers<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		private static void SetAppendBuffersDefault<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		private static void SetAppendBuffersVulkan<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		private static void SetAppendBuffersGLES3<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		public static void UpdateGPUBuffers<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, ComputeShader visibilityComputeShader, int[] instanceVisibilityComputeKernelIDs, List<T> runtimeDataList, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool showRenderedAmount, bool isInitial) where T : GPUInstancerRuntimeData
		{
		}

		public static void UpdateGPUBuffer<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, ComputeShader visibilityComputeShader, int[] instanceVisibilityComputeKernelIDs, T runtimeData, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool showRenderedAmount, bool isInitial) where T : GPUInstancerRuntimeData
		{
		}

		public static void DispatchCSInstancedCameraCalculation<T>(ComputeShader cameraComputeShader, int[] cameraComputeKernelIDs, T runtimeData, GPUInstancerCameraData cameraData, bool isManagerFrustumCulling, bool isManagerOcclusionCulling, bool isInitial) where T : GPUInstancerRuntimeData
		{
		}

		public static void DispatchCSInstancedVisibilityCalculation<T>(ComputeShader visibilityComputeShader, int instanceVisibilityComputeKernelId, T runtimeData, bool isShadow, int lodShift, int lodAppendIndex) where T : GPUInstancerRuntimeData
		{
		}

		public static void GPUIDrawMeshInstancedIndirect<T>(List<T> runtimeDataList, Bounds instancingBounds, GPUInstancerCameraData cameraData, int layerMask = -1, bool lightProbeDisabled = false) where T : GPUInstancerRuntimeData
		{
		}

		public static void DispatchBufferToTexture<T>(List<T> runtimeDataList, ComputeShader bufferToTextureComputeShader, int bufferToTextureComputeKernelID) where T : GPUInstancerRuntimeData
		{
		}

		public static bool IsInLayer(int layerMask, int layer)
		{
			return false;
		}

		public static void ReleaseInstanceBuffers<T>(List<T> runtimeDataList) where T : GPUInstancerRuntimeData
		{
		}

		public static void ReleaseInstanceBuffers<T>(T runtimeData) where T : GPUInstancerRuntimeData
		{
		}

		public static void ReleaseSPBuffers(GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData)
		{
		}

		public static void ReleaseSPCell(GPUInstancerCell spCell)
		{
		}

		public static void ClearInstanceData<T>(List<T> runtimeDataList) where T : GPUInstancerRuntimeData
		{
		}

		public static void SetDetailInstancePrototypes(GameObject gameObject, List<GPUInstancerPrototype> detailInstancePrototypes, DetailPrototype[] detailPrototypes, int quadCount, GPUInstancerTerrainSettings terrainSettings, bool forceNew)
		{
		}

		public static void AddDetailInstancePrototypeFromTerrainPrototype(GameObject gameObject, List<GPUInstancerPrototype> detailInstancePrototypes, DetailPrototype terrainDetailPrototype, int detailIndex, int quadCount, GPUInstancerTerrainSettings terrainSettings, GameObject replacementPrefab = null)
		{
		}

		public static void ImportFoliageSRPShader()
		{
		}

		public static void ImportFoliageSRPShaderPopup()
		{
		}

		public static void OnFoliageSRPShaderImportCompleted(string foliageShaderPackageName)
		{
		}

		public static void AddDetailInstanceRuntimeDataToList(List<GPUInstancerRuntimeData> runtimeDataList, List<GPUInstancerPrototype> detailPrototypes, GPUInstancerTerrainSettings terrainSettings, int detailLayer)
		{
		}

		public static void UpdateDetailInstanceRuntimeDataList(List<GPUInstancerRuntimeData> runtimeDataList, GPUInstancerTerrainSettings terrainSettings, bool updateMeshes = false, int detailLayer = 0)
		{
		}

		public static float GetDistanceRelativeHeight(GPUInstancerDetailPrototype detailPrototype)
		{
			return 0f;
		}

		public static void SetPrefabInstancePrototypes(GameObject gameObject, List<GPUInstancerPrototype> prototypeList, List<GameObject> prefabList, bool forceNew)
		{
		}

		public static GPUInstancerPrefabPrototype GeneratePrefabPrototype(GameObject go, bool forceNew, bool attachScript = true)
		{
			return null;
		}

		public static void SetTreeInstancePrototypes(GameObject gameObject, List<GPUInstancerPrototype> treeIntancePrototypes, TreePrototype[] treePrototypes, GPUInstancerTerrainSettings terrainSettings, bool forceNew)
		{
		}

		public static void AddTreeInstancePrototypeFromTerrainPrototype(GameObject gameObject, List<GPUInstancerPrototype> treeInstancePrototypes, TreePrototype terrainTreePrototype, int treeIndex, GPUInstancerTerrainSettings terrainSettings)
		{
		}

		public static void AddTreeInstanceRuntimeDataToList(List<GPUInstancerRuntimeData> runtimeDataList, List<GPUInstancerPrototype> treePrototypes, GPUInstancerTerrainSettings terrainSettings)
		{
		}

		public static void DetermineTreePrototypeType(GPUInstancerPrototype prototype)
		{
		}

		public static void ImportSpeedTree8Shader()
		{
		}

		public static void ImportSpeedTree8ShaderPopup()
		{
		}

		public static Mesh CreateCrossQuadsMeshForDetailGrass(float width, float height, string name, int quality)
		{
			return null;
		}

		public static Mesh GenerateQuadMesh(float width, float height, Rect? uvRect = null, bool centerPivotAtBottom = false, float pivotOffsetX = 0f, float pivotOffsetY = 0f)
		{
			return null;
		}

		public static List<int[]> GetDetailMapsFromTerrain(Terrain terrain, List<GPUInstancerPrototype> detailPrototypeList)
		{
			return null;
		}

		public static Bounds GenerateBoundsFromTerrainPositionAndSize(Vector3 position, Vector3 size)
		{
			return default;
		}

		public static float SampleTerrainHeight(float px, float py, float leftBottomH, float leftTopH, float rightBottomH, float rightTopH)
		{
			return 0f;
		}

		public static Vector3 ComputeTerrainNormal(float leftBottomH, float leftTopH, float rightBottomH, float scale)
		{
			return default;
		}

		public static int GCD(int[] numbers)
		{
			return 0;
		}

		public static int GCD(int a, int b)
		{
			return 0;
		}

		public static IEnumerable<int> GetDivisors(int n)
		{
			return null;
		}

		public static void AssignBillboardBinding(GPUInstancerPrototype prototype)
		{
		}

		public static void GeneratePrototypeBillboard(GPUInstancerPrototype prototype, bool forceRegenerate = false)
		{
		}

		public static Texture2D DilateBillboardTexture(Texture2D billboardTexture, int frameCount, bool isNormal)
		{
			return null;
		}

		public static void AddBillboardToRuntimeData(GPUInstancerRuntimeData runtimeData)
		{
		}

		public static Material GetBillboardMaterial(GPUInstancerPrototype prototype)
		{
			return null;
		}

		public static string GetBillboardShaderName(GPUInstancerPrototype prototype)
		{
			return null;
		}

		public static bool IsBillboardGeneratedByDefault(GPUInstancerPrototype prototype)
		{
			return false;
		}

		public static void ShowBillboardQuad(GPUInstancerPrototype prototype, Vector3 quadPos)
		{
		}

		public static void RemoveAssetsOfType(UnityEngine.Object baseAsset, Type type)
		{
		}

		public static void RemoveUnusedAssets<T>(UnityEngine.Object baseAsset, List<T> prototypeList, Type prototypeType) where T : GPUInstancerPrototype
		{
		}

		public static void AddObjectToAsset(UnityEngine.Object baseAsset, UnityEngine.Object objectToAdd)
		{
		}

		public static void SetPrototypeListFromAssets<T>(UnityEngine.Object baseAsset, List<T> prototypeList, Type prototypeType) where T : GPUInstancerPrototype
		{
		}

		public static string GetAssetGUID(UnityEngine.Object assetObject)
		{
			return null;
		}

		public static void CalculateSpatialPartitioningValuesFromTerrain(GPUInstancerSpatialPartitioningData<GPUInstancerCell> spData, Terrain terrain, float maxDetailDistance, float preferedCellSize = 0f)
		{
		}

		public static void GenerateInstancedShadersForGameObject(GPUInstancerPrototype prototype)
		{
		}

		public static bool IsShaderInstanced(Shader shader)
		{
			return false;
		}

		public static Shader CreateInstancedShader(Shader originalShader, bool useOriginal = false)
		{
			return null;
		}

		public static T[] MirrorAndFlatten<T>(this T[,] array2D)
		{
			return null;
		}

		public static T[] MirrorAndFlatten<T>(this T[,] array2D, int xBase, int yBase, int width, int height)
		{
			return null;
		}

		public static float Range(this System.Random prng, float min, float max)
		{
			return 0f;
		}

		public static void Matrix4x4ToFloatArray(this Matrix4x4 matrix4x4, float[] floatArray)
		{
		}

		public static Matrix4x4 Matrix4x4FromString(string matrixStr)
		{
			return default;
		}

		public static string Matrix4x4ToString(Matrix4x4 matrix4x4)
		{
			return null;
		}

		public static void SetMatrix4x4ToTransform(this Transform transform, Matrix4x4 matrix)
		{
		}

		public static float[] Matrix4x4ToFloatArray(this Matrix4x4 matrix4x4)
		{
			return null;
		}

		public static void SetDataSingle(this ComputeBuffer computeBuffer, Matrix4x4[] data, int managedBufferStartIndex, int computeBufferStartIndex)
		{
		}

		public static void SetDataPartial(this ComputeBuffer computeBuffer, Matrix4x4[] data, int managedBufferStartIndex, int computeBufferStartIndex, int count, ComputeBuffer managedBuffer = null, Matrix4x4[] managedData = null)
		{
		}

		public static void CopyComputeBuffer(this ComputeBuffer computeBuffer, int computeBufferStartIndex, int count, ComputeBuffer managedBuffer)
		{
		}

		public static ComputeBuffer MergeComputeBuffers(this ComputeBuffer computeBuffer, ComputeBuffer bufferToMerge, bool releaseMergedBuffers)
		{
			return null;
		}

		public static void SetGlobalPositionOffset(GPUInstancerManager manager, Vector3 offsetPosition)
		{
		}

		public static void RemoveInstancesInsideBounds(ComputeBuffer instanceDataBuffer, Vector3 center, Vector3 extents, float offset)
		{
		}

		public static void RemoveInstancesInsideBoxCollider(ComputeBuffer instanceDataBuffer, BoxCollider boxCollider, float offset)
		{
		}

		public static void RemoveInstancesInsideSphereCollider(ComputeBuffer instanceDataBuffer, SphereCollider sphereCollider, float offset)
		{
		}

		public static void RemoveInstancesInsideCapsuleCollider(ComputeBuffer instanceDataBuffer, CapsuleCollider capsuleCollider, float offset)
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

		public static void CopyTextureWithComputeShader(Texture source, Texture destination, int offsetX, int sourceMip = 0, int destinationMip = 0, bool reverseZ = true)
		{
		}

		public static void ReduceTextureWithComputeShader(Texture source, Texture destination, int offsetX)
		{
		}

		public static void StartListening(GPUInstancerEventType eventType, UnityAction listener)
		{
		}

		public static void StopListening(GPUInstancerEventType eventType, UnityAction listener)
		{
		}

		public static void TriggerEvent(GPUInstancerEventType eventType)
		{
		}

		public static void VersionControlCheckout(UnityEngine.Object assetObject)
		{
		}

		public static void VersionControlCheckout(string path)
		{
		}

		public static void SetPlatformDependentVariables()
		{
		}

		public static GPUIPlatform DeterminePlatform()
		{
			return GPUIPlatform.Default;
		}

		public static void UpdatePlatformDependentFiles()
		{
		}
	}
}
