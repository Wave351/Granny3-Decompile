// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class splashScreenStart
{
	private void Start()
	{
		UnityEngine.Cursor.visible = false;
		UnityEngine.Screen.lockCursor = true;
		StartCoroutine(readyToStart());
	}

	public virtual IEnumerator readyToStart()
	{
		yield return new WaitForSeconds(0.5f);
		text.SetActive(true);
		yield return new WaitForSeconds(14f);
		SceneManager.LoadScene("Menu");
	}
}
