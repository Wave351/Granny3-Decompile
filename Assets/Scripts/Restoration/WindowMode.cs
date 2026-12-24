using System;
using UnityEngine;

// Not part of the original game: it always starts in borderless full screen, and F11 switches to a window that can be resized
// and back again. The window's size is remembered.
public class WindowMode : MonoBehaviour
{
	private const string SizeKey = "RestorationWindowSize";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Init()
	{
#if UNITY_STANDALONE && !UNITY_EDITOR
		if (Application.isBatchMode)
		{
			return;
		}
		GameObject go = new GameObject("WindowMode");
		go.hideFlags = HideFlags.HideAndDontSave;
		DontDestroyOnLoad(go);
		go.AddComponent<WindowMode>();
		if (Array.IndexOf(Environment.GetCommandLineArgs(), "-screen-fullscreen") < 0)
		{
			Borderless();
		}
#endif
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F11))
		{
			if (Screen.fullScreenMode == FullScreenMode.Windowed)
			{
				PlayerPrefs.SetInt(SizeKey, Screen.width << 16 | Screen.height);
				Borderless();
			}
			else
			{
				Windowed();
			}
		}
	}

	private static void Borderless()
	{
		DisplayInfo display = Screen.mainWindowDisplayInfo;
		Screen.SetResolution(display.width, display.height, FullScreenMode.FullScreenWindow);
	}

	private static void Windowed()
	{
		DisplayInfo display = Screen.mainWindowDisplayInfo;
		int size = PlayerPrefs.GetInt(SizeKey, 0), width = size >> 16, height = size & 0xffff;
		// First time, a tiny window, or one that no longer fits this monitor: two thirds of the screen.
		if (width < 320 || height < 240 || width > display.workArea.width || height > display.workArea.height)
		{
			width = display.width * 2 / 3;
			height = display.height * 2 / 3;
		}
		Screen.SetResolution(width, height, FullScreenMode.Windowed);
	}
}
