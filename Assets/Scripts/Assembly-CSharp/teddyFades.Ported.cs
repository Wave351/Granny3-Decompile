// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class teddyFades
{
	private void Start()
	{
		shader1 = Shader.Find("Legacy Shaders/Transparent/VertexLit");
	}

	private void Update()
	{
		if (startFade)
		{
			rend.GetComponent<Renderer>().material.shader = shader1;
			Color color = teddyTexture.GetComponent<Renderer>().material.color;
			teddyTexture.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, teddyTexture.GetComponent<Renderer>().material.color.a - Time.deltaTime * 0.7f);
			if (teddyTexture.GetComponent<Renderer>().material.color.a < 0f)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
