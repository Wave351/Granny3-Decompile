// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class ClickMoregamesButton
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		UnityEngine.Application.OpenURL("http://play.google.com/store/apps/developer?id=DVloper");
		ljudHolder.GetComponent<ButtonClicks>().clickButton();
	}
}
