// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class disableClockSound
{
	private void OnEnable()
	{
		StartCoroutine(disableScript());
	}

	public virtual IEnumerator disableScript()
	{
		yield return new WaitForSeconds(2f);
		clock.tag = "backyardclock";
		gameObject.SetActive(false);
	}
}
