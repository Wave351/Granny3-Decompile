// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class Boundary
{
	public Boundary()
	{
		GC.KeepAlive(this);
		min = Vector2.zero;
		max = Vector2.zero;
	}
}
