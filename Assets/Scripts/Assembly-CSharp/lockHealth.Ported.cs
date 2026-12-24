// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class lockHealth
{
	private void Start()
	{

	}

	public virtual void unlockingTheDoor()
	{
		door.tag = "innerdoorclosed";
		gameObject.SetActive(false);
	}

	public virtual void doorLocked()
	{
		door.GetComponent<Animation>().Play("HouseDoorLocked");
	}
}
