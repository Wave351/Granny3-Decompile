// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class nightmareOnOff
{
	public virtual void Start()
	{
		UnityEngine.UI.Toggle toggle = GetComponent<UnityEngine.UI.Toggle>();
		m_Toggle = toggle;
		toggle.onValueChanged.AddListener(new UnityAction<bool>(Start_Lambda26_0));
		if (PlayerPrefs.GetInt("NightMareOnOff") != 0)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
			}
			return;
		}
		m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
	}

	public virtual void Update()
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 0)
		{
			if (toggle != null)
			{
				UnityEngine.UI.Toggle toggle2 = toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle2 != null)
				{
					toggle2.isOn = false;
					return;
				}
			}
		}
		else if (toggle != null)
		{
			UnityEngine.UI.Toggle toggle3 = toggle.GetComponent<UnityEngine.UI.Toggle>();
			if (toggle3 != null)
			{
				toggle3.isOn = true;
				return;
			}
		}
		throw new System.NullReferenceException();
	}

	private void ToggleValueChanged(Toggle change)
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (!toggle.isOn)
		{
			toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
			PlayerPrefs.SetInt("NightMareOnOff", 0);
			Object1.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object2.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object3.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object4.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object5.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object6.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object7.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object8.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object9.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object10.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object11.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object12.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object13.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object14.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object15.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object16.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object17.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object18.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object19.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Object20.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			ShotgunPart1.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			ShotgunPart2.GetComponent<ChangeToNightmareColorMenu>().NightmareOff();
			Rats.SetActive(false);
			if (PlayerPrefs.GetInt("musikOnOff") == 0)
			{
				NightmareMusicHolder.SetActive(false);
				musicHolder.SetActive(true);
				return;
			}
		}
		else
		{
			toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
			PlayerPrefs.SetInt("NightMareOnOff", 1);
			Object1.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object2.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object3.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object4.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object5.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object6.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object7.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object8.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object9.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object10.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object11.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object12.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object13.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object14.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object15.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object16.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object17.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object18.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object19.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Object20.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			ShotgunPart1.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			ShotgunPart2.GetComponent<ChangeToNightmareColorMenu>().NightmareOn();
			Rats.SetActive(true);
			if (PlayerPrefs.GetInt("musikOnOff") == 0)
			{
				NightmareMusicHolder.SetActive(true);
				musicHolder.SetActive(false);
				return;
			}
		}
	}

	private void Start_Lambda26_0(bool p0)
	{
		ToggleValueChanged(m_Toggle);
	}
}
