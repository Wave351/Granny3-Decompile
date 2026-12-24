// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class FixMobileDepth
{
	private void Awake()
	{
		Camera camera = GetComponent<Camera>();
		camera.depthTextureMode = (DepthTextureMode)(camera.depthTextureMode | DepthTextureMode.Depth);
	}
}
