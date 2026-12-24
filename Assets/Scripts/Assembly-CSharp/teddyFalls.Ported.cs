// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class teddyFalls
{
	public virtual void Start()
	{
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
		if (GameObject.Find("Player"))
		{
			player = GameObject.Find("Player").transform;
			Physics.IgnoreCollision(ParentObject.GetComponent<Collider>(), player.GetComponent<CharacterController>(), true);
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "Player")
		{
			if (other.gameObject.tag == "resetfloor")
			{
				ParentObject.transform.position = objectResetPos.position;
			}
			return;
		}
		Physics.IgnoreCollision(ParentObject.GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
	}
}
