// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;

public partial class OpenCloseTrainDoors2
{
	public virtual void Start()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			obs = GameObject.Find("Subway2_DoorL");
			obs2 = GameObject.Find("Subway2_DoorR");
			obs.GetComponent<NavMeshObstacle>().enabled = false;
			obs2.GetComponent<NavMeshObstacle>().enabled = false;
		}
	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("TrainPairOpen2"))
			{
				GetComponent<AudioSource>().PlayOneShot(doorOpen);
				GameObject doorButton2 = doorButton;
				DoorOpen = true;
				DoorMoving = true;
				doorButton2.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("TrainPairClose2"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorClose);
			GameObject doorButton3 = doorButton;
			DoorOpen = false;
			DoorMoving = true;
			doorButton3.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.3f);
		doorButton.tag = "trainpairopen2";
		DoorMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.2f);
		doorButton.tag = "trainpairclosed2";
		DoorMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (granny_granpaCanOpen)
		{
			if (other.gameObject.tag == "granny")
			{
				if (doorButton.tag == "trainpairclosed2")
				{
					gameObject.GetComponent<Animation>().Play("TrainPairOpen2");
				}
			}
			if (other.gameObject.tag == "granpa")
			{
				if (doorButton.tag == "trainpairclosed2")
				{
					gameObject.GetComponent<Animation>().Play("TrainPairOpen2");
				}
			}
		}
	}
}
