using UnityEngine;

public class saveSensitivityData : MonoBehaviour
{
	public float sliderValue;

	public virtual void SaveData()
	{
		PlayerPrefs.SetInt("SensSlideData", (int)sliderValue);
	}
}
