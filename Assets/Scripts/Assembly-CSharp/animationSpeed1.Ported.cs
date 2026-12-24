// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class animationSpeed1
{
	public virtual void Start()
	{
		CameraAnim.GetComponent<Animation>()["EndBookCamera"].speed = 0.5f;
		CameraAnim.GetComponent<Animation>().Play("EndBookCamera");
	}

	public virtual void Update()
	{

	}
}
