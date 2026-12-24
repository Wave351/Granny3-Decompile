// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class OpenCloseLoda2
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (!DoorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("litenLodaUt"))
			{
				GetComponent<AudioSource>().PlayOneShot(LodaUt);
				DoorOpen = true;
				LodaMoving = true;
				gameObject.tag = "Untagged";
				StartCoroutine(timerDooropen());
			}
			if (!DoorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("litenLodaIn"))
		{
			GetComponent<AudioSource>().PlayOneShot(LodaIn);
			DoorOpen = false;
			LodaMoving = true;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "drawerLitenUte";
		LodaMoving = false;
	}

	public virtual IEnumerator timerDoorclosed()
	{
		yield return new WaitForSeconds(0.5f);
		gameObject.tag = "drawerLitenInne";
		LodaMoving = false;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!LodaMoving)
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
