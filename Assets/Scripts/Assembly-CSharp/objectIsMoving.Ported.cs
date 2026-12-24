// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class objectIsMoving
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name != "ByroLoda")
		{
			if (other.gameObject.name != "Loda")
			{
				return;
			}
		}
		transform.parent = other.transform;
	}
}
