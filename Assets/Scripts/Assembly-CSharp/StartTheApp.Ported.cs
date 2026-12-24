// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class StartTheApp
{
	public virtual void Start()
	{
		UnityEngine.Cursor.visible = true;
		UnityEngine.Screen.lockCursor = false;
	}
}
