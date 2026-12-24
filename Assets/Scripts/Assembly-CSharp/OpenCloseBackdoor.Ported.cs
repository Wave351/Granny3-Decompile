// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseBackdoor
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		AudioSource audioSource = default;
		AudioClip doorUnLockedLjud2 = default;
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("BackDoorOpen"))
			{
				if (gameObject.tag == "innerdoorLocked")
				{
					audioSource = GetComponent<AudioSource>();
					doorUnLockedLjud2 = doorUnLockedLjud;
				}
				else
				{
					audioSource = GetComponent<AudioSource>();
					doorUnLockedLjud2 = doorOpen;
				}
				audioSource.PlayOneShot(doorUnLockedLjud2);
				DoorOpen = true;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				Innerdoor.carving = enabled;
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				if (GetComponent<Animation>().IsPlaying("BackDoorLocked") && !doorLocked)
				{
					doorLocked = true;
					GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
					StartCoroutine(timerDoorlocked());
				}
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("BackDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorClose);
			DoorOpen = false;
			DoorMoving = true;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
		if (DoorOpen)
		{
			return;
		}
		if (GetComponent<Animation>().IsPlaying("BackDoorLocked") && !doorLocked)
		{
			doorLocked = true;
			GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
			StartCoroutine(timerDoorlocked());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(1f);
		gameObject.tag = "innerdoorOpen";
		DoorMoving = false;
		yield return new WaitForSeconds(3f);
		gameObject.GetComponent<Animation>().Play("InnerdoorClose");
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(1f);
		gameObject.tag = "innerdoorLocked";
		Innerdoor.carving = !enabled;
		doorLocked = false;
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorlocked()
	{
		yield return new WaitForSeconds(1.3f);
		doorLocked = false;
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
