// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class OpenCloseLoda4
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("lodaOldOut"))
			{
				GetComponent<AudioSource>().PlayOneShot(LodaUt);
				DoorOpen = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("lodaOldIn"))
		{
			GetComponent<AudioSource>().PlayOneShot(LodaIn);
			DoorOpen = false;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "lodaoldute";
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "lodaoldinne";
	}
}
