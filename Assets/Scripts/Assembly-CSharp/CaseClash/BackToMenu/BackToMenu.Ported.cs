// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class BackToMenu
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		AreYouSureText.SetActive(true);
		OptionMenu.SetActive(false);
		gameController.GetComponent<resetDay>().buttonClick();
	}
}
