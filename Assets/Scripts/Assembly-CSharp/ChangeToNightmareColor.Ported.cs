// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class ChangeToNightmareColor
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			gameObject.GetComponent<Renderer>().material.color = new Color(0.5188679f, 0.2765664f, 0.2765664f, 1f);
			gameObject.GetComponent<Renderer>().material.SetFloat("_Metallic", 0.5f);
			gameObject.GetComponent<Renderer>().material.SetFloat("_Glossiness", 1f);
		}
	}
}
