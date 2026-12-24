// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class insideCarButton
{
	public virtual void Start()
	{
		button.sprite = hideTexture;
		PlayerHiding = false;
		btn1.onClick.AddListener(new UnityAction(TaskOnClick));
	}

	private void TaskOnClick()
	{
		if (!PlayerHiding)
		{
			player.SetActive(false);
			PlayerHiding = true;
			inCoffin.SetActive(true);
			underBedCam.transform.localEulerAngles = Vector3.zero;
			joystick.SetActive(false);
			crouchButton.SetActive(false);
			dropButtonHolder.SetActive(false);
			shootButtonHolder.SetActive(false);
			shootGunButtonHolder.SetActive(false);
			sprayButtonHolder.SetActive(false);
			pickupButton.SetActive(false);
			openDoorButton.SetActive(false);
			mittenRing.SetActive(false);
			startButton.SetActive(true);
			engineOffSound.SetActive(false);
			objectsHolder.SetActive(false);
		}
		else
		{
			inCoffin.SetActive(false);
			player.transform.position = playerPosition.transform.position;
			player.SetActive(true);
			player.transform.localEulerAngles = Vector3.zero;
			PlayerHiding = false;
			joystick.SetActive(true);
			crouchButton.SetActive(true);
			dropButtonHolder.SetActive(true);
			shootButtonHolder.SetActive(true);
			shootGunButtonHolder.SetActive(true);
			sprayButtonHolder.SetActive(true);
			spraySoundholder.SetActive(false);
			sprayParticle.SetActive(false);
			sprayButton.GetComponent<sprayPepper>().sprayTime = false;
			startButton.SetActive(false);
			reverseButton.SetActive(false);
			forwardButton.SetActive(false);
			objectsHolder.SetActive(true);
			if (gameController.GetComponent<checkTheCar>().engineOn)
			{
				engineOffSound.SetActive(true);
				engineOnSound.SetActive(false);
				engineStartSound.SetActive(false);
				gameController.GetComponent<checkTheCar>().engineOn = false;
			}
		}
		if (!PlayerHiding)
		{
			button.sprite = hideTexture;
			return;
		}
		button.sprite = UnhideTexture;
	}
}
