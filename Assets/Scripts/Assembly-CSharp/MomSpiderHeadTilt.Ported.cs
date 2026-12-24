// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class MomSpiderHeadTilt
{
	private void Start()
	{

	}

	private void FixedUpdate()
	{
		Align();
	}

	private void Align()
	{
		Vector3 up = transform.up;
		theRay = new Vector3(-up.x, (float)(int)(-up.y), -up.z);
		if (Physics.Raycast(transform.position, theRay, out hit, 20f, (int)terainMask))
		{
			Quaternion quaternion = Quaternion.FromToRotation(transform.up, hit.normal);
			Quaternion rotation = transform.parent.rotation;
			transform.rotation = Quaternion.Lerp(transform.rotation, new Quaternion(rotation.w * quaternion.x + rotation.x * quaternion.w + rotation.z * quaternion.y - rotation.y * quaternion.z, quaternion.y * rotation.w + rotation.y * quaternion.w + quaternion.z * rotation.x - rotation.z * quaternion.x, quaternion.z * rotation.w + rotation.z * quaternion.w + rotation.y * quaternion.x - quaternion.y * rotation.x, rotation.w * quaternion.w - quaternion.x * rotation.x - rotation.y * quaternion.y - quaternion.z * rotation.z), Time.deltaTime / 0.15f);
		}
	}
}
