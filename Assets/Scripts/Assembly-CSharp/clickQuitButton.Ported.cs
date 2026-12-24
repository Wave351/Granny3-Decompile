// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class clickQuitButton
{
	public void QuitTheGame()
	{
		menuButtons.SetActive(false);
		ljudHolder.GetComponent<ButtonClicks>().clickButton();
		UnityEngine.Application.Quit();
	}
}
