// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class PauseMenu
{
	private void Awake()
	{
		m_MenuToggle = GetComponent<UnityEngine.UI.Toggle>();
	}

	private void MenuOn()
	{
		m_TimeScaleRef = Time.timeScale;
		Time.timeScale = 0f;
		m_VolumeRef = AudioListener.volume;
		AudioListener.volume = 0f;
		m_Paused = true;
	}

	public void MenuOff()
	{
		Time.timeScale = m_TimeScaleRef;
		AudioListener.volume = m_VolumeRef;
		m_Paused = false;
	}

	public void OnMenuStatusChange()
	{
		if (m_MenuToggle.isOn)
		{
			if (!m_Paused)
			{
				m_TimeScaleRef = Time.timeScale;
				Time.timeScale = 0f;
				m_VolumeRef = AudioListener.volume;
				AudioListener.volume = 0f;
				m_Paused = true;
				return;
			}
			if (m_MenuToggle.isOn)
			{
				return;
			}
		}
		if (!m_Paused)
		{
			return;
		}
		Time.timeScale = m_TimeScaleRef;
		AudioListener.volume = m_VolumeRef;
		m_Paused = false;
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			m_MenuToggle.isOn = !m_MenuToggle.isOn;
			UnityEngine.Cursor.visible = m_MenuToggle.isOn;
			return;
		}
	}

	public PauseMenu()
	{
		m_TimeScaleRef = 1f;
		m_VolumeRef = 1f;
	}
}
