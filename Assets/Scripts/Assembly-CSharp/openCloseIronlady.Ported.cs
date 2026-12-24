// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class openCloseIronlady
{
	private void Start()
	{

	}

	private void Update()
	{
		if (!DoorMoving)
		{
			if (GetComponent<Animation>().IsPlaying("HDopen"))
			{
				playOpenSound();
				doorH.SetActive(false);
				DoorMoving = true;
				StartCoroutine(timerDoorMoving());
			}
			if (GetComponent<Animation>().IsPlaying("HDclose"))
			{
				doorH.SetActive(true);
				DoorMoving = true;
				StartCoroutine(playOpenSound());
				StartCoroutine(timerDoorMoving());
			}
			if (GetComponent<Animation>().IsPlaying("VDopen"))
			{
				doorV.SetActive(false);
				DoorMoving = true;
				StartCoroutine(timerDoorMoving());
			}
			if (GetComponent<Animation>().IsPlaying("VDclose"))
			{
				doorV.SetActive(true);
				DoorMoving = true;
				StartCoroutine(playOpenSound());
				StartCoroutine(timerDoorMoving());
			}
		}
	}

	public virtual IEnumerator timerDoorMoving()
	{
		yield return new WaitForSeconds(0.5f);
		doorH.SetActive(false);
		doorV.SetActive(false);
	}

	public virtual IEnumerator playOpenSound()
	{
		if (!soundPlay)
		{
			soundPlay = true;
			GetComponent<AudioSource>().PlayOneShot(doorOpenClose);
		}
		yield return new WaitForSeconds(3f);
		DoorMoving = false;
		soundPlay = false;
	}
}
