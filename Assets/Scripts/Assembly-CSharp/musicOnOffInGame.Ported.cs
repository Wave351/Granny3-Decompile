// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class musicOnOffInGame
{
	private void Start()
	{
		UnityEngine.UI.Toggle toggle = GetComponent<UnityEngine.UI.Toggle>();
		m_Toggle = toggle;
		toggle.onValueChanged.AddListener(new UnityAction<bool>(Start_Lambda3_0));
		if (PlayerPrefs.GetInt("musikOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("musikOnOff") == 1)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
			}
			return;
		}
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
	}

	private void ToggleValueChanged(Toggle change)
	{
		GameObject nightmareMusicHolder = default;
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			musicHolder.SetActive(false);
			NightmareMusicHolder.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("musikOnOff", 0);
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

	private void Start_Lambda3_0(bool p0)
	{
		GameObject nightmareMusicHolder = default;
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			musicHolder.SetActive(false);
			NightmareMusicHolder.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("musikOnOff", 0);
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
