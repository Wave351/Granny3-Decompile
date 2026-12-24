// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class camLampBlink
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (startBlink)
		{
			startBlink = false;
			StartCoroutine(blinking());
		}
	}

	public virtual IEnumerator blinking()
	{
		if (!soundOff)
		{
			gameObject.GetComponent<Renderer>().material.mainTexture = grey;
			yield return new WaitForSeconds(0.5f);
			gameObject.GetComponent<Renderer>().material.mainTexture = red;
			if (!soundOff)
			{
				GetComponent<AudioSource>().PlayOneShot(pipljud);
			}
			yield return new WaitForSeconds(0.5f);
			startBlink = true;
		}
		else
		{
			gameObject.GetComponent<Renderer>().material.mainTexture = grey;
		}
	}
}
