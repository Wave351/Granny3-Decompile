// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class clickOptionButtonIG
{
	public virtual void Start()
	{

	}

	private void TaskOnClick()
	{
		Time.timeScale = 0f;
		optionMenu.SetActive(true);
	}
}
