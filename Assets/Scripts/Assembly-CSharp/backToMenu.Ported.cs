// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class backToMenu
{
	public virtual void Start()
	{
		Time.timeScale = 1f;
		AudioListener.volume = 1f;
	}

	public virtual void Update()
	{

	}
}
