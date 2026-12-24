// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class RotationConstraint
{
	public virtual void Start()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		thisTransform = transform;
		ConstraintAxis axis2 = axis;
		if (axis2 == ConstraintAxis.X)
		{
			num = Vector3.right.x;
			num2 = Vector3.right.y;
			num3 = Vector3.right.z;
		}
		else if (axis2 == ConstraintAxis.Y)
		{
			num = Vector3.up.x;
			num2 = Vector3.up.y;
			num3 = Vector3.up.z;
		}
		else
		{
			if (axis2 != ConstraintAxis.Z)
			{
				Quaternion quaternion = Quaternion.AngleAxis(thisTransform.localRotation.eulerAngles[(int)axis], rotateAround);
				Quaternion quaternion2 = Quaternion.AngleAxis(min, rotateAround);
				float num4 = rotateAround.z;
				float num5 = max;
				minQuaternion = new Quaternion(quaternion2.w * quaternion.x + quaternion2.x * quaternion.w + quaternion2.z * quaternion.y - quaternion2.y * quaternion.z, quaternion.y * quaternion2.w + quaternion2.y * quaternion.w + quaternion.z * quaternion2.x - quaternion2.z * quaternion.x, quaternion.z * quaternion2.w + quaternion2.z * quaternion.w + quaternion2.y * quaternion.x - quaternion.y * quaternion2.x, quaternion2.w * quaternion.w - quaternion.x * quaternion2.x - quaternion2.y * quaternion.y - quaternion.z * quaternion2.z);
				Quaternion quaternion3 = Quaternion.AngleAxis(num5, new Vector3(rotateAround.x, rotateAround.y, num4));
				maxQuaternion = new Quaternion(quaternion.x * quaternion3.w + quaternion.w * quaternion3.x + quaternion.y * quaternion3.z - quaternion.z * quaternion3.y, quaternion.w * quaternion3.y + quaternion.y * quaternion3.w + quaternion.z * quaternion3.x - quaternion.x * quaternion3.z, quaternion.w * quaternion3.z + quaternion.z * quaternion3.w + quaternion.x * quaternion3.y - quaternion.y * quaternion3.x, quaternion.w * quaternion3.w - quaternion.x * quaternion3.x - quaternion.y * quaternion3.y - quaternion.z * quaternion3.z);
				range = max - min;
				return;
			}
			num = Vector3.forward.x;
			num2 = Vector3.forward.y;
			num3 = Vector3.forward.z;
		}
		rotateAround = new Vector3(num, (float)(int)num2, num3);
		Quaternion quaternion4 = Quaternion.AngleAxis(thisTransform.localRotation.eulerAngles[(int)axis], rotateAround);
		Quaternion quaternion5 = Quaternion.AngleAxis(min, rotateAround);
		float num6 = rotateAround.z;
		float num7 = max;
		minQuaternion = new Quaternion(quaternion5.w * quaternion4.x + quaternion5.x * quaternion4.w + quaternion5.z * quaternion4.y - quaternion5.y * quaternion4.z, quaternion4.y * quaternion5.w + quaternion5.y * quaternion4.w + quaternion4.z * quaternion5.x - quaternion5.z * quaternion4.x, quaternion4.z * quaternion5.w + quaternion5.z * quaternion4.w + quaternion5.y * quaternion4.x - quaternion4.y * quaternion5.x, quaternion5.w * quaternion4.w - quaternion4.x * quaternion5.x - quaternion5.y * quaternion4.y - quaternion4.z * quaternion5.z);
		Quaternion quaternion6 = Quaternion.AngleAxis(num7, new Vector3(rotateAround.x, rotateAround.y, num6));
		maxQuaternion = new Quaternion(quaternion4.x * quaternion6.w + quaternion4.w * quaternion6.x + quaternion4.y * quaternion6.z - quaternion4.z * quaternion6.y, quaternion4.w * quaternion6.y + quaternion4.y * quaternion6.w + quaternion4.z * quaternion6.x - quaternion4.x * quaternion6.z, quaternion4.w * quaternion6.z + quaternion4.z * quaternion6.w + quaternion4.x * quaternion6.y - quaternion4.y * quaternion6.x, quaternion4.w * quaternion6.w - quaternion4.x * quaternion6.x - quaternion4.y * quaternion6.y - quaternion4.z * quaternion6.z);
		range = max - min;
	}

	public virtual void LateUpdate()
	{
		float num = default;
		Quaternion localRotation = thisTransform.localRotation;
		Quaternion quaternion = Quaternion.AngleAxis(localRotation.eulerAngles[(int)axis], rotateAround);
		float num2 = Mathf.Abs(minQuaternion.y * quaternion.y + minQuaternion.x * quaternion.x + minQuaternion.z * quaternion.z + minQuaternion.w * quaternion.w);
		if (1f <= num2)
		{
			num2 = 1f;
		}
		float num3 = 0f;
		if (num2 <= 0.999999f)
		{
			float num4 = Mathf.Acos((float)(double)num2);
			num = (num4 + num4) * 57.29578f;
		}
		else
		{
			num = 0f;
		}
		double double2 = 0.0;
		float num5 = Mathf.Abs(maxQuaternion.y * quaternion.y + maxQuaternion.x * quaternion.x + maxQuaternion.z * quaternion.z + maxQuaternion.w * quaternion.w);
		if (1f <= num5)
		{
			num5 = 1f;
		}
		if (num5 <= 0.999999f)
		{
			float num6 = Mathf.Acos((float)(double)num5);
			double2 = (num6 + num6) * 57.29578f;
			num3 = (float)double2;
		}
		if (range < num || range < (float)double2)
		{
			Vector3 eulerAngles = localRotation.eulerAngles;
			ConstraintAxis axis2 = axis;
			Quaternion minQuaternion2 = minQuaternion;
			if (num3 < num)
			{
				minQuaternion2 = maxQuaternion;
			}
			eulerAngles[(int)axis2] = minQuaternion2.eulerAngles[(int)axis];
			thisTransform.localEulerAngles = eulerAngles;
		}
	}
}
