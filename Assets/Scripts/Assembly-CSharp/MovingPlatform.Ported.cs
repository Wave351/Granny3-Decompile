// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class MovingPlatform
{
	private void Start()
	{
		Vector3[] points2 = points;
		if (points2.Length != 0)
		{
			float num = points2[0].y;
			float num2 = points2[0].z;
			current_target = new Vector3(points2[0].x, num, num2);
		}
		tolerance = Time.deltaTime * speed;
	}

	private void FixedUpdate()
	{
		Vector3 position = transform.position;
		float num = current_target.x;
		float num2 = current_target.y;
		float num3 = current_target.z;
		if ((position.y - num2) * (position.y - num2) + (position.x - num) * (position.x - num) + (position.z - num3) * (position.z - num3) < 9.9999994e-11f)
		{
			if (automatic)
			{
				if (delay_time < Time.time - delay_start)
				{
					Vector3[] points2 = points;
					int n = point_number + 1;
					point_number = n;
					if (points2.Length <= n)
					{
						point_number = 0;
					}
					bool soundPlaying2 = soundPlaying;
					float num4 = points2[point_number].y;
					float num5 = points2[point_number].z;
					current_target = new Vector3(points2[point_number].x, num4, num5);
					if (!soundPlaying2)
					{
						soundPlaying = true;
						soundHolder.SetActive(true);
					}
				}
			}
			return;
		}
		MovePlatform();
	}

	private void MovePlatform()
	{
		Vector3 position = transform.position;
		float num = current_target.x - position.x;
		float num2 = current_target.y - position.y;
		float num3 = current_target.z - position.z;
		Transform transform2 = transform;
		Vector3 position2 = transform2.position;
		float magnitude = new Vector3(num, num2, num3).magnitude;
		float num4 = speed;
		float deltaTime = Time.deltaTime;
		transform2.position = new Vector3(position2.x + num / magnitude * num4 * deltaTime, position2.y + num2 / magnitude * num4 * deltaTime, position2.z + num3 / magnitude * num4 * deltaTime);
		if (new Vector3(num, num2, num3).magnitude < tolerance)
		{
			transform.position = current_target;
			delay_start = Time.time;
			if (soundPlaying)
			{
				soundPlaying = false;
				soundHolder.SetActive(false);
			}
		}
	}

	private void UpdateTarget()
	{
		if (automatic)
		{
			if (delay_time < Time.time - delay_start)
			{
				Vector3[] points2 = points;
				int n = point_number + 1;
				point_number = n;
				if (points2.Length <= n)
				{
					point_number = 0;
				}
				bool soundPlaying2 = soundPlaying;
				float num = points2[point_number].y;
				float num2 = points2[point_number].z;
				current_target = new Vector3(points2[point_number].x, num, num2);
				if (!soundPlaying2)
				{
					soundPlaying = true;
					soundHolder.SetActive(true);
				}
			}
		}
	}

	private void NextPlatform()
	{
		point_number++;
		if (point_number >= points.Length)
		{
			point_number = 0;
		}
		current_target = points[point_number];
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.transform.name == "Player")
		{
			other.transform.parent = transform;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.transform.name == "Player")
		{
			other.transform.parent = null;
			other.transform.localScale = new Vector3(1.547847f, 1.547846f, 0f);
		}
	}
}
