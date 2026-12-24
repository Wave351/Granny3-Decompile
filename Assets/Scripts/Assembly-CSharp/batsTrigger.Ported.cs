// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class batsTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			NOS.GetComponent<AIfollow>().seePlayer = true;
			NOS.GetComponent<AIfollow>().FollowPlayer = true;
			bats.SetActive(true);
			nextTrigger.SetActive(true);
			gameObject.SetActive(false);
			return;
		}
	}
}
