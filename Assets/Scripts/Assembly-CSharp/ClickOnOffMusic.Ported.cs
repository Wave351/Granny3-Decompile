// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.UI;

public partial class ClickOnOffMusic
{
	public void Start()
	{
		GameObject nightmareMusicHolder = default;
		if (PlayerPrefs.GetInt("musikOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("musikOnOff") == 1)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
				musicHolder.SetActive(false);
				NightmareMusicHolder.SetActive(false);
			}
			return;
		}
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			nightmareMusicHolder = NightmareMusicHolder;
		}
		else
		{
			nightmareMusicHolder = musicHolder;
		}
		nightmareMusicHolder.SetActive(true);
	}

	public void ToggleValueChanged()
	{
		GameObject nightmareMusicHolder = default;
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
			musicHolder.SetActive(false);
			NightmareMusicHolder.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("musikOnOff", 0);
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			nightmareMusicHolder = NightmareMusicHolder;
		}
		else
		{
			nightmareMusicHolder = musicHolder;
		}
		nightmareMusicHolder.SetActive(true);
	}
}
