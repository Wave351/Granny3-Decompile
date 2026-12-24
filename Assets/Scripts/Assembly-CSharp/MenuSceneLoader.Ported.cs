// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class MenuSceneLoader
{
	private void Awake()
	{
		if (m_Go == null)
		{
			m_Go = UnityEngine.Object.Instantiate(menuUI);
		}
	}
}
