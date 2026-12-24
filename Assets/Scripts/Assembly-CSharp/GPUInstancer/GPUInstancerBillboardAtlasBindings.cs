using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerBillboardAtlasBindings : ScriptableObject
	{
		public List<BillboardAtlasBinding> billboardAtlasBindings;

		public BillboardAtlasBinding GetBillboardAtlasBinding(GameObject prefab, int atlasResolution, int frameCount)
		{
			return null;
		}

		public void ResetBillboardAtlases()
		{
		}

		public void ClearEmptyBillboardAtlases()
		{
		}

		public void AddBillboardAtlas(GameObject prefab, int atlasResolution, int frameCount, Texture2D albedoAtlasTexture, Texture2D normalAtlasTexture, float quadSize, float yPivotOffset)
		{
		}

		public void RemoveBillboardAtlas(BillboardAtlasBinding billboardAtlasBinding)
		{
		}

		public bool IsBillboardAtlasExists(GameObject prefab)
		{
			return false;
		}

		public bool DeleteBillboardTextures(GPUInstancerPrototype selectedPrototype)
		{
			return false;
		}
	}
}
