// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ChangeToNightmareColorMenu
{
	public void NightmareOn()
	{
		GetComponent<Renderer>().material.mainTexture = nightmareTexture;
	}

	public void NightmareOff()
	{
		GetComponent<Renderer>().material.mainTexture = normalTexture;
	}
}
