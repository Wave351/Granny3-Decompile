// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class FollowTransform
{
	public virtual void Start()
	{
		thisTransform = transform;
	}

	public virtual void Update()
	{
		thisTransform.position = targetTransform.position;
		if (faceForward)
		{
			thisTransform.forward = targetTransform.forward;
		}
	}
}
