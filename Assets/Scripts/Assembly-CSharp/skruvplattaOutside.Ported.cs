// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class skruvplattaOutside
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (skruv1 && skruv2 && skruv3 && skruv4 && !skruvBorta)
		{
			skruvBorta = true;
			StartCoroutine(plattaFaller());
		}
	}

	public virtual IEnumerator plattaFaller()
	{
		yield return new WaitForSeconds(1f);
		gameObject.GetComponent<Rigidbody>().isKinematic = false;
	}

	public virtual IEnumerator Screw1Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw1);
	}

	public virtual IEnumerator Screw2Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw2);
	}

	public virtual IEnumerator Screw3Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw3);
	}

	public virtual IEnumerator Screw4Bort()
	{
		yield return new WaitForSeconds(0.8f);
		UnityEngine.Object.Destroy(Screw4);
	}
}
