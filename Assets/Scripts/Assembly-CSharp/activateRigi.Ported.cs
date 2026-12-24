// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class activateRigi
{
	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !IsActivated)
		{
			IsActivated = true;
			gameObject.GetComponent<Rigidbody>().isKinematic = false;
			trigger.SetActive(true);
			StartCoroutine(destroy());
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(20f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
