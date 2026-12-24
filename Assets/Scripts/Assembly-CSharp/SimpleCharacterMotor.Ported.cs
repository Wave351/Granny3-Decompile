// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class SimpleCharacterMotor
{
	private void Awake()
	{
		controller = GetComponent<CharacterController>();
		UnityEngine.Cursor.lockState = cursorLockMode;
		UnityEngine.Cursor.visible = cursorVisible;
		float num = Quaternion.identity.y;
		float num2 = Quaternion.identity.z;
		float num3 = Quaternion.identity.w;
		float num4 = Quaternion.identity.x;
		float num5 = Quaternion.identity.y;
		float num6 = Quaternion.identity.z;
		float num7 = Quaternion.identity.w;
		targetPivotRotation = new Quaternion(Quaternion.identity.x, num, num2, num3);
		targetRotation = new Quaternion(num4, num5, num6, num7);
	}

	private void Update()
	{
		UpdateTranslation();
		UpdateLookRotation();
	}

	private void UpdateLookRotation()
	{
		float num = (float)((!invertY ? 1 : 0) * 2 - 1) * Input.GetAxis("Mouse Y");
		Quaternion localRotation = transform.localRotation;
		Quaternion quaternion = Quaternion.AngleAxis(lookSpeed * Input.GetAxis("Mouse X") * Time.deltaTime, Vector3.up);
		Transform cameraPivot2 = cameraPivot;
		targetRotation = new Quaternion(quaternion.w * localRotation.x + quaternion.x * localRotation.w + quaternion.z * localRotation.y - quaternion.y * localRotation.z, localRotation.y * quaternion.w + quaternion.y * localRotation.w + localRotation.z * quaternion.x - quaternion.z * localRotation.x, localRotation.z * quaternion.w + quaternion.z * localRotation.w + quaternion.y * localRotation.x - localRotation.y * quaternion.x, quaternion.w * localRotation.w - localRotation.x * quaternion.x - quaternion.y * localRotation.y - localRotation.z * quaternion.z);
		Quaternion localRotation2 = cameraPivot2.localRotation;
		Quaternion quaternion2 = Quaternion.AngleAxis(lookSpeed * num * Time.deltaTime, Vector3.right);
		targetPivotRotation = new Quaternion(quaternion2.w * localRotation2.x + quaternion2.x * localRotation2.w + quaternion2.z * localRotation2.y - quaternion2.y * localRotation2.z, localRotation2.y * quaternion2.w + quaternion2.y * localRotation2.w + localRotation2.z * quaternion2.x - quaternion2.z * localRotation2.x, localRotation2.z * quaternion2.w + quaternion2.z * localRotation2.w + quaternion2.y * localRotation2.x - localRotation2.y * quaternion2.x, quaternion2.w * localRotation2.w - localRotation2.x * quaternion2.x - quaternion2.y * localRotation2.y - localRotation2.z * quaternion2.z);
		transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * 15f);
		Transform cameraPivot3 = cameraPivot;
		cameraPivot3.localRotation = Quaternion.Slerp(cameraPivot3.localRotation, targetPivotRotation, Time.deltaTime * 15f);
	}

	private void UpdateTranslation()
	{
		if (controller.isGrounded)
		{
			float horizontal = Input.GetAxis("Horizontal");
			float vertical = Input.GetAxis("Vertical");
			speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;
			movement = transform.TransformDirection(new Vector3(horizontal, 0f, vertical) * speed);
		}
		else
		{
			movement.y -= gravity * Time.deltaTime;
		}
		finalMovement = Vector3.Lerp(finalMovement, movement, Time.deltaTime * movementAcceleration);
		controller.Move(finalMovement * Time.deltaTime);
	}

	public SimpleCharacterMotor()
	{
		cursorLockMode = CursorLockMode.Locked;
		walkSpeed = 2f;
		runSpeed = 4f;
		gravity = 9.8f;
		lookSpeed = 45f;
		invertY = true;
		movementAcceleration = 1f;
	}
}
