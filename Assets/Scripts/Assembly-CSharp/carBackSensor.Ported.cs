// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class carBackSensor
{
	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "car")
		{
			gameController.GetComponent<checkTheCar>().reverseOK = false;
			gameController.GetComponent<checkTheCar>().forwardOK = true;
			gameController.GetComponent<checkTheCar>().carMoving = false;
			headAnim.GetComponent<Animation>().Play("HeadBackward");
			forwardButton.SetActive(true);
			ReverseButton.SetActive(false);
			outOffCarButton.SetActive(true);
			optionButton.SetActive(true);
			carReverseSound1.SetActive(false);
			engineOnSound.SetActive(true);
			crashSound.SetActive(true);
			CarHitTriggers.SetActive(false);
			if (!bakluckaLoss)
			{
				bakluckaLoss = true;
				baklucka.transform.parent = null;
				baklucka.GetComponent<Rigidbody>().isKinematic = false;
				baklucka.tag = "Untagged";
				yield return new WaitForSeconds(8f);
				UnityEngine.Object.Destroy(baklucka);
			}
		}
	}
}
