// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class SeeDooropener
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		Vector3 vector3 = yellowRay1.transform.TransformDirection(Vector3.forward);
		UnityEngine.Debug.DrawRay(yellowRay1.transform.position, vector3 * 3f, new Color(1f, 0.92156863f, 0.015686275f, 1f));
		if (Physics.Raycast(yellowRay1.transform.position, vector3, out hit, 4f))
		{
			if (hit.collider.gameObject.tag == "dooropener")
			{
				hitDoorButton.SetActive(true);
				return;
			}
			if (hit.collider.gameObject.tag != "Untagged")
			{
				return;
			}
		}
		hitDoorButton.SetActive(false);
	}
}
