// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class soundEffectsMenu
{
	public virtual void Start()
	{
		Time.timeScale = 1f;
		AudioListener.pause = false;
		AudioListener.volume = 1f;
	}

	public virtual void buttonClick()
	{
		GetComponent<AudioSource>().PlayOneShot(knappLjud);
	}
}
