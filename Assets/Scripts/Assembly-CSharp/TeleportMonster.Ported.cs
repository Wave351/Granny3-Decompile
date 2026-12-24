// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class TeleportMonster
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			if (!monster.GetComponent<AIfollow>().seePlayer)
			{
				monster.SetActive(false);
				monster.transform.position = teleportPoint.position;
				monster.SetActive(true);
			}
		}
	}
}
