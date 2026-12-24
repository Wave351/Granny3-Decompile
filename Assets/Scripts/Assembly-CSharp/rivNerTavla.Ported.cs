// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class rivNerTavla
{
	public virtual void Start()
	{
		rb = GetComponent<Rigidbody>();
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !havePushed)
		{
			havePushed = true;
			gameObject.GetComponent<Rigidbody>().isKinematic = false;
			rb.AddForce(-transform.up * pushPower);
			GetComponent<AudioSource>().PlayOneShot(pushSound);
			StartCoroutine(destroyObject());
		}
	}

	public virtual IEnumerator destroyObject()
	{
		yield return new WaitForSeconds(0.5f);
		noiceTrigger.SetActive(true);
		yield return new WaitForSeconds(30f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
