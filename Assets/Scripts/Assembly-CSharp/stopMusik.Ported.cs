// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class stopMusik
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			AudioSource audioSource = GetComponent<AudioSource>();
			if (audioSource != null)
			{
				audioSource.Play();
				return;
			}
		}
		else
		{
			AudioSource audioSource2 = GetComponent<AudioSource>();
			if (audioSource2 != null)
			{
				audioSource2.Stop();
				return;
			}
		}
		throw new System.NullReferenceException();
	}

	public virtual void Update()
	{

	}

	public virtual void turnOn()
	{
		musicOnOff = true;
		PlayerPrefs.SetInt("musikOnOff", 0);
		GetComponent<AudioSource>().Play();
	}

	public virtual void turnOff()
	{
		musicOnOff = false;
		PlayerPrefs.SetInt("musikOnOff", 1);
		GetComponent<AudioSource>().Stop();
	}

	public stopMusik()
	{
		musicOnOff = true;
	}
}
