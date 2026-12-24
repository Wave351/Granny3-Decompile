// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class plattaflyttas
{
	public virtual void update()
	{

	}

	public virtual void MovePlatta()
	{
		float num = default;
		Transform transform2 = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		if (!Upp)
		{
			if (!H)
			{
				if (Ner)
				{
					gameObject.transform.localPosition = gameObject.transform.localPosition;
					AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
					return;
				}
				if (!V)
				{
					return;
				}
				Vector3 localPosition = gameObject.transform.localPosition;
				num = localPosition.z;
				transform2 = gameObject.transform;
				num2 = localPosition.y;
				num3 = gameObject.transform.localPosition.x + 0.5f;
			}
			else
			{
				Vector3 localPosition2 = gameObject.transform.localPosition;
				num = localPosition2.z;
				transform2 = gameObject.transform;
				num3 = gameObject.transform.localPosition.x - 0.5f;
				num2 = localPosition2.y;
			}
			num4 = num3;
			num5 = num2;
		}
		else
		{
			Vector3 localPosition3 = gameObject.transform.localPosition;
			transform2 = gameObject.transform;
			num4 = localPosition3.x;
			num5 = localPosition3.y;
			num = localPosition3.z;
		}
		transform2.localPosition = new Vector3(num4, num5, num);
		AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
	}
}
