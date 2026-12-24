// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class changeTextureNightmareSecond
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") != 1)
		{
			GetComponent<Renderer>().materials[1].mainTexture = normalTexture;
			return;
		}
		GetComponent<Renderer>().materials[1].mainTexture = nightmareTexture;
		GetComponent<Renderer>().material.SetFloat("_Metallic", 0f);
		GetComponent<Renderer>().material.SetFloat("_Glossiness", 0.5f);
	}
}
