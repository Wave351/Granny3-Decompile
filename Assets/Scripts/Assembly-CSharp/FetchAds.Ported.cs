// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class FetchAds
{
	public virtual void playAds()
	{
		blackScreen.SetActive(true);
		optionMenu.SetActive(false);
		granny.SetActive(false);
		granpa.SetActive(false);
		slendrina.SetActive(false);
		toMainMenu();
	}

	public virtual void toMainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("Menu");
	}
}
