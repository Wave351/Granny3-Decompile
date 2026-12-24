// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseDoorShed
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
			gameObject.tag = "sheddoorlocked";
		}
	}

	public virtual void Update()
	{
		AudioSource audioSource = default;
		AudioClip doorUnLockedLjud2 = default;
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("ShedDoorOpen"))
			{
				if (gameObject.tag == "ShedDoorLocked")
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
				if (GetComponent<Animation>().IsPlaying("ShedDoorLocked") && !doorLocked)
				{
					doorLocked = true;
					GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
					StartCoroutine(timerDoorlocked());
				}
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("ShedDoorClose"))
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
		if (GetComponent<Animation>().IsPlaying("ShedDoorLocked") && !doorLocked)
		{
			doorLocked = true;
			GetComponent<AudioSource>().PlayOneShot(doorLockedLjud);
			StartCoroutine(timerDoorlocked());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "sheddooropen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		GameObject gameObject2 = default;
		string text = default;
		yield return new WaitForSeconds(0.6f);
		if (!doorAlwaysLocked)
		{
			gameObject2 = gameObject;
			text = "sheddoorclosed";
		}
		else
		{
			gameObject2 = gameObject;
			text = "sheddoorlocked";
		}
		gameObject2.tag = text;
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
