using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerPrefabRuntimeHandler : MonoBehaviour
	{
		[HideInInspector]
		public GPUInstancerPrefab gpuiPrefab;

		private GPUInstancerPrefabManager _prefabManager;

		private static Dictionary<GPUInstancerPrefabPrototype, GPUInstancerPrefabManager> _managerDictionary;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private GPUInstancerPrefabManager GetPrefabManager()
		{
			return null;
		}
	}
}
