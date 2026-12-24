// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class fadeBGsoundsBR
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			Sound1.GetComponent<backgroundSound>().fadeDown = true;
			Sound2.GetComponent<backgroundSound>().fadeUp = true;
			landSoundTrigger.SetActive(true);
			return;
		}
	}
}
