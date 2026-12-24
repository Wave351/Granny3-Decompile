using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class AstroidGenerator : MonoBehaviour
	{
		[Range(0f, 200000f)]
		public int count;

		public List<GPUInstancerPrefab> asteroidObjects;

		public GPUInstancerPrefabManager prefabManager;

		public Transform centerTransform;

		private List<GPUInstancerPrefab> asteroidInstances;

		private int instantiatedCount;

		private Vector3 center;

		private Vector3 allocatedPos;

		private Quaternion allocatedRot;

		private Vector3 allocatedLocalEulerRot;

		private Vector3 allocatedLocalScale;

		private GPUInstancerPrefab allocatedGO;

		private GameObject goParent;

		private float allocatedLocalScaleFactor;

		private int columnSize;

		private int columnSpace;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void SetRandomPosInCircle(Vector3 center, int column, float radius)
		{
		}

		private GPUInstancerPrefab InstantiateInCircle(Vector3 center, int column)
		{
			return null;
		}
	}
}
