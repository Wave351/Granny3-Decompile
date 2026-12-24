// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class TriggerV
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "platta")
		{
			plattaV.GetComponent<plattaflyttas>().V = false;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "platta")
		{
			plattaV.GetComponent<plattaflyttas>().V = true;
		}
	}
}
