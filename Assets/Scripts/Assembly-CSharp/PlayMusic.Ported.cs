// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class PlayMusic
{
	public virtual void Start()
	{
		GetComponent<AudioSource>().Play();
	}

	public virtual void fadeUp()
	{
		GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
	}

	public virtual void fadeDown()
	{
		GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.2f;
	}

	public virtual void stopAudio()
	{
		GetComponent<AudioSource>().Stop();
	}
}
