// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class kuggSpin
{
	private void Start()
	{

	}

	private void Update()
	{
		if (startSpinn)
		{
			z = Time.deltaTime * speed + z;
		}
		transform.rotation = Quaternion.Euler(0f, -90f, z);
	}

	public virtual IEnumerator spinnTimer()
	{
		startSpinn = true;
		yield return new WaitForSeconds(1.16f);
		startSpinn = false;
	}
}
