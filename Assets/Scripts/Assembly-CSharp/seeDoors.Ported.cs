// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class seeDoors
{
	public virtual void Start()
	{

	}

	public virtual void FixedUpdate()
	{
		RaycastHit hit = default;
		Vector3 vector3 = myTransform.TransformDirection(Vector3.forward);
		UnityEngine.Debug.DrawLine(transform.position, vector3, new Color(0f, 1f, 0f, 1f));
		if (Physics.Raycast(myTransform.position, vector3, 3f))
		{
			if (hit.collider.gameObject.tag != "innerdoorclosed")
			{
				MonoBehaviour.print("There is something in front of the object!");
			}
		}
	}
}
