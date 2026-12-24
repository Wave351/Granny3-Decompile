// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class maniacBreath
{
	public virtual void Start()
	{
		AudioSource audioSource = GetComponent<AudioSource>();
		GetComponent<AudioSource>().Play();
		audioSource.clip = breathSlow;
	}

	public virtual void stopAudio()
	{

	}

	public virtual void maniacBreathSlow()
	{
		GetComponent<AudioSource>().clip = breathSlow;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniacBreathFast()
	{
		GetComponent<AudioSource>().clip = breathFast;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniachurt()
	{
		GetComponent<AudioSource>().clip = hurt;
		GetComponent<AudioSource>().Play();
	}

	public virtual void maniafreezed()
	{
		GetComponent<AudioSource>().clip = freezed;
		GetComponent<AudioSource>().Play();
	}
}
