// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class VSyncOnOff
{
	public virtual void Start()
	{
		UnityEngine.UI.Toggle toggle = GetComponent<UnityEngine.UI.Toggle>();
		m_Toggle = toggle;
		toggle.onValueChanged.AddListener(new UnityAction<bool>(Start_Lambda2_0));
		if (PlayerPrefs.GetInt("VSyncOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("VSyncOnOff") == 1)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
			}
			return;
		}
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
	}

	private void ToggleValueChanged(Toggle change)
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (!toggle.isOn)
		{
			UnityEngine.UI.Toggle toggle2 = toggle.GetComponent<UnityEngine.UI.Toggle>();
			if (toggle2 != null)
			{
				toggle2.isOn = false;
				PlayerPrefs.SetInt("VSyncOnOff", 0);
				return;
			}
		}
		else
		{
			UnityEngine.UI.Toggle toggle3 = toggle.GetComponent<UnityEngine.UI.Toggle>();
			if (toggle3 != null)
			{
				toggle3.isOn = true;
				PlayerPrefs.SetInt("VSyncOnOff", 1);
				return;
			}
		}
		throw new System.NullReferenceException();
	}

	private void Start_Lambda2_0(bool p0)
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (!toggle.isOn)
		{
			UnityEngine.UI.Toggle toggle2 = toggle.GetComponent<UnityEngine.UI.Toggle>();
			if (toggle2 != null)
			{
				toggle2.isOn = false;
				PlayerPrefs.SetInt("VSyncOnOff", 0);
				return;
			}
		}
		else
		{
			UnityEngine.UI.Toggle toggle3 = toggle.GetComponent<UnityEngine.UI.Toggle>();
			if (toggle3 != null)
			{
				toggle3.isOn = true;
				PlayerPrefs.SetInt("VSyncOnOff", 1);
				return;
			}
		}
		throw new System.NullReferenceException();
	}
}
