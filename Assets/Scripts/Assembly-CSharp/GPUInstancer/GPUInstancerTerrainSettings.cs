using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerTerrainSettings : ScriptableObject
	{
		public string terrainDataGUID;

		public float maxDetailDistance;

		[Range(0f, 2500f)]
		public float maxTreeDistance;

		public Vector2 windVector;

		public Texture2D healthyDryNoiseTexture;

		public Texture2D windWaveNormalTexture;

		public bool autoSPCellSize;

		[Range(25f, 500f)]
		public int preferedSPCellSize;

		[Range(0f, 1f)]
		public float detailDensity;

		public string warningText;

		public Texture2D GetHealthyDryNoiseTexture(GPUInstancerDetailPrototype detailPrototype)
		{
			return null;
		}
	}
}
