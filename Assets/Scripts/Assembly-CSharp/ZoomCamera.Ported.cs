// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using static PortHelpers;

public partial class ZoomCamera
{
	public virtual void Start()
	{
		Transform transform2 = transform;
		thisTransform = transform2;
		Vector3 localPosition = transform2.localPosition;
		defaultLocalPosition = localPosition;
		currentZoom = zoom;
	}

	public virtual void Update()
	{
		RaycastHit hit = default;
		float magnitude = default;
		float num = zoomMin;
		float num2 = zoom;
		if (num2 < num || (Seq(num = zoomMax) && num < num2))
		{
			num2 = num;
		}
		zoom = num2;
		if (Physics.Linecast(origin.position, thisTransform.parent.TransformPoint(thisTransform.parent.InverseTransformDirection(thisTransform.forward * zoom) + defaultLocalPosition), out hit, -261))
		{
			magnitude = (thisTransform.TransformDirection(Vector3.forward) + hit.point - thisTransform.parent.TransformPoint(defaultLocalPosition)).magnitude;
		}
		else
		{
			magnitude = zoom;
		}
		targetZoom = magnitude;
		float num3 = targetZoom;
		float num4 = zoomMin;
		if (num4 <= num3)
		{
			num4 = num3;
			if (zoomMax < num3)
			{
				num4 = zoomMax;
			}
		}
		targetZoom = num4;
		if (smoothZoomIn || (Seq(num3 = num4) && num4 - currentZoom <= 0f))
		{
			num3 = Mathf.SmoothDamp(currentZoom, num4, ref zoomVelocity, seekTime, Mathf.Infinity, Time.deltaTime);
		}
		currentZoom = num3;
		thisTransform.localPosition = thisTransform.parent.InverseTransformDirection(thisTransform.forward * currentZoom) + defaultLocalPosition;
	}

	public ZoomCamera()
	{
		zoomMin = -5f;
		zoomMax = 5f;
		seekTime = 1f;
	}
}
