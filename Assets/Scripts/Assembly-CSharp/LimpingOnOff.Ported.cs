// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class LimpingOnOff
{
	public void Start()
	{
		if (PlayerPrefs.GetInt("limpingOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("limpingOnOff") == 1)
			{
				if (m_Toggle == null)
				{
					throw new System.NullReferenceException();
					return;
				}
				m_Toggle.isOn = false;
			}
			return;
		}
		if (m_Toggle != null)
		{
			m_Toggle.isOn = true;
			return;
		}
		throw new System.NullReferenceException();
	}

	public void ToggleValueChanged()
	{
		UnityEngine.UI.Toggle toggle = default;
		bool flag = m_Toggle.isOn;
		if (flag)
		{
			PlayerPrefs.SetInt("limpingOnOff", 0);
			toggle = m_Toggle;
		}
		else
		{
			PlayerPrefs.SetInt("limpingOnOff", 1);
			toggle = m_Toggle;
		}
		toggle.isOn = flag;
		PlayerPrefs.Save();
	}
}
