// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class fadeIngameMusic
{
	private void Update()
	{
		if (fadeUp)
		{
			GetComponent<AudioSource>().volume = Time.deltaTime * 0.3f + GetComponent<AudioSource>().volume;
			if (0.3f < GetComponent<AudioSource>().volume)
			{
				fadeUp = false;
				GetComponent<AudioSource>().volume = 0.3f;
			}
		}
		if (fadeDown)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume - Time.deltaTime * 0.3f;
			if (GetComponent<AudioSource>().volume == 0f)
			{
				fadeDown = false;
				GetComponent<AudioSource>().volume = 0f;
			}
		}
		if (!fadeUp)
		{
			if (fadeDown)
			{
				fadeUp = false;
				return;
			}
		}
		else
		{
			fadeDown = false;
		}
	}
}
