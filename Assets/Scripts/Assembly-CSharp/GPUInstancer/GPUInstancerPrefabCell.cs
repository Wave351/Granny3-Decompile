using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerPrefabCell : GPUInstancerCell
	{
		public Dictionary<int, List<Matrix4x4>> prefabInstanceList;

		public GPUInstancerPrefabCell(int coordX, int coordY, int coordZ)
		{
		}
	}
}
