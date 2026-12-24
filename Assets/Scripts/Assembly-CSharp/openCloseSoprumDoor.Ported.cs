// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class openCloseSoprumDoor
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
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
			if (GetComponent<Animation>().IsPlaying("soprumsDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorSound);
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
		if (GetComponent<Animation>().IsPlaying("soprumsDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorSound);
			DoorOpen = false;
			DoorMoving = true;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		doorTrigger.SetActive(false);
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "soprumopen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.6f);
		gameObject.tag = "soprumclosed";
		Innerdoor.carving = !enabled;
		DoorMoving = false;
		doorTrigger.SetActive(true);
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
