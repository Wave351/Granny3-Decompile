// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class sprintScript
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (GetComponent<Animation>().IsPlaying("sprintAnim") && !sprintGone)
		{
			sprintGone = true;
			StartCoroutine(sprintTimer());
		}
	}

	public virtual IEnumerator sprintTimer()
	{
		yield return new WaitForSeconds(1f);
		GetComponent<Rigidbody>().isKinematic = false;
		sparcle1.SetActive(false);
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
