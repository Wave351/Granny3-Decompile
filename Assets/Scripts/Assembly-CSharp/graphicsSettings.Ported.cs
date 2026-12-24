// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class graphicsSettings
{
	public virtual void Start()
	{
		UnityEngine.UI.Toggle highQualityToggle2 = default;
		if (PlayerPrefs.GetInt("graphSettings") == 0)
		{
			highQualityToggle2 = highQualityToggle;
		}
		else if (PlayerPrefs.GetInt("graphSettings") == 1)
		{
			highQualityToggle2 = mediumQualityToggle;
		}
		else
		{
			if (PlayerPrefs.GetInt("graphSettings") != 2)
			{
				return;
			}
			highQualityToggle2 = lowQualityToggle;
		}
		highQualityToggle2.isOn = true;
	}

	public void SetLowQuality()
	{
		if (!lowOn)
		{
			lowOn = true;
			mediumOn = false;
			highOn = false;
			QualitySettings.SetQualityLevel(0, true);
			PlayerPrefs.SetInt("graphSettings", 2);
			lowQualityToggle.isOn = true;
			lowQualityToggle.interactable = false;
			highQualityToggle.interactable = true;
			mediumQualityToggle.interactable = true;
		}
	}

	public void SetMediumQuality()
	{
		if (!mediumOn)
		{
			lowOn = false;
			mediumOn = true;
			highOn = false;
			QualitySettings.SetQualityLevel(1, true);
			PlayerPrefs.SetInt("graphSettings", 1);
			mediumQualityToggle.isOn = true;
			mediumQualityToggle.interactable = false;
			highQualityToggle.interactable = true;
			lowQualityToggle.interactable = true;
		}
	}

	public void SetHighQuality()
	{
		if (!highOn)
		{
			mediumOn = false;
			highOn = true;
			lowOn = false;
			QualitySettings.SetQualityLevel(2, true);
			PlayerPrefs.SetInt("graphSettings", 0);
			highQualityToggle.isOn = true;
			highQualityToggle.interactable = false;
			lowQualityToggle.interactable = true;
			mediumQualityToggle.interactable = true;
		}
	}
}
