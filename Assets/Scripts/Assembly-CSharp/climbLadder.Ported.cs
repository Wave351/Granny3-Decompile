// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class climbLadder
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<PlayerclimbLadder>().playerclimbing = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			player.GetComponent<PlayerclimbLadder>().playerclimbing = false;
			player.GetComponent<PlayerclimbLadder>().seeLadder = false;
		}
	}
}
