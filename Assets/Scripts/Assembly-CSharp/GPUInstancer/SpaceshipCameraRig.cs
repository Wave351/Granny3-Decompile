using UnityEngine;

namespace GPUInstancer
{
	public class SpaceshipCameraRig : MonoBehaviour
	{
		public Transform m_Target;

		public float m_MoveSpeed;

		public float m_TurnSpeed;

		public float m_RollSpeed;

		public bool m_FollowVelocity;

		public bool m_FollowTilt;

		public float m_SpinTurnLimit;

		public float m_TargetVelocityLowerLimit;

		public float m_SmoothTurnTime;

		private Vector3 m_LastTargetPosition;

		private Rigidbody targetRigidbody;

		private float m_LastFlatAngle;

		private float m_CurrentTurnAmount;

		private float m_TurnSpeedVelocityChange;

		private Vector3 m_RollUp;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void FollowTarget(float deltaTime)
		{
		}
	}
}
