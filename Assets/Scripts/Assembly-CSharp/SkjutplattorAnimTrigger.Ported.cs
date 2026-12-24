// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SkjutplattorAnimTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			gameController.GetComponent<PricktavlorVind>().plattorAnimStart();
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			gameController.GetComponent<PricktavlorVind>().plattorAnimStop();
		}
	}
}
