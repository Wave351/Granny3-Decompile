// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class disableKinematic
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !done)
		{
			done = true;
			gameObject.GetComponent<Rigidbody>().isKinematic = false;
			GetComponent<AudioSource>().PlayOneShot(sound);
		}
	}
}
