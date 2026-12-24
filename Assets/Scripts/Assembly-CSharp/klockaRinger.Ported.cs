// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class klockaRinger
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (startKlock)
		{
			startKlock = false;
			GetComponent<AudioSource>().PlayOneShot(klockljud);
			gameObject.GetComponent<Animation>().Play("Klocka");
		}
	}
}
