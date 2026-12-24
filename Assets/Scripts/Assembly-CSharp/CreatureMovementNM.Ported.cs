// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.AI;

public partial class CreatureMovementNM
{
	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		smoothTilt = new Quaternion(0f, 0f, 0f, 0f);
	}

	private void Update()
	{
		RaycastHit hit = default;
		if (target != null)
		{
			if (5f <= Vector3.Distance(transform.position, target.position))
			{
				Vector3 up = transform.up;
				if (Physics.Raycast(transform.position, new Vector3(-up.x, (float)(int)(-up.y), -up.z), out hit))
				{
					float deltaTime = Time.deltaTime;
					Quaternion quaternion = Quaternion.Slerp(smoothTilt, Quaternion.FromToRotation(transform.up, hit.normal), deltaTime + deltaTime);
					smoothTilt = quaternion;
					float num = smoothTilt.x;
					float num2 = smoothTilt.y;
					float num3 = smoothTilt.z;
					float num4 = smoothTilt.w;
					Quaternion rotation = transform.rotation;
					transform.rotation = new Quaternion(rotation.w * num + rotation.x * num4 + rotation.z * num2 - rotation.y * num3, num2 * rotation.w + rotation.y * num4 + num3 * rotation.x - rotation.z * num, num3 * rotation.w + rotation.z * num4 + rotation.y * num - num2 * rotation.x, rotation.w * num4 - num * rotation.x - rotation.y * num2 - num3 * rotation.z);
				}
				return;
			}
		}
		int n = UnityEngine.Random.Range(0, targets.Length);
		Transform transform2 = targets[n];
		NavMeshAgent agent2 = agent;
		target = transform2;
		agent2.SetDestination(transform2.position);
		Vector3 up2 = transform.up;
		if (Physics.Raycast(transform.position, new Vector3(-up2.x, (float)(int)(-up2.y), -up2.z), out hit))
		{
			float deltaTime2 = Time.deltaTime;
			Quaternion quaternion2 = Quaternion.Slerp(smoothTilt, Quaternion.FromToRotation(transform.up, hit.normal), deltaTime2 + deltaTime2);
			smoothTilt = quaternion2;
			float num5 = smoothTilt.x;
			float num6 = smoothTilt.y;
			float num7 = smoothTilt.z;
			float num8 = smoothTilt.w;
			Quaternion rotation2 = transform.rotation;
			transform.rotation = new Quaternion(rotation2.w * num5 + rotation2.x * num8 + rotation2.z * num6 - rotation2.y * num7, num6 * rotation2.w + rotation2.y * num8 + num7 * rotation2.x - rotation2.z * num5, num7 * rotation2.w + rotation2.z * num8 + rotation2.y * num5 - num6 * rotation2.x, rotation2.w * num8 - num5 * rotation2.x - rotation2.y * num6 - num7 * rotation2.z);
		}
	}
}
