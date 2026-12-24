// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class SceneAndURLLoader
{
	private void Awake()
	{
		m_PauseMenu = GetComponentInChildren<PauseMenu>();
	}

	public void SceneLoad(string sceneName)
	{
		m_PauseMenu.MenuOff();
		SceneManager.LoadScene(sceneName);
	}

	public void LoadURL(string url)
	{
		UnityEngine.Application.OpenURL(url);
	}
}
