using UnityEngine;

public partial class ExampleWheelController : MonoBehaviour
{
	private static class Uniforms
	{
		internal static readonly int _MotionAmount;

		static Uniforms()
		{
			_MotionAmount = Shader.PropertyToID("_MotionAmount");
		}
	}

	public float acceleration;

	public Renderer motionVectorRenderer;

	private Rigidbody m_Rigidbody;
}
