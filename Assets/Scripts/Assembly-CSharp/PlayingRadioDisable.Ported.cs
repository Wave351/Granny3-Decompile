// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class PlayingRadioDisable
{
	private void OnEnable()
	{
		StartCoroutine(DisableScript());
	}

	public virtual IEnumerator DisableScript()
	{
		yield return new WaitForSeconds(time);
		gameObject.SetActive(false);
	}
}
