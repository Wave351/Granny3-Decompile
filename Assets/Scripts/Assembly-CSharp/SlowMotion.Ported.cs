// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class SlowMotion
{
	public virtual void Start()
	{
		Time.timeScale = 0.4f;
	}

	public virtual void Update()
	{

	}
}
