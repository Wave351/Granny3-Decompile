// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class changeTextureNightmareMenu
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") != 1)
		{
			GetComponent<Renderer>().material.mainTexture = normalTexture;
			return;
		}
		GetComponent<Renderer>().material.mainTexture = nightmareTexture;
	}
}
