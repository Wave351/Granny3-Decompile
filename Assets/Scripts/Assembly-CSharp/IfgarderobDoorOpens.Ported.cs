// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class IfgarderobDoorOpens
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (doorsClosed)
		{
			if (GetComponent<Animation>().IsPlaying("VgarderobDoorOpen"))
			{
				doorsClosed = false;
				gardeDoorH.GetComponent<Animation>().Play("HgarderobDoorOpen");
				doorV.tag = "Untagged";
				doorH.tag = "Untagged";
				nos.GetComponent<AIfollow>().playerHiding = false;
				player.GetComponent<FPSControllerNEW>().sidestepSpeed = 6f;
				player.GetComponent<FPSControllerNEW>().forwardSpeed = 8f;
				doorButton.SetActive(false);
				AudioSource.PlayClipAtPoint(gardeDoorsOpen, transform.position);
			}
		}
	}

	public IfgarderobDoorOpens()
	{
		doorsClosed = true;
	}
}
