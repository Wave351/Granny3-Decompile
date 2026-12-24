// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class GrannyGranpaOpenDoorTrigger
{
	private void Start()
	{

	}

	private void Update()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag != "granny")
		{
			return;
		}
		door.GetComponent<Animation>().Play("HouseDoorOpen");
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "granny")
		{
			return;
		}
		door.GetComponent<Animation>().Play("HouseDoorClose");
	}
}
