// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class MomHead
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		if (faceReady && !faceNot)
		{
			faceReady = false;
			momFaceScare.SetActive(true);
			StartCoroutine(faceScare());
		}
	}

	public virtual IEnumerator faceScare()
	{
		yield return new WaitForSeconds(0.1f);
		momFaceScare.SetActive(false);
		faceNot = true;
	}
}
