// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class pushRigidbody
{
	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (attachedRigidbody != null)
		{
			if (!attachedRigidbody.isKinematic)
			{
				if (-0.3f <= hit.moveDirection.y)
				{
					float num = pushPower;
					attachedRigidbody.linearVelocity = new Vector3(num * hit.moveDirection.x, num * 0f, num * hit.moveDirection.z);
				}
			}
		}
	}

	public pushRigidbody()
	{
		pushPower = 2f;
	}
}
