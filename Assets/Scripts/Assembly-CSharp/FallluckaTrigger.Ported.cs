// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class FallluckaTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player" && !falluckaDisarmed && !falluckaInActive)
		{
			falluckaInActive = true;
			fallLucka.GetComponent<Animation>().Play("FalluckaNer");
			audioSource.PlayOneShot(open, 1f);
			StartCoroutine(FalluckaTimer());
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{

	}

	public virtual IEnumerator FalluckaTimer()
	{
		yield return new WaitForSeconds(8f);
		fallLucka.GetComponent<Animation>().Play("FalluckaUpp");
		audioSource.PlayOneShot(close, 1f);
		falluckaInActive = false;
	}
}
