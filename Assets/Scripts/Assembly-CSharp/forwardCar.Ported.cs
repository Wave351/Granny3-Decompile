// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class forwardCar
{
	public virtual void Start()
	{
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		GameObject mainMusic2 = default;
		gameController.GetComponent<checkTheCar>().carMoving = true;
		if (carSensorFront.GetComponent<carFrontSensor>().hitGaragedoorCounter == 2f)
		{
			carAnimation.GetComponent<Animation>().Play("CarEscape");
			forwardButton.SetActive(false);
			outOffCarButton.SetActive(false);
			carForwardSound.SetActive(true);
			optionButton.SetActive(false);
			escapeMusic.SetActive(true);
			mainMusic2 = mainMusic;
		}
		else
		{
			carAnimation.GetComponent<Animation>().Play("CarForward");
			forwardButton.SetActive(false);
			outOffCarButton.SetActive(false);
			carForwardSound.SetActive(true);
			engineOnSound.SetActive(false);
			backCrashSound.SetActive(false);
			CarHitTriggers.SetActive(true);
			mainMusic2 = optionButton;
		}
		mainMusic2.SetActive(false);
	}
}
