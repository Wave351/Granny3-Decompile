// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class MomTeleport
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (!mom.GetComponent<AIfollow>().seePlayer)
			{
				mom.SetActive(false);
				mom.transform.position = teleportPoint.position;
				mom.SetActive(true);
			}
		}
	}
}
