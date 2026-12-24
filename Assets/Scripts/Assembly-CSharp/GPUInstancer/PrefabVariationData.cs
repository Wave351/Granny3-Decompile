using UnityEngine;

namespace GPUInstancer
{
	public class PrefabVariationData<T> : IPrefabVariationData
	{
		public GPUInstancerPrefabPrototype prototype;

		public string bufferName;

		public ComputeBuffer variationBuffer;

		public T[] dataArray;

		public T defaultValue;

		public PrefabVariationData(GPUInstancerPrefabPrototype prototype, string bufferName, T defaultValue = default(T))
		{
		}

		public void InitializeBufferAndArray(int count, bool setDefaults = true)
		{
		}

		public void SetArrayAndInitializeBuffer(T[] dataArray)
		{
		}

		public void SetInstanceData(GPUInstancerPrefab prefabInstance)
		{
		}

		public void SetBufferData(int managedBufferStartIndex, int computeBufferStartIndex, int count)
		{
		}

		public void SetVariation(MaterialPropertyBlock mpb)
		{
		}

		public void SetNewBufferSize(int newCount)
		{
		}

		public GPUInstancerPrefabPrototype GetPrototype()
		{
			return null;
		}

		public string GetBufferName()
		{
			return null;
		}

		public void ReleaseBuffer()
		{
		}
	}
}
