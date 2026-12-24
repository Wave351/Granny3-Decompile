// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public partial class LocksOnOff
{
	public virtual void Start()
	{
		UnityEngine.UI.Toggle toggle = GetComponent<UnityEngine.UI.Toggle>();
		m_Toggle = toggle;
		toggle.onValueChanged.AddListener(new UnityAction<bool>(Start_Lambda2_0));
		if (PlayerPrefs.GetInt("twoLocksOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
			{
				m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = false;
				return;
			}
		}
		else if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			m_Toggle.GetComponent<UnityEngine.UI.Toggle>().isOn = true;
		}
	}

	public virtual void Update()
	{
		if (PlayerPrefs.GetInt("twoLocksOnOff") == 0)
		{
			if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
			{
				if (m_Toggle != null)
				{
					UnityEngine.UI.Toggle toggle = m_Toggle.GetComponent<UnityEngine.UI.Toggle>();
					if (toggle != null)
					{
						toggle.isOn = false;
						return;
					}
				}
				throw new System.NullReferenceException();
				return;
			}
		}
		else if (PlayerPrefs.GetInt("twoLocksOnOff") == 1)
		{
			if (m_Toggle != null)
			{
				UnityEngine.UI.Toggle toggle2 = m_Toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle2 != null)
				{
					toggle2.isOn = true;
					return;
				}
			}
			throw new System.NullReferenceException();
			return;
		}
	}

	private void ToggleValueChanged(Toggle change)
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (toggle != null)
		{
			if (!toggle.isOn)
			{
				twoLocksOnOff = true;
				UnityEngine.UI.Toggle toggle2 = toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle2 == null)
				{
					throw new System.NullReferenceException();
					return;
				}
				toggle2.isOn = false;
				PlayerPrefs.SetInt("twoLocksOnOff", 0);
			}
			else
			{
				UnityEngine.UI.Toggle toggle3 = toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle3 == null)
				{
					throw new System.NullReferenceException();
					return;
				}
				toggle3.isOn = true;
				if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
				{
					PlayerPrefs.SetInt("twoLocksOnOff", 1);
					return;
				}
			}
			return;
		}
		throw new System.NullReferenceException();
	}

	private void Start_Lambda2_0(bool p0)
	{
		UnityEngine.UI.Toggle toggle = m_Toggle;
		if (toggle != null)
		{
			if (!toggle.isOn)
			{
				twoLocksOnOff = true;
				UnityEngine.UI.Toggle toggle2 = toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle2 == null)
				{
					throw new System.NullReferenceException();
					return;
				}
				toggle2.isOn = false;
				PlayerPrefs.SetInt("twoLocksOnOff", 0);
			}
			else
			{
				UnityEngine.UI.Toggle toggle3 = toggle.GetComponent<UnityEngine.UI.Toggle>();
				if (toggle3 == null)
				{
					throw new System.NullReferenceException();
					return;
				}
				toggle3.isOn = true;
				if (PlayerPrefs.GetInt("fogOnExtreme") == 0)
				{
					PlayerPrefs.SetInt("twoLocksOnOff", 1);
					return;
				}
			}
			return;
		}
		throw new System.NullReferenceException();
	}
}
