// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseTrainDoor3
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
			if (GetComponent<Animation>().IsPlaying("TrainDoorOpen"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				DoorOpen = true;
				DoorMoving = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("TrainDoorClose"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorOpen);
			DoorOpen = false;
			DoorMoving = true;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.3f);
		gameObject.tag = "traindooropen";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.2f);
		gameObject.tag = "traindoorclosed";
		DoorMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (gameObject.tag == "traindoorclosed")
			{
				gameObject.GetComponent<Animation>().Play("TrainDoorOpen");
			}
		}
		if (other.gameObject.tag == "granpa")
		{
			if (gameObject.tag == "traindoorclosed")
			{
				gameObject.GetComponent<Animation>().Play("TrainDoorOpen");
			}
		}
	}
}
