// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class brokenPlankaFall
{
	public void activateGravity()
	{
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
		otherFall.GetComponent<Rigidbody>().isKinematic = false;
		otherFall.name = "brokenPlankaOK";
		StartCoroutine(destroyPlanka());
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!hasDestroyed)
		{
			if (other.gameObject.tag == "bob")
			{
				gameObject.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.name = "brokenPlankaOK";
				StartCoroutine(destroyPlanka());
			}
			if (other.gameObject.tag == "buck")
			{
				gameObject.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.name = "brokenPlankaOK";
				StartCoroutine(destroyPlanka());
			}
			if (other.gameObject.tag == "granny")
			{
				gameObject.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.name = "brokenPlankaOK";
				StartCoroutine(destroyPlanka());
			}
			if (other.gameObject.tag == "granpa")
			{
				gameObject.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.GetComponent<Rigidbody>().isKinematic = false;
				otherFall.name = "brokenPlankaOK";
				StartCoroutine(destroyPlanka());
			}
		}
	}

	public virtual IEnumerator destroyPlanka()
	{
		hasDestroyed = true;
		yield return new WaitForSeconds(10f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
