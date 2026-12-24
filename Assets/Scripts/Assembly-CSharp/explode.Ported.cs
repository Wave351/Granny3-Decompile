// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class explode
{
	public virtual void explodeNow()
	{
		explosion.SetActive(true);
		parent.GetComponent<Renderer>().enabled = false;
		soundTrigger.SetActive(false);
	}
}
