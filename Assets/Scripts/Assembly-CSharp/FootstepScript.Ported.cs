// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class FootstepScript
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (startWalking && !step)
		{
			step = true;
			StartCoroutine(Playerwalk());
		}
	}

	public virtual void walk()
	{
		startWalking = true;
	}

	public virtual IEnumerator Playerwalk()
	{
		if (step)
		{
			step = false;
			AudioClip[] footstepConcrete2 = footstepConcrete;
			GetComponent<AudioSource>().clip = footstepConcrete2[UnityEngine.Random.Range(0, footstepConcrete2.Length)];
			GetComponent<AudioSource>().volume = 1f;
			GetComponent<AudioSource>().Play();
			yield return new WaitForSeconds(audioStepLengthWalk);
			step = true;
		}
	}

	public virtual void stopwalk()
	{
		step = false;
		startWalking = false;
		GetComponent<AudioSource>().Stop();
	}

	public FootstepScript()
	{
		step = true;
		startWalking = true;
		audioStepLengthWalk = 0.45f;
	}
}
