// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class ShowIntroOrNot
{
	public void Start()
	{
		if (PlayerPrefs.GetInt("introOnOff") == 0)
		{
			if (m_Toggle != null)
			{
				UnityEngine.UI.Toggle toggle = m_Toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle != null)
				{
					toggle.isOn = true;
					return;
				}
			}
		}
		else
		{
			if (PlayerPrefs.GetInt("introOnOff") != 1)
			{
				return;
			}
			if (m_Toggle != null)
			{
				UnityEngine.UI.Toggle toggle2 = m_Toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle2 != null)
				{
					toggle2.isOn = false;
					return;
				}
			}
		}
		throw new System.NullReferenceException();
	}

	public void ToggleValueChanged()
	{
		if (!m_Toggle.isOn)
		{
			PlayerPrefs.SetInt("introOnOff", 1);
			m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
			return;
		}
		PlayerPrefs.SetInt("introOnOff", 0);
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
	}
}
