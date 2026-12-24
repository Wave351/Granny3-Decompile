// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class waterMoving
{
	private void Update()
	{
		GetComponent<Renderer>().material.mainTextureOffset = new Vector2(Time.time * Scrollx, Time.time * Scrolly);
	}

	public waterMoving()
	{
		Scrollx = 0.5f;
		Scrolly = 0.5f;
	}
}
