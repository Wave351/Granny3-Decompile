// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class OpenCloseOldDoor
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("InnerdoorOpen"))
			{
				DoorOpen = true;
				gameObject.tag = "Untagged";
				doorStop.GetComponent<enableDisableCarve>().doorOpenCarve = true;
				GetComponent<Collider>().enabled = false;
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				if (DoorBlocked)
				{
					gameObject.tag = "doorLockedNoKey";
				}
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("InnerdoorClose"))
		{
			DoorOpen = false;
			gameObject.tag = "Untagged";
			doorStop.GetComponent<enableDisableCarve>().doorOpenCarve = false;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDoorclosed());
		}
		if (DoorBlocked)
		{
			gameObject.tag = "doorLockedNoKey";
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(2f);
		gameObject.tag = "doorOpen";
		GetComponent<Collider>().enabled = true;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		if (!DoorBlocked)
		{
			yield return new WaitForSeconds(2f);
			gameObject.tag = "doorClosed";
			GetComponent<Collider>().enabled = true;
		}
		else
		{
			yield return new WaitForSeconds(1f);
			GetComponent<Collider>().enabled = true;
		}
	}
}
