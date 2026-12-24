// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using static PortHelpers;

public partial class MouseLook
{
	private void Start()
	{
		Vector3 eulerAngles = transform.localRotation.eulerAngles;
		rotY = eulerAngles.y;
		rotX = eulerAngles.x;
		UnityEngine.Cursor.visible = false;
		UnityEngine.Cursor.lockState = CursorLockMode.Locked;
	}

	private void Update()
	{
		float num = Input.GetAxis("Mouse Y");
		float num2 = rotX;
		float num3 = mouseSensitivity;
		rotY = Time.deltaTime * (mouseSensitivity * Input.GetAxis("Mouse X")) + rotY;
		float num4 = -clampAngle;
		float num5 = Time.deltaTime * num3 * -num + num2;
		if (num5 < num4 || (Seq(num4 = clampAngle) && num4 < num5))
		{
			num5 = num4;
		}
		rotX = num5;
		transform.rotation = Quaternion.Euler(num5, rotY, 0f);
	}

	public MouseLook()
	{
		mouseSensitivity = 100f;
		clampAngle = 80f;
	}
}
