// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class spiderRay
{
	private void Start()
	{

	}

	private void FixedUpdate()
	{
		RaycastHit hit = default;
		if (Physics.Raycast(checkWalls.transform.position, checkWalls.transform.forward, out hit, 0.7f))
		{
			UnityEngine.Debug.DrawRay(checkWalls.transform.position, checkWalls.transform.forward, new Color(1f, 0.92156863f, 0.015686275f, 1f));
			seWall = hit.collider.tag == "walls";
		}
	}
}
