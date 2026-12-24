// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class destroyObjects
{
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(timer);
		UnityEngine.Object.Destroy(gameObject);
	}
}
