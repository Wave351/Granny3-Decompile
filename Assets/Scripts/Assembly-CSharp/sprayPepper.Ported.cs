// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class sprayPepper
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
		sprayTime = false;
	}

	private void TaskOnClick()
	{
		if (0f < checkSpray.GetComponent<checkSprayCounter>().sprayCounter)
		{
			if (!sprayTime)
			{
				spray.SetActive(true);
				sprayTime = true;
				soundHolder.SetActive(true);
				checkSprayCounter checkSprayCounter = checkSpray.GetComponent<checkSprayCounter>();
				checkSprayCounter.sprayCounter -= 1f;
				StartCoroutine(time());
				return;
			}
		}
		else
		{
			checkSpray.GetComponent<checkSprayCounter>().checkingSpray();
		}
	}

	public virtual IEnumerator time()
	{
		yield return new WaitForSeconds(1f);
		spray.SetActive(false);
		sprayTime = false;
		soundHolder.SetActive(false);
	}
}
