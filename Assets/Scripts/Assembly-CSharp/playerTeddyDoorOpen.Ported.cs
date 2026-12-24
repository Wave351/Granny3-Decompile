// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class playerTeddyDoorOpen
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "granny")
		{
			if (other.gameObject.tag != "granpa")
			{
				return;
			}
			if (!granny.GetComponent<EnemyAIGranny>().playerHaveTeddy)
			{
				return;
			}
		}
		if (door.tag != "innerdoorlocked")
		{
			if (door.tag != "innerdoorclosed")
			{
				return;
			}
		}
		door.GetComponent<Animation>().Play("HouseDoorOpen");
		door.tag = "innerdooropen";
	}
}
