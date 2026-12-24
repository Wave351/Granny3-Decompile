// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class floor1Trigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			gameController.GetComponent<checkMapFloor>().playerFloor1 = true;
			gameController.GetComponent<checkMapFloor>().playerFloor2 = false;
			gameController.GetComponent<checkMapFloor>().playerFloor3 = false;
		}
	}
}
