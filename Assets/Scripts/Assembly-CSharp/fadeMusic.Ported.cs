// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class fadeMusic
{
	public virtual void Update()
	{
		if (!playMusic)
		{
			if (musicOn)
			{
				musicOn = false;
				GetComponent<AudioSource>().Stop();
			}
		}
		else if (!musicOn)
		{
			musicOn = true;
			GetComponent<AudioSource>().Play();
		}
		if (!momHunting)
		{
			if (stopFade)
			{
				playMusic = true;
				GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
				if (0.3f < GetComponent<AudioSource>().volume)
				{
					stopFade = false;
					GetComponent<AudioSource>().volume = 0.3f;
				}
			}
		}
		else if (!stopFade)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.2f;
			if (GetComponent<AudioSource>().volume <= 0f)
			{
				stopFade = true;
				GetComponent<AudioSource>().volume = 0f;
				playMusic = false;
				return;
			}
		}
	}
}
