// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityTemplateProjects;

namespace UnityTemplateProjects
{
	public partial class SimpleCameraController
	{
		private void OnEnable()
		{
			CameraState targetCameraState = m_TargetCameraState;
			Transform transform2 = transform;
			targetCameraState.pitch = transform2.eulerAngles.x;
			targetCameraState.yaw = transform2.eulerAngles.y;
			targetCameraState.roll = transform2.eulerAngles.z;
			targetCameraState.x = transform2.position.x;
			targetCameraState.y = transform2.position.y;
			targetCameraState.z = transform2.position.z;
			CameraState interpolatingCameraState = m_InterpolatingCameraState;
			Transform transform3 = transform;
			interpolatingCameraState.pitch = transform3.eulerAngles.x;
			interpolatingCameraState.yaw = transform3.eulerAngles.y;
			interpolatingCameraState.roll = transform3.eulerAngles.z;
			interpolatingCameraState.x = transform3.position.x;
			interpolatingCameraState.y = transform3.position.y;
			interpolatingCameraState.z = transform3.position.z;
		}

		private Vector3 GetInputTranslationDirection()
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			if (Input.GetKey(KeyCode.W))
			{
				num = Vector3.forward.x + num;
				num2 = Vector3.forward.y + num2;
				num3 = Vector3.forward.z + num3;
			}
			if (Input.GetKey(KeyCode.S))
			{
				num = Vector3.back.x + num;
				num2 = Vector3.back.y + num2;
				num3 = Vector3.back.z + num3;
			}
			if (Input.GetKey(KeyCode.A))
			{
				num = Vector3.left.x + num;
				num2 = Vector3.left.y + num2;
				num3 = Vector3.left.z + num3;
			}
			if (Input.GetKey(KeyCode.D))
			{
				num = Vector3.right.x + num;
				num2 = Vector3.right.y + num2;
				num3 = Vector3.right.z + num3;
			}
			if (Input.GetKey(KeyCode.Q))
			{
				num = Vector3.down.x + num;
				num2 = Vector3.down.y + num2;
				num3 = Vector3.down.z + num3;
			}
			if (Input.GetKey(KeyCode.E))
			{
				num = Vector3.up.x + num;
				num2 = Vector3.up.y + num2;
				num3 = Vector3.up.z + num3;
			}
			return new Vector3(num, num2, num3);
		}

		private void Update()
		{
			if (Input.GetMouseButtonDown(1))
			{
				Cursor.lockState = CursorLockMode.Locked;
			}
			if (Input.GetMouseButtonUp(1))
			{
				Cursor.visible = true;
				Cursor.lockState = CursorLockMode.None;
			}
			if (Input.GetMouseButton(1))
			{
				Vector2 mouseMovement = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y") * (invertY ? 1 : -1));
				float sensitivity = mouseSensitivityCurve.Evaluate(mouseMovement.magnitude);
				m_TargetCameraState.yaw += mouseMovement.x * sensitivity;
				m_TargetCameraState.pitch += mouseMovement.y * sensitivity;
			}
			Vector3 translation = GetInputTranslationDirection() * Time.deltaTime;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				translation *= 10f;
			}
			boost += Input.mouseScrollDelta.y * 0.2f;
			translation *= Mathf.Pow(2f, boost);
			m_TargetCameraState.Translate(translation);
			float positionLerpPct = 1f - Mathf.Exp(Mathf.Log(1f - 0.99f) / positionLerpTime * Time.deltaTime);
			float rotationLerpPct = 1f - Mathf.Exp(Mathf.Log(1f - 0.99f) / rotationLerpTime * Time.deltaTime);
			m_InterpolatingCameraState.LerpTowards(m_TargetCameraState, positionLerpPct, rotationLerpPct);
			m_InterpolatingCameraState.UpdateTransform(transform);
		}

		public SimpleCameraController()
		{
			m_TargetCameraState = new CameraState();
			m_InterpolatingCameraState = new CameraState();
			boost = 3.5f;
			positionLerpTime = 0.2f;
			mouseSensitivityCurve = new AnimationCurve(new Keyframe(0f, 0.5f, 0f, 5f), new Keyframe(1f, 2.5f, 0f, 0f));
			rotationLerpTime = 0.01f;
		}
	}
}
