// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class stratFallTimer
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<FPSControllerNEW>().fallTimerStarted = true;
			Sound1.GetComponent<backgroundSound>().fadeDown = true;
			Sound2.GetComponent<backgroundSound>().fadeUp = true;
		}
	}
}
