// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class fadecrickers
{
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(7f);
		startFade = true;
	}

	public virtual void Update()
	{
		if (startFade)
		{
			GetComponent<AudioSource>().volume = Time.deltaTime * 0.2f + GetComponent<AudioSource>().volume;
		}
	}
}
