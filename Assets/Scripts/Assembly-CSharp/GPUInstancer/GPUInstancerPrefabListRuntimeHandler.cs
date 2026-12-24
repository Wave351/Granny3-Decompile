using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerPrefabListRuntimeHandler : MonoBehaviour
	{
		public GPUInstancerPrefabManager prefabManager;

		private IEnumerable<GPUInstancerPrefab> _gpuiPrefabs;

		private bool _isIntancesAdded;

		public bool runInThreads;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void AddPrefabInstancesAsync(object param)
		{
		}

		public void RemovePrefabInstancesAsync(object param)
		{
		}

		public void SetManager(GPUInstancerPrefabManager prefabManager)
		{
		}
	}
}
