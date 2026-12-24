using UnityEngine;

namespace GPUInstancer
{
	public abstract class GPUInstancerCell
	{
		internal static readonly int[] _primes;

		public Bounds cellBounds;

		public Bounds cellInnerBounds;

		public int coordX;

		public int coordY;

		public int coordZ;

		public bool isActive;

		public int CalculateHash()
		{
			return 0;
		}

		public static int CalculateHash(int coordX, int coordY, int coordZ)
		{
			return 0;
		}
	}
}
