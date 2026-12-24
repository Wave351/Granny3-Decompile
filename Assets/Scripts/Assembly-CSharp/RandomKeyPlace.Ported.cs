// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class RandomKeyPlace
{
	public virtual void Start()
	{
		GameObject keyPlace12 = default;
		int n = UnityEngine.Random.Range(1, 4);
		number = n;
		if (n == 1)
		{
			keyPlace12 = keyPlace1;
		}
		else if (n == 2)
		{
			keyPlace12 = keyPlace2;
		}
		else
		{
			if (n != 3)
			{
				return;
			}
			keyPlace12 = keyPlace3;
		}
		keyPlace12.SetActive(true);
	}
}
