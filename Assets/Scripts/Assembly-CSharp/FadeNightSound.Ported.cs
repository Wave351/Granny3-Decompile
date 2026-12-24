// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class FadeNightSound
{
	public virtual void Start()
	{
		gameStart = true;
	}

	public virtual void Update()
	{
		if (soundHigh)
		{
			if (GetComponent<AudioSource>().volume < 0.4f)
			{
				GetComponent<AudioSource>().volume = Time.deltaTime * 0.4f + GetComponent<AudioSource>().volume;
				if (0.4f < GetComponent<AudioSource>().volume)
				{
					soundHigh = false;
					GetComponent<AudioSource>().volume = 0.4f;
				}
			}
		}
		if (soundLow)
		{
			if (GetComponent<AudioSource>().volume <= 0.4f)
			{
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.4f;
				if (GetComponent<AudioSource>().volume < 0.15f)
				{
					soundLow = false;
					GetComponent<AudioSource>().volume = 0.15f;
				}
			}
			if (soundLow)
			{
				soundHigh = false;
			}
		}
		if (soundHigh)
		{
			soundLow = false;
		}
		if (gameStart)
		{
			GetComponent<AudioSource>().volume = Time.deltaTime * 0.05f + GetComponent<AudioSource>().volume;
			if (0.4f <= GetComponent<AudioSource>().volume)
			{
				gameStart = false;
				GetComponent<AudioSource>().volume = 0.4f;
			}
		}
	}

	public virtual void fadeUp()
	{
		soundHigh = true;
	}

	public virtual void fadeDown()
	{
		soundLow = true;
	}

	public virtual void stopAudio()
	{
		GetComponent<AudioSource>().Stop();
	}
}
