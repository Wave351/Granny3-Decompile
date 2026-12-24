using UnityEngine;

namespace GPUInstancer
{
	public class SpaceshipController : MonoBehaviour
	{
		public float engineTorque;

		public float enginePower;

		private Rigidbody shipRigidbody;

		private float rollInput;

		private float thrustInput;

		private float pitchInput;

		private float yawInput;

		private ParticleSystem.EmissionModule engineThrusterEmission;

		private ParticleSystem.EmissionModule engineGlowEmission;

		private Light engineGlowLight;

		private float originalThrusterEmissionRate;

		private float originalGlowEmissionRate;

		private void Awake()
		{
		}

		private void FixedUpdate()
		{
		}

		private void GetInputs()
		{
		}

		private void Move()
		{
		}

		private void AdjustThrusterEffects()
		{
		}
	}
}
