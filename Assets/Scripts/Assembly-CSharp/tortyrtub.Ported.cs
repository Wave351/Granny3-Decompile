// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class tortyrtub
{
	public void shootSpak()
	{
		Hdoor.GetComponent<Animation>().Play("HDclose");
		Vdoor.GetComponent<Animation>().Play("VDclose");
		tortyrSpak.GetComponent<Animation>().Play("Spak");
		tortyrSpakCollider.SetActive(false);
		StartCoroutine(resetTortyr());
	}

	public virtual IEnumerator resetTortyr()
	{
		yield return new WaitForSeconds(3f);
		tortyrSpakCollider.SetActive(true);
	}
}
