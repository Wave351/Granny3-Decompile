// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class StartTrailer
{
	public virtual IEnumerator Start()
	{
		Time.timeScale = 0.13f;
		yield return new WaitForSeconds(5f);
		Time.timeScale = 1f;
		Cam2.SetActive(true);
		Cam1.SetActive(false);
	}

	public virtual void Update()
	{

	}
}
