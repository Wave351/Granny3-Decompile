// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class organicBeartrap
{
	private void Start()
	{
		StartCoroutine(StartAnim());
	}

	private IEnumerator StartAnim()
	{
		yield return new WaitForSeconds(2f);
		gameObject.GetComponent<Animation>().Play("BeartrapLive");
	}

	public virtual void Update()
	{
		if (gameObject.GetComponent<BearTrap>().beartrapOn)
		{
			gameObject.GetComponent<Animation>().Stop("BeartrapLive");
		}
	}
}
