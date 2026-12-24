// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class CreatureMovement
{
	private void Awake()
	{
		myTransform = transform;
		rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		target = GameObject.FindGameObjectWithTag("Player").transform;
		maxDistance = 2;
		aggroDistance = 10;
	}

	private void Update()
	{
		float num = default;
		Vector3 position = target.position;
		Vector3 position2 = rb.position;
		float num2 = position.z - position2.z;
		dir = new Vector3(position.x - position2.x, position.y - position2.y, num2);
		float num3 = dir.x;
		float num4 = dir.y;
		float num5 = Mathf.Sqrt((float)(double)(num4 * num4 + num3 * num3 + num2 * num2));
		if (1e-05f < num5)
		{
			float num6 = dir.y;
			num = dir.z / num5;
			dir.x /= num5;
			dir.y = num6 / num5;
		}
		else
		{
			num = 0f;
			dir.x = 0f;
			dir.y = 0f;
		}
		dir.z = num;
		transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * (float)rotationSpeed);
		if (Vector3.Distance(target.position, myTransform.position) < (float)aggroDistance)
		{
			if ((float)maxDistance < Vector3.Distance(target.position, myTransform.position))
			{
				rb.MovePosition(transform.position + transform.forward * (float)moveSpeed * Time.deltaTime);
			}
		}
	}

	private void FixedUpdate()
	{
		rb.AddForce(dir * (float)rotationSpeed);
	}
}
