// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class carFrontSensor
{
	public virtual void Update()
	{
		if (textTimerOnOff)
		{
			float num = Time.deltaTime + textTimer;
			textTimer = num;
			if (3f < num)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				shouldOpenDoorFirstText.SetActive(false);
			}
		}
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		GameObject escapeCamNoGranny2 = default;
		if (other.gameObject.tag == "car")
		{
			gameController.GetComponent<checkTheCar>().reverseOK = true;
			gameController.GetComponent<checkTheCar>().forwardOK = false;
			gameController.GetComponent<checkTheCar>().carMoving = false;
			if (!garagedoorOpen)
			{
				headAnim.GetComponent<Animation>().Play("HeadForward");
				carForwardSound.SetActive(false);
				engineOnSound.SetActive(true);
				crashSoundPort.SetActive(true);
				CarHitTriggers.SetActive(false);
				yield return new WaitForSeconds(1f);
				forwardButton.SetActive(false);
				ReverseButton.SetActive(true);
				outOffCarButton.SetActive(true);
				optionButton.SetActive(true);
				if (!textShown)
				{
					textShown = true;
					textTimer = 0f;
					shouldOpenDoorFirstText.SetActive(true);
					textTimerOnOff = true;
					yield break;
				}
				yield break;
			}
			float num = hitGaragedoorCounter;
			if (num == 1f)
			{
				brickWallStart.GetComponent<Renderer>().material.mainTexture = brokenTextureMax;
				hitGaragedoorCounter += 1f;
				dust2.SetActive(true);
				headAnim.GetComponent<Animation>().Play("HeadForward");
				carForwardSound.SetActive(false);
				engineOnSound.SetActive(true);
				crashSound.SetActive(true);
				CarHitTriggers.SetActive(false);
				yield return new WaitForSeconds(1f);
				forwardButton.SetActive(false);
				ReverseButton.SetActive(true);
				optionButton.SetActive(true);
				outOffCarButton.SetActive(true);
				carForwardSound.SetActive(false);
				engineOnSound.SetActive(true);
				crashSound.SetActive(true);
				yield break;
			}
			if (num != 2f)
			{
				hitGaragedoorCounter = num + 1f;
				brickWallStart.GetComponent<Renderer>().material.mainTexture = brokenTextureMin;
				dust1.SetActive(true);
				headAnim.GetComponent<Animation>().Play("HeadForward");
				carForwardSound.SetActive(false);
				engineOnSound.SetActive(true);
				crashSound.SetActive(true);
				CarHitTriggers.SetActive(false);
				yield return new WaitForSeconds(1f);
				forwardButton.SetActive(false);
				ReverseButton.SetActive(true);
				outOffCarButton.SetActive(true);
				optionButton.SetActive(true);
				yield break;
			}
			brickWallStart.SetActive(false);
			brickWallBroken.SetActive(true);
			camInCar.SetActive(false);
			granny.SetActive(false);
			if (PlayerPrefs.GetInt("DiffData") == 4)
			{
				escapeCamNoGranny2 = escapeCamNoGranny;
			}
			else
			{
				escapeCamNoGranny2 = escapeCam;
			}
			escapeCamNoGranny2.SetActive(true);
			RenderSettings.fog = false;
			optionButton.SetActive(false);
			if (GameObject.Find("GrannyRagdoll(Clone)"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("GrannyRagdoll(Clone)"));
			}
			crashSound.SetActive(true);
			CarHitTriggers.SetActive(false);
		}
	}
}
