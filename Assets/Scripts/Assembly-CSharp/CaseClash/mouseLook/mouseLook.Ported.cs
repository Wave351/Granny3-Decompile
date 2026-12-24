// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class mouseLook
{
	private void Start()
	{

	}

	private void Update()
	{
		transform.Rotate(new Vector3(0f, Input.GetAxis("Mouse X"), 0f));
	}
}
