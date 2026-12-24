// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class movHead
{
	public virtual IEnumerator Start()
	{
		head.GetComponent<UnityEngine.UI.Image>().sprite = headR;
		yield return new WaitForSeconds(10f);
		head.GetComponent<UnityEngine.UI.Image>().sprite = headL;
		yield return new WaitForSeconds(10f);
		head.GetComponent<UnityEngine.UI.Image>().sprite = headR;
		headMove = true;
	}

	public virtual void Update()
	{
		if (headMove)
		{
			headMove = false;
			StartCoroutine(moveHead());
		}
	}

	public virtual IEnumerator moveHead()
	{
		yield return new WaitForSeconds(10f);
		head.GetComponent<UnityEngine.UI.Image>().sprite = headL;
		yield return new WaitForSeconds(10f);
		head.GetComponent<UnityEngine.UI.Image>().sprite = headR;
		headMove = true;
	}
}
