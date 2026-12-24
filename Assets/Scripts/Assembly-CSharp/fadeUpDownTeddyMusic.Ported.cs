// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class fadeUpDownTeddyMusic
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!playerCaught)
		{
			if (!startFade)
			{
				musicOn = false;
				startMusic = false;
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.1f;
				if (GetComponent<AudioSource>().volume == 0f)
				{
					startFade = false;
					GetComponent<AudioSource>().volume = 0f;
					GetComponent<AudioSource>().Stop();
					return;
				}
			}
			else
			{
				if (!musicOn)
				{
					GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
					if (0.7f <= GetComponent<AudioSource>().volume)
					{
						musicOn = true;
						GetComponent<AudioSource>().volume = 0.7f;
					}
				}
				if (!startMusic)
				{
					startMusic = true;
					GetComponent<AudioSource>().Play();
					return;
				}
			}
		}
		else
		{
			musicOn = false;
			startMusic = false;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.05f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				startFade = false;
				GetComponent<AudioSource>().volume = 0f;
				GetComponent<AudioSource>().Stop();
				playerCaught = false;
			}
		}
	}
}
