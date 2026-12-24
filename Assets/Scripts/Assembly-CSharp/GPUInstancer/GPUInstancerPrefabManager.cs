using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	[ExecuteInEditMode]
	public class GPUInstancerPrefabManager : GPUInstancerManager
	{
		[SerializeField]
		public List<RegisteredPrefabsData> registeredPrefabs;

		[SerializeField]
		public List<GameObject> prefabList;

		public bool enableMROnManagerDisable;

		public bool enableMROnRemoveInstance;

		protected List<GPUInstancerModificationCollider> _modificationColliders;

		protected Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>> _registeredPrefabsRuntimeData;

		protected List<IPrefabVariationData> _variationDataList;

		protected bool _addRemoveInProgress;

		public override void Awake()
		{
		}

		public override void Reset()
		{
		}

		public override void Update()
		{
		}

		public override void ClearInstancingData()
		{
		}

		public override void GeneratePrototypes(bool forceNew = false)
		{
		}

		public override void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
		}

		public override void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
		}

		public virtual void InitializeRuntimeDataRegisteredPrefabs(int additionalBufferSize = 0)
		{
		}

		public virtual GPUInstancerRuntimeData InitializeRuntimeDataForPrefabPrototype(GPUInstancerPrefabPrototype p, int additionalBufferSize = 0)
		{
			return null;
		}

		public virtual void SetRenderersEnabled(GPUInstancerPrefab prefabInstance, bool enabled)
		{
		}

		public virtual void DisableIntancingForInstance(GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
		}

		public virtual void EnableInstancingForInstance(GPUInstancerPrefab prefabInstance, bool setRenderersDisabled = true)
		{
		}

		public virtual void UpdateTransformDataForInstance(GPUInstancerPrefab prefabInstance)
		{
		}

		public virtual void AddPrefabInstance(GPUInstancerPrefab prefabInstance, bool automaticallyIncreaseBufferSize = false)
		{
		}

		public virtual void AddPrefabInstances(IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
		}

		public virtual void AddPrefabInstances(GPUInstancerPrefabPrototype prototype, IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
		}

		public virtual void UpdateInstanceDataArray(GPUInstancerRuntimeData runtimeData, List<GPUInstancerPrefab> prefabList, bool isThreading = false)
		{
		}

		public virtual void RemovePrefabInstance(GPUInstancerPrefab prefabInstance, bool setRenderersEnabled = true)
		{
		}

		public virtual void RemovePrefabInstances(IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
		}

		public virtual void RemovePrefabInstances(GPUInstancerPrefabPrototype prototype, IEnumerable<GPUInstancerPrefab> prefabInstances, bool isThreading = false)
		{
		}

		public virtual void RegisterPrefabsInScene()
		{
		}

		public virtual void RegisterPrefabInstanceList(IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
		}

		public virtual void UnregisterPrefabInstanceList(IEnumerable<GPUInstancerPrefab> prefabInstanceList)
		{
		}

		public virtual void ClearRegisteredPrefabInstances()
		{
		}

		public void ClearRegisteredPrefabInstances(GPUInstancerPrototype p)
		{
		}

		public virtual PrefabVariationData<T> DefinePrototypeVariationBuffer<T>(GPUInstancerPrefabPrototype prototype, string bufferName)
		{
			return null;
		}

		public virtual void UpdateVariationData<T>(GPUInstancerPrefab prefabInstance, string bufferName, T value)
		{
		}

		public virtual PrefabVariationData<T> DefineAndAddVariationFromArray<T>(GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray)
		{
			return null;
		}

		public virtual PrefabVariationData<T> UpdateVariationsFromArray<T>(GPUInstancerPrefabPrototype prototype, string bufferName, T[] variationArray, int arrayStartIndex = 0, int bufferStartIndex = 0, int count = 0)
		{
			return null;
		}

		public virtual GPUInstancerPrefabPrototype DefineGameObjectAsPrefabPrototypeAtRuntime(GameObject prototypeGameObject, bool attachScript = true)
		{
			return null;
		}

		public virtual void AddInstancesToPrefabPrototypeAtRuntime(GPUInstancerPrefabPrototype prefabPrototype, IEnumerable<GameObject> instances)
		{
		}

		public virtual void RemovePrototypeAtRuntime(GPUInstancerPrefabPrototype prefabPrototype)
		{
		}

		public virtual void AddRegisteredPrefab(GPUInstancerPrefab prefabInstance)
		{
		}

		public virtual void AddRuntimeRegisteredPrefab(GPUInstancerPrefab prefabInstance)
		{
		}

		public virtual void AddModificationCollider(GPUInstancerModificationCollider modificationCollider)
		{
		}

		public virtual int GetEnabledPrefabCount()
		{
			return 0;
		}

		public virtual Dictionary<GPUInstancerPrototype, List<GPUInstancerPrefab>> GetRegisteredPrefabsRuntimeData()
		{
			return null;
		}
	}
}
