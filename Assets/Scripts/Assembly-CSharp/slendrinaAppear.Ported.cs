// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class slendrinaAppear
{
	public virtual IEnumerator Start()
	{
		shader1 = Shader.Find("Legacy Shaders/Self-Illumin/VertexLit");
		shader2 = Shader.Find("Mobile/Transparent/Vertex Color");
		yield return new WaitForSeconds(10f);
		NosTexture.GetComponent<Renderer>().material.shader = shader2;
		SlendrinaAppear = true;
		fadeUpDown = true;
		eyeLock.SetActive(false);
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(gameObject);
	}

	public virtual void Update()
	{
		if (SlendrinaAppear && fadeUpDown)
		{
			Color color = NosTexture.GetComponent<Renderer>().material.color;
			NosTexture.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, NosTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.04f * fadeSpeed);
		}
	}
}
