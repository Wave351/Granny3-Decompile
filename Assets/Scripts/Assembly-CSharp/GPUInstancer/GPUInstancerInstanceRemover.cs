using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerInstanceRemover : MonoBehaviour
	{
		public bool useBounds;

		public List<Collider> selectedColliders;

		public bool removeFromDetailManagers;

		public bool removeFromTreeManagers;

		public bool removeFromPrefabManagers;

		public bool removeAtUpdate;

		public float offset;

		public bool onlyRemoveSelectedPrototypes;

		public List<GPUInstancerPrototype> selectedPrototypes;

		private void Reset()
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
