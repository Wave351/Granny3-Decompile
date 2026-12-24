// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class LastPlayerSighting
{
	public virtual void Awake()
	{

	}

	public virtual void Update()
	{
		SwitchAlarms();
		MusicFading();
	}

	public virtual void SwitchAlarms()
	{

	}

	public virtual void MusicFading()
	{

	}

	public LastPlayerSighting()
	{
		position = new Vector3(1000f, 1000f, 1000f);
		resetPosition = new Vector3(1000f, 1000f, 1000f);
		lightHighIntensity = 0.25f;
		fadeSpeed = 7f;
		musicFadeSpeed = 1f;
	}
}
