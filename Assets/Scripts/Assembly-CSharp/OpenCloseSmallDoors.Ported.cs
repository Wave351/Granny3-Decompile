// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseSmallDoors
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DiffData") == 4)
		{
			NavMeshObstacle navMeshObstacle = GetComponent<NavMeshObstacle>();
			obs = navMeshObstacle;
			navMeshObstacle.enabled = false;
		}
	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("SmallDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				DoorOpen = true;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				Innerdoor.carving = enabled;
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				if (GetComponent<Animation>().IsPlaying("SmallDoorLocked") && !doorLocked)
				{
					doorLocked = true;
					GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
					StartCoroutine(timerDoorlocked());
				}
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("SmallDoorClose"))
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
		if (GetComponent<Animation>().IsPlaying("SmallDoorLocked") && !doorLocked)
		{
			doorLocked = true;
			GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
			StartCoroutine(timerDoorlocked());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(1f);
		gameObject.tag = "smalldoorOpen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(1f);
		gameObject.tag = "smalldoorClosed";
		Innerdoor.carving = !enabled;
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorlocked()
	{
		yield return new WaitForSeconds(1f);
		doorLocked = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!DoorMoving)
		{
			if (other.gameObject.tag == "Player")
			{
				Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<CharacterController>(), false);
			}
		}
		else if (other.gameObject.tag == "Player")
		{
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
			return;
		}
	}
}
