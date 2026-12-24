// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public partial class InGameVolume
{
	private void Start()
	{
		m_slider.value = PlayerPrefs.GetFloat("GameVolume", 0f);
	}

	public void SetVolume(float volume)
	{
		audioMixer.SetFloat("Volume", volume);
		PlayerPrefs.SetFloat("GameVolume", m_slider.value);
	}
}
