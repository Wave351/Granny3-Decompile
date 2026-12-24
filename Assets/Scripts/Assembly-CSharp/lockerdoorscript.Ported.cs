// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class lockerdoorscript
{
	public virtual void Update()
	{
		if (!doorOpen)
		{
			if (GetComponent<Animation>().IsPlaying("LockerDoorOpen"))
			{
				doorOpen = true;
				gameObject.tag = "Untagged";
			}
			if (!doorOpen)
			{
				return;
			}
		}
		if (GetComponent<Animation>().IsPlaying("LockerDoorClose"))
		{
			doorOpen = false;
		}
	}
}
