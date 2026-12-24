// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class soundEffects2
{
	public virtual void Start()
	{
		GetComponent<AudioSource>().clip = sword;
	}

	public virtual void swordSwing()
	{
		GetComponent<AudioSource>().clip = sword;
		GetComponent<AudioSource>().Play();
	}

	public virtual void slendrinaPain()
	{
		GetComponent<AudioSource>().clip = pain;
		GetComponent<AudioSource>().Play();
	}

	public virtual void slendrinaDie()
	{
		GetComponent<AudioSource>().clip = die;
		GetComponent<AudioSource>().Play();
	}
}
