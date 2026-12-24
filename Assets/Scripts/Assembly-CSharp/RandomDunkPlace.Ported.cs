// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class RandomDunkPlace
{
	public virtual void Start()
	{
		GameObject dunkPlace12 = default;
		int n = UnityEngine.Random.Range(1, 5);
		number = n;
		if (n == 1)
		{
			dunkPlace12 = dunkPlace1;
		}
		else if (n == 2)
		{
			dunkPlace12 = dunkPlace2;
		}
		else if (n == 3)
		{
			dunkPlace12 = dunkPlace3;
		}
		else
		{
			if (n != 4)
			{
				return;
			}
			dunkPlace12 = dunkPlace4;
		}
		dunkPlace12.SetActive(true);
	}
}
