// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ChangeTextureNightmareMenu1
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") != 1)
		{
			GetComponent<UnityEngine.UI.Image>().sprite = Original;
			return;
		}
		GetComponent<UnityEngine.UI.Image>().sprite = Nightmare;
	}

	public void ChangeImageOriginal()
	{
		GetComponent<UnityEngine.UI.Image>().sprite = Original;
	}

	public void ChangeImageNightmare()
	{
		GetComponent<UnityEngine.UI.Image>().sprite = Nightmare;
	}
}
