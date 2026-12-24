// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class stopMusicMenu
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
		GameObject musicHolderNightmare2 = default;
		GameObject musicHolderNightmare3 = default;
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				musicHolderNightmare2 = musicHolderNightmare;
			}
			else
			{
				musicHolderNightmare2 = musicHolder;
			}
			musicHolderNightmare2.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("musikOnOff", 0);
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			musicHolderNightmare3 = musicHolderNightmare;
		}
		else
		{
			musicHolderNightmare3 = musicHolder;
		}
		musicHolderNightmare3.SetActive(true);
	}

	private void Start_Lambda3_0(bool p0)
	{
		GameObject musicHolderNightmare2 = default;
		GameObject musicHolderNightmare3 = default;
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("musikOnOff", 1);
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				musicHolderNightmare2 = musicHolderNightmare;
			}
			else
			{
				musicHolderNightmare2 = musicHolder;
			}
			musicHolderNightmare2.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("musikOnOff", 0);
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			musicHolderNightmare3 = musicHolderNightmare;
		}
		else
		{
			musicHolderNightmare3 = musicHolder;
		}
		musicHolderNightmare3.SetActive(true);
	}
}
