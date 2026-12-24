// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class backgroundSound
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (fadeUp)
		{
			fadeDown = false;
			GetComponent<AudioSource>().volume = Time.deltaTime * 0.3f + GetComponent<AudioSource>().volume;
			if (0.35f < GetComponent<AudioSource>().volume)
			{
				fadeUp = false;
				GetComponent<AudioSource>().volume = 0.35f;
			}
		}
		if (fadeDown)
		{
			fadeUp = false;
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.3f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				fadeDown = false;
				GetComponent<AudioSource>().volume = 0f;
			}
		}
	}
}
