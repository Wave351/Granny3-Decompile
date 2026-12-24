// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseGarde1
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("LockerDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorLjud);
				GetComponent<Collider>().enabled = false;
				DoorOpen = true;
				gameObject.tag = "Untagged";
				Innerdoor.carving = enabled;
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("LockerDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjudClose);
			GetComponent<Collider>().enabled = false;
			DoorOpen = false;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.3f);
		gameObject.tag = "gardedooropen";
		GetComponent<Collider>().enabled = true;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.2f);
		gameObject.tag = "gardedoorclosed";
		Innerdoor.carving = !enabled;
		GetComponent<Collider>().enabled = true;
	}
}
