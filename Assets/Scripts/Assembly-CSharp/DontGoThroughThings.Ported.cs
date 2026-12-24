// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class DontGoThroughThings
{
	private void Start()
	{
		myRigidbody = GetComponent<Rigidbody>();
		myCollider = GetComponent<Collider>();
		previousPosition = myRigidbody.position;
		minimumExtent = Mathf.Min(Mathf.Min(myCollider.bounds.extents.x, myCollider.bounds.extents.y), myCollider.bounds.extents.z);
		partialExtent = minimumExtent * (1f - skinWidth);
		sqrMinimumExtent = minimumExtent * minimumExtent;
	}

	private void FixedUpdate()
	{
		RaycastHit hit = default;
		Vector3 position = myRigidbody.position;
		float num = position.x - previousPosition.x;
		float num2 = position.y - previousPosition.y;
		float num3 = position.z - previousPosition.z;
		float num4 = num * num + num2 * num2 + num3 * num3;
		if (sqrMinimumExtent < num4)
		{
			float num5 = Mathf.Sqrt((float)(double)num4);
			if (Physics.Raycast(previousPosition, new Vector3(num, num2, num3), out hit, num5, layerMask))
			{
				if (!hit.collider)
				{
					return;
				}
				if (hit.collider.isTrigger)
				{
					hit.collider.SendMessage("OnTriggerEnter", myCollider);
				}
				if (!hit.collider.isTrigger)
				{
					Vector3 point = hit.point;
					float num6 = partialExtent;
					myRigidbody.position = new Vector3(point.x - num / num5 * num6, point.y - num2 / num5 * num6, point.z - num3 / num5 * num6);
				}
			}
		}
		Vector3 position2 = myRigidbody.position;
		previousPosition = position2;
	}

	public DontGoThroughThings()
	{
		layerMask = -1;
		skinWidth = 0.1f;
	}
}
