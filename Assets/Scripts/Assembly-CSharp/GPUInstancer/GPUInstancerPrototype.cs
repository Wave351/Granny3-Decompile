using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public abstract class GPUInstancerPrototype : ScriptableObject
	{
		public GameObject prefabObject;

		public bool isShadowCasting;

		public bool useCustomShadowDistance;

		public float shadowDistance;

		public float[] shadowLODMap;

		public bool useOriginalShaderForShadow;

		public bool cullShadows;

		public float minDistance;

		public float maxDistance;

		public bool isFrustumCulling;

		public bool isOcclusionCulling;

		public float frustumOffset;

		public float minCullingDistance;

		public float occlusionOffset;

		public int occlusionAccuracy;

		public Vector3 boundsOffset;

		public bool isLODCrossFade;

		public bool isLODCrossFadeAnimate;

		[Range(0.01f, 1f)]
		public float lodFadeTransitionWidth;

		public float lodBiasAdjustment;

		public GPUInstancerBillboard billboard;

		public bool isBillboardDisabled;

		public bool useGeneratedBillboard;

		public bool checkedForBillboardExtensions;

		public bool autoUpdateTransformData;

		public GPUInstancerTreeType treeType;

		public string warningText;

		public override string ToString()
		{
			return null;
		}
	}
}
