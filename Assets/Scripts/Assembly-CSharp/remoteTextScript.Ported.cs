// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class remoteTextScript
{
	private void Start()
	{

	}

	private void Update()
	{
		if (textTimerOnOff)
		{
			float num = Time.deltaTime + textTimer;
			textTimer = num;
			if (3f < num)
			{
				textTimerOnOff = false;
				textTimer = 0f;
				needToGetCloserText.SetActive(false);
			}
		}
	}
}
