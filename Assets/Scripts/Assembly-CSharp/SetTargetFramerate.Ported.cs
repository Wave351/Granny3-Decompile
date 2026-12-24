// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SetTargetFramerate
{
	private void Awake()
	{
		if (PlayerPrefs.GetInt("VSyncOnOff", 1) != 1)
		{
			QualitySettings.vSyncCount = 0;
			UnityEngine.Application.targetFrameRate = 60;
			return;
		}
		QualitySettings.vSyncCount = 1;
		UnityEngine.Application.targetFrameRate = -1;
	}
}
