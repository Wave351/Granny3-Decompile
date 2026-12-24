// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using static PortHelpers;

public partial class ExampleWheelController
{
	private void Start()
	{
		Rigidbody rigidbody = GetComponent<Rigidbody>();
		m_Rigidbody = rigidbody;
		rigidbody.maxAngularVelocity = 100f;
	}

	private void Update()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		if (Input.GetKey(KeyCode.UpArrow))
		{
			num = acceleration * -1f;
		}
		else
		{
			if (!Input.GetKey(KeyCode.DownArrow))
			{
				float num4 = -m_Rigidbody.angularVelocity.x / 100f;
				if (motionVectorRenderer)
				{
					Material material = motionVectorRenderer.material;
					float num5 = -0.25f;
					if (num4 < -0.25f || (Seq(num5 = 0.25f) && Seq(num2 = num4) && 0.25f < num4))
					{
						num2 = num5;
					}
					material.SetFloat(Uniforms._MotionAmount, num2);
				}
				return;
			}
			num = acceleration;
		}
		m_Rigidbody.AddRelativeTorque(new Vector3(num, 0f, 0f), ForceMode.Acceleration);
		float num6 = -m_Rigidbody.angularVelocity.x / 100f;
		if (motionVectorRenderer)
		{
			Material material2 = motionVectorRenderer.material;
			float num7 = -0.25f;
			if (num6 < -0.25f || (Seq(num7 = 0.25f) && Seq(num3 = num6) && 0.25f < num6))
			{
				num3 = num7;
			}
			material2.SetFloat(Uniforms._MotionAmount, num3);
		}
	}
}
