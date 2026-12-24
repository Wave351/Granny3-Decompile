// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class mouseSensitivity
{
	private void Start()
	{
		UnityEngine.UI.Slider slider = m_slider;
		if (PlayerPrefs.GetFloat("MouseSens") == 0f)
		{
			slider.value = 2f;
			return;
		}
		slider.value = PlayerPrefs.GetFloat("MouseSens", 0f);
	}

	public void MouseSens(float mouse)
	{
		Player.GetComponent<FPSControllerNEW>().mouseSens = m_slider.value;
		PlayerPrefs.SetFloat("MouseSens", m_slider.value);
	}
}
