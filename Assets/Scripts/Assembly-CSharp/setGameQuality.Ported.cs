// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class setGameQuality
{
	private void Start()
	{
		if (PlayerPrefs.GetInt("graphSettings") == 1)
		{
			QualitySettings.SetQualityLevel(0, true);
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 0)
		{
			QualitySettings.SetQualityLevel(1, true);
			return;
		}
	}
}
