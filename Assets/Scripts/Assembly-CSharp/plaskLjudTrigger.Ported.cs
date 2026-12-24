// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class plaskLjudTrigger
{
	private void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ljudSpelats)
		{
			ljudSpelats = true;
			GetComponent<AudioSource>().PlayOneShot(plaskljud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual IEnumerator ljudlength()
	{
		yield return new WaitForSeconds(1f);
		ljudSpelats = false;
		gameObject.SetActive(false);
	}
}
