// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class ClickPlayButton
{
	public virtual void Start()
	{

	}

	public void ClickYesButton()
	{
		if (!buttonPressed)
		{
			buttonPressed = true;
			StartButtons.SetActive(false);
			ljudHolder.GetComponent<ButtonClicks>().clickButton();
			OptionButtons.SetActive(true);
			GrannyLogo.GetComponent<Animation>().Play("GrannyText");
		}
	}
}
