using UnityEngine;

namespace GPUInstancer
{
	[RequireComponent(typeof(CharacterController))]
	public class FPController : MonoBehaviour
	{
		[SerializeField]
		public float m_WalkSpeed;

		[SerializeField]
		public float m_RunSpeed;

		[SerializeField]
		public float m_JumpSpeed;

		private bool m_IsWalking;

		private MouseLook m_MouseLook;

		private Camera m_Camera;

		private bool m_Jump;

		private float m_YRotation;

		private Vector2 m_Input;

		private Vector3 m_MoveDir;

		private CharacterController m_CharacterController;

		private CollisionFlags m_CollisionFlags;

		private bool m_PreviouslyGrounded;

		private bool m_Jumping;

		private float m_StickToGroundForce;

		private float m_GravityMultiplier;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		private void GetInput(out float speed)
		{
			speed = default;
		}

		private void RotateView()
		{
		}

		private void OnControllerColliderHit(ControllerColliderHit hit)
		{
		}
	}
}
