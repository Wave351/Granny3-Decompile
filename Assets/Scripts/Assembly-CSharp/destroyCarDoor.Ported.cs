// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class destroyCarDoor
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (destroyBrokenCardorr)
		{
			float num = brokenCardoorTimer - Time.deltaTime;
			brokenCardoorTimer = num;
			if (num <= 0f)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	public destroyCarDoor()
	{
		brokenCardoorTimer = 20f;
	}
}
