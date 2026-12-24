// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class SensitivitySlider
{
	public virtual void Start()
	{
		float num = default;
		if (PlayerPrefs.GetInt("SensSlideData") == 0)
		{
			PlayerPrefs.SetInt("SensSlideData", 150);
			num = 150f;
		}
		else
		{
			num = (float)PlayerPrefs.GetInt("SensSlideData");
		}
		hSliderValue = num;
		slider.value = savedValue.GetComponent<saveSensitivityData>().sliderValue;
	}

	public virtual void Update()
	{

	}

	public void DragSlider(float value)
	{
		savedValue.GetComponent<saveSensitivityData>().sliderValue = value;
		hSliderValue = value;
	}
}
