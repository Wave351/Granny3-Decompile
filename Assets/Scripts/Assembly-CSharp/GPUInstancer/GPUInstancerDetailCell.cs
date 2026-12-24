using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerDetailCell : GPUInstancerCell
	{
		public Dictionary<int, Matrix4x4[]> detailInstanceList;

		public Dictionary<int, ComputeBuffer> detailInstanceBuffers;

		public float[] heightMapData;

		public List<int[]> detailMapData;

		public List<int> totalDetailCounts;

		public Vector3 instanceStartPosition;

		public GPUInstancerDetailCell(int coordX, int coordZ)
		{
		}
	}
}
