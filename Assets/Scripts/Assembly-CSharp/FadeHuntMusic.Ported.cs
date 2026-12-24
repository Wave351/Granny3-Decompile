// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class FadeHuntMusic
{
	public virtual void Start()
	{
		GetComponent<AudioSource>().clip = huntingMusic;
	}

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
		if (!momHunt)
		{
			if (stopFade)
			{
				musicHolder.GetComponent<fadeMusic>().momHunting = false;
				GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.1f;
				if (GetComponent<AudioSource>().volume <= 0f)
				{
					stopFade = false;
					GetComponent<AudioSource>().volume = 0f;
					playMusic = false;
				}
			}
		}
		else if (!stopFade)
		{
			GameObject musicHolder2 = musicHolder;
			playMusic = true;
			musicHolder2.GetComponent<fadeMusic>().momHunting = true;
			GetComponent<AudioSource>().volume = Time.deltaTime * 0.3f + GetComponent<AudioSource>().volume;
			if (0.5f < GetComponent<AudioSource>().volume)
			{
				stopFade = true;
				GetComponent<AudioSource>().volume = 0.5f;
				return;
			}
		}
	}

	public virtual void fightSlendrina()
	{
		GetComponent<AudioSource>().clip = fightSlendrinaMusic;
	}

	public virtual void NotfightSlendrina()
	{
		GetComponent<AudioSource>().clip = huntingMusic;
	}

	public virtual void headHuntStarts()
	{
		GetComponent<AudioSource>().clip = headHuntMusic;
	}

	public virtual void bookMusicStarts()
	{
		GetComponent<AudioSource>().clip = bookMusic;
		GetComponent<AudioSource>().loop = false;
	}
}
