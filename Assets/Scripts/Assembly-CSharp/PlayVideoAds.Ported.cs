// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class PlayVideoAds
{
	public virtual void OnLevelWasLoaded(int level)
	{
		if (level == 0)
		{
			Time.timeScale = 1f;
			AudioListener.volume = 1f;
			AudioListener.pause = false;
		}
	}
}
