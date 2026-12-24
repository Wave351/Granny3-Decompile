// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class endSound
{
	public virtual void Start()
	{
		RenderSettings.fog = false;
	}

	public virtual void startEndSound()
	{
		AudioSource.PlayClipAtPoint(playerEnd, transform.position);
	}
}
