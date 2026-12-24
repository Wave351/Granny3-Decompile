// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class ClickContinueButton
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		if (!buttonPressed)
		{
			SceneManager.LoadScene("Scene");
			LoadingScreen.SetActive(true);
			ljudHolder.GetComponent<ButtonClicks>().clickButton();
			TipScreen.SetActive(false);
		}
	}
}
