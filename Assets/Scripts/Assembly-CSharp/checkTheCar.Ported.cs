// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class checkTheCar
{
	public virtual void Start()
	{

	}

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
				canNotStartCarText.SetActive(false);
				needCarKeyText.SetActive(false);
			}
		}
	}

	public virtual void startCar()
	{
		GameObject reverseButton2 = default;
		if (batteryOK && topplockOK && sparkplugOK && fuelOK)
		{
			if (playerHaveCarKey)
			{
				if (topplocksskruvar == 6f)
				{
					startButton.SetActive(false);
					StartCoroutine(startEngine());
					if (!reverseOK && forwardOK)
					{
						forwardButton.SetActive(true);
						reverseButton2 = reverseButton;
					}
					else
					{
						reverseButton.SetActive(true);
						reverseButton2 = forwardButton;
					}
					reverseButton2.SetActive(false);
					return;
				}
				if (!batteryOK || !topplockOK || !sparkplugOK || !fuelOK || playerHaveCarKey)
				{
					GameObject canNotStartCarText2 = canNotStartCarText;
					textTimer = 0f;
					canNotStartCarText2.SetActive(true);
					textTimerOnOff = true;
					return;
				}
			}
			if (topplocksskruvar == 6f)
			{
				GameObject needCarKeyText2 = needCarKeyText;
				textTimer = 0f;
				needCarKeyText2.SetActive(true);
				textTimerOnOff = true;
				return;
			}
		}
		GameObject canNotStartCarText3 = canNotStartCarText;
		textTimer = 0f;
		canNotStartCarText3.SetActive(true);
		textTimerOnOff = true;
	}

	public virtual IEnumerator startEngine()
	{
		engineOn = true;
		engineStartSound.SetActive(true);
		yield return new WaitForSeconds(0.6f);
		engineOnSound.SetActive(true);
	}
}
