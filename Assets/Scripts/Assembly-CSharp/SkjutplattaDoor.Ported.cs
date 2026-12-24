// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class SkjutplattaDoor
{
	private void Start()
	{

	}

	private void Update()
	{
		if (doorUnlocked)
		{
			doorUnlocked = false;
			steelDoor.tag = "innerdoorClosed";
			lockDel1.GetComponent<Animation>().Play("skjutPlatta");
			lockDel2.GetComponent<Animation>().Play("skjutPlattaDel1");
			GetComponent<AudioSource>().PlayOneShot(unlockLjud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "arrow" && !doorUnlockedArrow)
		{
			doorUnlockedArrow = true;
			steelDoor.tag = "innerdoorClosed";
			lockDel1.GetComponent<Animation>().Play("skjutPlatta");
			lockDel2.GetComponent<Animation>().Play("skjutPlattaDel1");
			GetComponent<AudioSource>().PlayOneShot(unlockLjud);
			StartCoroutine(ljudlength());
		}
	}

	public virtual IEnumerator ljudlength()
	{
		yield return new WaitForSeconds(1f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
