// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class GrannySounds
{
	public virtual void Start()
	{

	}

	public virtual void startGrannySound()
	{
		AudioClip[] talk = Talk;
		GetComponent<AudioSource>().clip = talk[UnityEngine.Random.Range(0, talk.Length)];
		GetComponent<AudioSource>().Play();
	}

	public virtual void grannySkrattar()
	{
		AudioClip[] see = See;
		GetComponent<AudioSource>().clip = see[UnityEngine.Random.Range(0, see.Length)];
		GetComponent<AudioSource>().Play();
	}
}
