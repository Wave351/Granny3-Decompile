// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class TestFPS
{
	private void Start()
	{
		StartCoroutine(FPS());
	}

	private IEnumerator FPS()
	{
		int lastFrameCount = default;
		float lastTime = default;
		lastFrameCount = Time.frameCount;
		lastTime = Time.realtimeSinceStartup;
		yield return new WaitForSeconds(frequency);
		while (true)
		{
			fps = String.Format("FPS: {0}", (Single)((float)(Time.frameCount - lastFrameCount) / (Time.realtimeSinceStartup - lastTime)));
			lastFrameCount = Time.frameCount;
			lastTime = Time.realtimeSinceStartup;
			yield return new WaitForSeconds(frequency);
			continue;
		}
	}

	private void OnGUI()
	{
		Rect value = default;
		int width = UnityEngine.Screen.width;
		value.yMin = 10f;
		value.xMin = (float)(width - 100);
		value.width = 150f;
		value.height = 20f;
		GUI.Label(value, fps);
	}

	public TestFPS()
	{
		frequency = 1f;
	}
}
