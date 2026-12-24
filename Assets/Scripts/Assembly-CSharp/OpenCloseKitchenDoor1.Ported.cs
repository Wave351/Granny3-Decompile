// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class OpenCloseKitchenDoor1
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("kitchenDoorNereOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorLjudOpen);
				GetComponent<Collider>().enabled = false;
				DoorOpen = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("kitchenDoorNereClose"))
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
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "kitchendoornereopen";
		GetComponent<Collider>().enabled = true;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "kitchendoornereclosed";
		GetComponent<Collider>().enabled = true;
	}
}
