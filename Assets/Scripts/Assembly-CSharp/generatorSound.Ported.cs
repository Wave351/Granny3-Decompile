// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class generatorSound
{
	public virtual void Start()
	{

	}

	public virtual void startGen()
	{
		GetComponent<AudioSource>().PlayOneShot(generatorStart);
		StartCoroutine(genTimer());
	}

	public virtual void runGen()
	{
		GetComponent<AudioSource>().Play();
	}

	public virtual IEnumerator genTimer()
	{
		yield return new WaitForSeconds(2f);
		runGen();
	}
}
