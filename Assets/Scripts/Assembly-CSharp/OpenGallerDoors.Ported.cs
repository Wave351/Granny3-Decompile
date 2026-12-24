// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenGallerDoors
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
			if (GetComponent<Animation>().IsPlaying("GallerDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				DoorOpen = true;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				GallerDoor.carving = enabled;
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("GallerDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorClose);
			DoorOpen = false;
			DoorMoving = true;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "gallerdooropen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "gallerdoorclosed";
		GallerDoor.carving = !enabled;
		doorLocked = false;
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorlocked()
	{
		yield return new WaitForSeconds(1f);
		doorLocked = false;
	}
}
