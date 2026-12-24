// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class closeSecDoor
{
	private void Start()
	{

	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag != "granpa")
		{
			if (other.gameObject.tag != "granny")
			{
				return;
			}
		}
		if (securityDoor.tag == "innerdoorOpen")
		{
			securityDoor.GetComponent<Animation>().Play("HouseDoorClose");
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			return;
		}
		landarTrigger.SetActive(false);
	}
}
