using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerPrefab : MonoBehaviour
	{
		[HideInInspector]
		public GPUInstancerPrefabPrototype prefabPrototype;

		[HideInInspector]
		public int gpuInstancerID;

		[HideInInspector]
		public PrefabInstancingState state;

		public Dictionary<string, object> variationDataList;

		protected bool _isTransformSet;

		protected Transform _instanceTransform;

		protected bool _isMatrixSet;

		protected Matrix4x4 _localToWorldMatrix;

		public virtual void AddVariation<T>(string bufferName, T value)
		{
		}

		public virtual Transform GetInstanceTransform(bool forceNew = false)
		{
			return null;
		}

		public virtual Matrix4x4 GetLocalToWorldMatrix(bool forceNew = false)
		{
			return default;
		}

		public virtual void SetupPrefabInstance(GPUInstancerRuntimeData runtimeData, bool forceNew = false)
		{
		}
	}
}
