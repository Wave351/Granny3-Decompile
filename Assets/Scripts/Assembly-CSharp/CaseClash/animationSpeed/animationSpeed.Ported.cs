// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class animationSpeed
{
	public virtual void Start()
	{
		slendrina.GetComponent<Animation>()["Attack"].speed = 0.1f;
	}

	public virtual void Update()
	{

	}
}
