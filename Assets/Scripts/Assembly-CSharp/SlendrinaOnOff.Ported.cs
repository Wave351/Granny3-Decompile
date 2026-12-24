// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class SlendrinaOnOff
{
	public void Start()
	{
		if (PlayerPrefs.GetInt("slendrinaOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("slendrinaOnOff") == 1)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
				slendrinaHolder.SetActive(false);
			}
			return;
		}
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
		slendrinaHolder.SetActive(true);
	}

	public void ToggleValueChanged()
	{
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("slendrinaOnOff", 1);
			m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
			slendrinaHolder.SetActive(false);
			return;
		}
		PlayerPrefs.SetInt("slendrinaOnOff", 0);
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
		slendrinaHolder.SetActive(true);
	}
}
