// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class RagdollShotFade
{
	public virtual IEnumerator Start()
	{
		gameController = GameObject.Find("GameController");
		shader1 = Shader.Find("Legacy Shaders/Transparent/VertexLit");
		if (PlayerPrefs.GetInt("DifficultyData") != 3)
		{
			yield return new WaitForSeconds(fadeStartTime);
			ragdollFade = true;
		}
		else
		{
			yield return new WaitForSeconds(15f);
			ragdollFade = true;
		}
	}

	public virtual void Update()
	{
		if (gameController.GetComponent<grannyRestartReal>().playerDead)
		{
			ragdollFade = true;
		}
		if (ragdollFade)
		{
			timerCount -= Time.deltaTime;
			weapon.SetActive(false);
			rend.GetComponent<Renderer>().material.shader = shader1;
			Color color = ragdollTexture.GetComponent<Renderer>().material.color;
			ragdollTexture.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, ragdollTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.2f);
		}
		if (timerCount < 0f)
		{
			ragdollFade = false;
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public RagdollShotFade()
	{
		ragdollFade = true;
		timerCount = 5f;
		checkFadeEarly = true;
	}
}
