// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class SoundEffectsPlayerInBed
{
	public virtual void Start()
	{

	}

	public virtual void startTextSound()
	{
		GetComponent<AudioSource>().clip = startText;
		GetComponent<AudioSource>().Play();
	}
}
