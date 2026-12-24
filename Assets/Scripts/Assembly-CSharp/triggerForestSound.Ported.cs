// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class triggerForestSound
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			soundHolder.SetActive(true);
			StartCoroutine(soundTimer());
		}
	}

	public virtual IEnumerator soundTimer()
	{
		yield return new WaitForSeconds(30f);
		soundHolder.SetActive(false);
	}
}
