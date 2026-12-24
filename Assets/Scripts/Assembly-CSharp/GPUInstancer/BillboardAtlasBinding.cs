using System;
using UnityEngine;

namespace GPUInstancer
{
	[Serializable]
	public class BillboardAtlasBinding
	{
		public GameObject prefab;

		public int atlasResolution;

		public int frameCount;

		public Texture2D albedoAtlasTexture;

		public Texture2D normalAtlasTexture;

		public float quadSize;

		public float yPivotOffset;

		public string modifiedDate;

		public BillboardAtlasBinding(GameObject prefab, int atlasResolution, int frameCount, Texture2D albedoAtlasTexture, Texture2D normalAtlasTexture, float quadSize, float yPivotOffset)
		{
		}
	}
}
