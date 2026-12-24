// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class HyllaBlockDoor
{
	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.name == "Hylla")
		{
			if (!door.GetComponent<OpenCloseDoors>().DoorOpen)
			{
				door.tag = "innerdoorlocked";
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.name == "Hylla")
		{
			if (!door.GetComponent<OpenCloseDoors>().DoorOpen)
			{
				door.tag = "innerdoorclosed";
				hylla.GetComponent<Rigidbody>().isKinematic = true;
				return;
			}
		}
	}
}
