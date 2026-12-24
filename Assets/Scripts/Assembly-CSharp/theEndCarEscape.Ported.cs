// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public partial class theEndCarEscape
{
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(time);
		theEndText.SetActive(true);
		yield return new WaitForSeconds(time2);
		GameController.GetComponent<FetchAds>().toMainMenu();
		PlayerPrefs.SetInt("teddyInPlace", 0);
	}
}
