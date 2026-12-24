// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class TriggerBats
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "floor")
		{
			bats.SetActive(true);
			UnityEngine.Object.Destroy(triggerHolder);
		}
	}
}
