// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class RandomKofotPlace
{
	public virtual void Start()
	{
		GameObject kofotPlace12 = default;
		int n = UnityEngine.Random.Range(1, 4);
		number = n;
		if (n == 1)
		{
			kofotPlace12 = kofotPlace1;
		}
		else if (n == 2)
		{
			kofotPlace12 = kofotPlace2;
		}
		else
		{
			if (n != 3)
			{
				return;
			}
			kofotPlace12 = kofotPlace3;
		}
		kofotPlace12.SetActive(true);
	}
}
