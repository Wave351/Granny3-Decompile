// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class generatorController
{
	public void startGenerator()
	{
		if (!generatorOn)
		{
			if (!cableOK)
			{
				somethingMissingHereText.SetActive(false);
				cantStartGenYetText.SetActive(true);
				gencableInPlaceGlow.SetActive(true);
				gameController.GetComponent<disableText>().newText();
				return;
			}
			StartCoroutine(generatorRunning());
		}
	}

	public virtual IEnumerator generatorRunning()
	{
		generatorStartSound.SetActive(true);
		yield return new WaitForSeconds(1f);
		generatorOn = true;
		generatorSound.SetActive(true);
		yield return new WaitForSeconds(1.7f);
		generatorStartSound.SetActive(false);
		MonitorPanelLamp.GetComponent<Renderer>().material.color = new Color(1f, 0f, 0f, 1f);
		MonitorScreen.GetComponent<Renderer>().material.mainTexture = gateLockedTexture;
	}
}
