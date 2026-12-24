// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class openElectricDoor
{
	private void Start()
	{

	}

	private void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("ElectricDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				DoorOpen = true;
				DoorMoving = true;
				StartCoroutine(timerDooropen());
			}
		}
		if (GetComponent<Animation>().IsPlaying("ElectricDoorClose"))
		{
			DoorOpen = false;
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.6f);
		DoorMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!DoorMoving)
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), false);
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			return;
		}
	}
}
