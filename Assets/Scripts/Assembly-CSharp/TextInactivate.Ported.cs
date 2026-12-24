// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class TextInactivate
{
	public virtual void Start()
	{
		Vector3 localPosition = transform.localPosition;
		transform.localPosition = new Vector3(localPosition.x, 14.15f, localPosition.z);
		travelDown = true;
	}

	public virtual void Update()
	{
		if (travelDown)
		{
			timer -= Time.deltaTime;
			Vector3 localPosition = transform.localPosition;
			transform.localPosition = new Vector3(localPosition.x, transform.localPosition.y - 0.001f, localPosition.z);
		}
		if (timer < 0f)
		{
			travelDown = false;
			timer = 3f;
			Vector3 localPosition2 = transform.localPosition;
			transform.localPosition = new Vector3(localPosition2.x, 14.15f, localPosition2.z);
			gameObject.SetActive(false);
		}
	}

	public TextInactivate()
	{
		timer = 3f;
	}
}
