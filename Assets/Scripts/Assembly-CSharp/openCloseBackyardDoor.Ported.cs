// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class openCloseBackyardDoor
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
			if (GetComponent<Animation>().IsPlaying("HouseDoorOpen"))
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
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("HouseDoorClose"))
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
		gameObject.tag = "innerdoorOpen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "innerdoorClosed";
		Innerdoor.carving = !enabled;
		DoorMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		Collider collider = default;
		Collider collider2 = default;
		bool flag = default;
		if (!DoorMoving)
		{
			collider = GetComponent<Collider>();
			collider2 = other.GetComponent<Collider>();
			flag = false;
		}
		else
		{
			if (other.gameObject.tag != "Player")
			{
				if (other.gameObject.tag == "Baby" && !DoorMoving && !DoorOpen)
				{
					animHolder.GetComponent<Animation>().Play("HouseDoorOpen");
				}
				return;
			}
			collider = GetComponent<Collider>();
			collider2 = other.GetComponent<Collider>();
			flag = true;
		}
		Physics.IgnoreCollision(collider, collider2, flag);
		if (other.gameObject.tag == "Baby" && !DoorMoving && !DoorOpen)
		{
			animHolder.GetComponent<Animation>().Play("HouseDoorOpen");
		}
	}
}
