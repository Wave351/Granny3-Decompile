// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ChangeToNightmareColorNoGloss
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") != 1)
		{
			return;
		}
		gameObject.GetComponent<Renderer>().material.color = new Color(0.4433962f, 0.1443129f, 0.1443129f, 1f);
	}
}
