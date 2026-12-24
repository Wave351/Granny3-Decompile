// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class ragdollFallSound
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "floor")
		{
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
		}
	}
}
