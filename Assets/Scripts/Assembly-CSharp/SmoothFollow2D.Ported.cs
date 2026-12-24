// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class SmoothFollow2D
{
	public virtual void Start()
	{
		thisTransform = transform;
	}

	public virtual void Update()
	{
		Vector3 position = thisTransform.position;
		thisTransform.position = new Vector3(Mathf.SmoothDamp(thisTransform.position.x, target.position.x, ref velocity.x, smoothTime, Mathf.Infinity, Time.deltaTime), position.y, position.z);
		Vector3 position2 = thisTransform.position;
		thisTransform.position = new Vector3(position2.x, Mathf.SmoothDamp(thisTransform.position.y, target.position.y, ref velocity.y, smoothTime, Mathf.Infinity, Time.deltaTime), position2.z);
	}

	public SmoothFollow2D()
	{
		smoothTime = 0.3f;
	}
}
