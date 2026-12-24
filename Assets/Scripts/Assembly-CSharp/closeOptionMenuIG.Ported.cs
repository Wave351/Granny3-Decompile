// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class closeOptionMenuIG
{
	public virtual void Start()
	{

	}

	public void TaskOnClick()
	{
		Time.timeScale = 1f;
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		gameController.GetComponent<StartNewDay>().menuEnabled = false;
		optionMenu.SetActive(false);
	}
}
