// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class triggerCloseGarderobdoor
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			playerInLocker = true;
			doorButton.SetActive(true);
			doorV.GetComponent<Animation>().Play("VgarderobDoorClose");
			doorH.GetComponent<Animation>().Play("HgarderobDoorClose");
			doorV.GetComponent<IfgarderobDoorOpens>().doorsClosed = true;
			doorH.GetComponent<IfHgarderobDoorOpens>().doorsClosed = true;
			player.GetComponent<FPSControllerNEW>().sidestepSpeed = 1f;
			player.GetComponent<FPSControllerNEW>().forwardSpeed = 1f;
			nos.GetComponent<AIfollow>().playerHiding = true;
			doorV.tag = "garderobDoorV";
			doorH.tag = "garderobDoorH";
			AudioSource.PlayClipAtPoint(gardeDoorsClose, transform.position);
		}
	}
}
