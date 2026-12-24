// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.UI;

public partial class CameraSwitch
{
	private void OnEnable()
	{
		text.text = objects[m_CurrentActiveObject].name;
	}

	public void NextCamera()
	{
		int next = m_CurrentActiveObject + 1 < objects.Length ? m_CurrentActiveObject + 1 : 0;
		for (int i = 0; i < objects.Length; i++)
		{
			objects[i].SetActive(i == next);
		}
		m_CurrentActiveObject = next;
		text.text = objects[next].name;
	}
}
