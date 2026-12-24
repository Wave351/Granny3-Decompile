// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class moveTunnellock
{
	public virtual void Start()
	{

	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !LockMoved)
		{
			LockMoved = true;
			gameObject.GetComponent<Animation>().Play("TunnelLock");
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			Physics.IgnoreCollision(GetComponent<Collider>(), other.GetComponent<Collider>(), true);
			yield return new WaitForSeconds(20f);
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
