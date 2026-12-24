// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class playerFallingSound
{
	public virtual void Update()
	{
		if (!soundPlaying)
		{
			float deltaTime = Time.deltaTime;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - (deltaTime + deltaTime);
			if (!soundPlaying)
			{
				return;
			}
		}
		if (fadingSound)
		{
			GetComponent<AudioSource>().volume = Time.deltaTime * 2.2f + GetComponent<AudioSource>().volume;
			if (0.6f <= GetComponent<AudioSource>().volume)
			{
				fadingSound = false;
			}
		}
	}

	public virtual void playerFalling()
	{
		if (!soundPlaying)
		{
			GetComponent<AudioSource>().clip = fallWindSound;
			GetComponent<AudioSource>().Play();
			soundPlaying = true;
			fadingSound = true;
		}
	}

	public virtual void playerFallingNot()
	{
		if (soundPlaying)
		{
			soundPlaying = false;
		}
	}
}
