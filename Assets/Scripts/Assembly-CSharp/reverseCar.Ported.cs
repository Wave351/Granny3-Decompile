// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class reverseCar
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		gameController.GetComponent<checkTheCar>().carMoving = true;
		if (!reverse1Played)
		{
			carAnimation.GetComponent<Animation>().Play("CarReverse");
			reverseButton.SetActive(false);
			reverse1Played = true;
		}
		else
		{
			carAnimation.GetComponent<Animation>().Play("CarReverse2");
			reverseButton.SetActive(false);
		}
		outOffCarButton.SetActive(false);
		carReverseSound1.SetActive(true);
		engineOnSound.SetActive(false);
		frontCrashSound.SetActive(false);
		frontCrashSound2.SetActive(false);
		CarHitTriggers.SetActive(true);
		optionButton.SetActive(false);
	}
}
