using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	public class GPUInstancerSpatialPartitioningData<T> where T : GPUInstancerCell
	{
		public int cellRowAndCollumnCountPerTerrain;

		public List<T> activeCellList;

		private Dictionary<int, T> _cellHashList;

		private List<T> _cellList;

		public void AddCell(T cell)
		{
		}

		public bool GetCell(int hash, out T cell)
		{
			cell = null;
			return false;
		}

		public List<T> GetCellList()
		{
			return null;
		}

		public void GetCell(T cell)
		{
		}

		public bool IsActiveCellUpdateRequired(Vector3 position)
		{
			return false;
		}

		public bool CalculateActiveCells(Vector3 position)
		{
			return false;
		}
	}
}
