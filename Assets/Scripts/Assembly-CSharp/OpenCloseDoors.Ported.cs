// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseDoors
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			NavMeshObstacle navMeshObstacle = GetComponent<NavMeshObstacle>();
			obs = navMeshObstacle;
			navMeshObstacle.enabled = false;
		}
		if (doorAlwaysLocked)
		{
			gameObject.tag = "innerdoorlocked";
			lockpickCollider.SetActive(true);
		}
	}

	public virtual void Update()
	{
		AudioSource audioSource = default;
		AudioClip doorUnLockedLjud2 = default;
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("HouseDoorOpen"))
			{
				if (gameObject.tag == "HouseDoorLocked")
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
				lockpickCollider.SetActive(false);
			}
			if (!DoorOpen)
			{
				if (GetComponent<Animation>().IsPlaying("HouseDoorLocked") && !doorLocked)
				{
					doorLocked = true;
					GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
					StartCoroutine(timerDoorlocked());
				}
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
		if (DoorOpen)
		{
			return;
		}
		if (GetComponent<Animation>().IsPlaying("HouseDoorLocked") && !doorLocked)
		{
			doorLocked = true;
			GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
			StartCoroutine(timerDoorlocked());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.4f);
		gameObject.tag = "innerdooropen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.4f);
		if (!doorAlwaysLocked)
		{
			gameObject.tag = "innerdoorclosed";
		}
		else
		{
			gameObject.tag = "innerdoorlocked";
			lockpickCollider.SetActive(true);
		}
		Innerdoor.carving = !enabled;
		doorLocked = false;
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorlocked()
	{
		yield return new WaitForSeconds(0.5f);
		doorLocked = false;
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
				if (other.gameObject.tag == "granny")
				{
					if (gameObject.tag == "innerdoorclosed")
					{
						gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
					}
				}
				if (other.gameObject.tag == "granpa")
				{
					if (gameObject.tag == "innerdoorclosed")
					{
						gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
					}
				}
				return;
			}
			collider = GetComponent<Collider>();
			collider2 = other.GetComponent<Collider>();
			flag = true;
		}
		Physics.IgnoreCollision(collider, collider2, flag);
		if (other.gameObject.tag == "granny")
		{
			if (gameObject.tag == "innerdoorclosed")
			{
				gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
			}
		}
		if (other.gameObject.tag == "granpa")
		{
			if (gameObject.tag == "innerdoorclosed")
			{
				gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
			}
		}
	}
}
