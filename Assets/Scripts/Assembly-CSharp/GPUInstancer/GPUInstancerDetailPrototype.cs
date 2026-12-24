using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public class GPUInstancerDetailPrototype : GPUInstancerPrototype
	{
		public int prototypeIndex;

		public DetailRenderMode detailRenderMode;

		public bool usePrototypeMesh;

		public Texture2D prototypeTexture;

		public bool useCustomMaterialForTextureDetail;

		public Material textureDetailCustomMaterial;

		[Range(0f, 1f)]
		public float detailDensity;

		public bool useCrossQuads;

		[Range(1f, 4f)]
		public int quadCount;

		public bool isBillboard;

		[Range(0.5f, 1f)]
		public float billboardDistance;

		public bool billboardDistanceDebug;

		public Color billboardDistanceDebugColor;

		public bool billboardFaceCamPos;

		public Color detailHealthyColor;

		public Color detailDryColor;

		public float noiseSpread;

		[Range(0f, 1f)]
		public float ambientOcclusion;

		[Range(0f, 1f)]
		public float gradientPower;

		public Color windWaveTintColor;

		[Range(0f, 1f)]
		public float windIdleSway;

		public bool windWavesOn;

		[Range(0f, 1f)]
		public float windWaveSize;

		[Range(0f, 1f)]
		public float windWaveTint;

		[Range(0f, 1f)]
		public float windWaveSway;

		public Vector4 detailScale;

		public bool useCustomHealthyDryNoiseTexture;

		public Texture2D healthyDryNoiseTexture;

		public override string ToString()
		{
			return null;
		}
	}
}
