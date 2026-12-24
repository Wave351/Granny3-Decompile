// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class stopRopeTrigger
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "stoprope")
		{
			vevaHolder.GetComponent<playerVevar>().noMoreVev = true;
			vevaHolder.GetComponent<playerVevar>().playerHoldButton = false;
			vev.tag = "Untagged";
			vevButton.SetActive(false);
			brunnsLjud.GetComponent<vevarBrunnLjud>().PlayerVevar = false;
		}
	}
}
