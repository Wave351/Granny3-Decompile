// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class openDoorTrigger
{
	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "granpa")
		{
			if (other.gameObject.tag != "granny")
			{
				return;
			}
		}
		if (door.tag != "innerdoorclosed")
		{
			if (door.tag != "innerdoorlocked")
			{
				door.GetComponent<Animation>().Play("HouseDoorClose");
			}
		}
	}
}
