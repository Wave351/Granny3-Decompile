using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public class GPUInstancerBillboard
	{
		public BillboardQuality billboardQuality;

		public int atlasResolution;

		public int frameCount;

		public bool replaceLODCullWithBillboard;

		public bool isOverridingOriginalCutoff;

		public float cutoffOverride;

		[Range(0f, 1f)]
		public float billboardBrightness;

		[Range(0.01f, 1f)]
		public float billboardDistance;

		public float quadSize;

		public float yPivotOffset;

		public Texture2D albedoAtlasTexture;

		public Texture2D normalAtlasTexture;

		public bool customBillboardInLODGroup;

		public bool useCustomBillboard;

		public Mesh customBillboardMesh;

		public Material customBillboardMaterial;

		public bool isBillboardShadowCasting;

		public bool billboardFaceCamPos;
	}
}
