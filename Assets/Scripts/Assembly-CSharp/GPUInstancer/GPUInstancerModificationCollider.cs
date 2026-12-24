using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerModificationCollider : MonoBehaviour
	{
		public GPUInstancerPrefabManager prefabManager;

		private List<GPUInstancerPrefab> _enteredInstances;

		private Collider _collider;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void OnTriggerEnter(Collider collider)
		{
		}

		public bool IsInsideCollider(GPUInstancerPrefab prefabInstance)
		{
			return false;
		}

		public void AddEnteredInstance(GPUInstancerPrefab prefabInstance)
		{
		}

		public int GetEnteredInstanceCount()
		{
			return 0;
		}
	}
}
