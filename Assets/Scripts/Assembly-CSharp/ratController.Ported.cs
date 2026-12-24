// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;
using UnityEngine.AI;

public partial class ratController
{
	public virtual void Start()
	{
		ratAnim.Play("Idle");
		agent.speed = 4.5f;
		wanderTimer = (float)UnityEngine.Random.Range(10, 30);
		ratAnim = ratAnim.gameObject.GetComponent<Animator>();
		ratS = false;
		ratR = false;
	}

	private void OnEnable()
	{
		agent = GetComponent<NavMeshAgent>();
		timer = wanderTimer;
		ratAnim.Play("Idle");
		agent.speed = 4.5f;
		wanderTimer = (float)UnityEngine.Random.Range(10, 30);
		ratAnim = ratAnim.gameObject.GetComponent<Animator>();
		ratS = false;
		ratR = false;
	}

	private void Update()
	{
		NavMeshHit value = default;
		if (!wait)
		{
			timer = Time.deltaTime + timer;
			if (!wait)
			{
				if (wanderTimer <= timer)
				{
					float num = wanderRadius;
					NavMesh.SamplePosition(transform.position + UnityEngine.Random.insideUnitSphere * num, out value, num, -1);
					agent.SetDestination(value.position);
					timer = 0f;
					wait = true;
					wanderTimer = (float)UnityEngine.Random.Range(10, 30);
				}
				if (9.9999994e-11f <= (agent.velocity - Vector3.zero).sqrMagnitude)
				{
					if (!ratR)
					{
						ratS = false;
						ratR = true;
						ratRunning();
						return;
					}
				}
				else if (!ratS)
				{
					ratS = true;
					ratR = false;
					ratStopped();
				}
				return;
			}
		}
		Waittimer = Time.deltaTime + Waittimer;
		agent.speed = 0f;
		if (waitingTimer <= Waittimer)
		{
			wait = false;
			Waittimer = 0f;
			agent.speed = 4.5f;
		}
		if (wanderTimer <= timer)
		{
			float num2 = wanderRadius;
			NavMesh.SamplePosition(transform.position + UnityEngine.Random.insideUnitSphere * num2, out value, num2, -1);
			agent.SetDestination(value.position);
			timer = 0f;
			wait = true;
			wanderTimer = (float)UnityEngine.Random.Range(10, 30);
		}
		if (9.9999994e-11f <= (agent.velocity - Vector3.zero).sqrMagnitude)
		{
			if (!ratR)
			{
				ratS = false;
				ratR = true;
				ratRunning();
				return;
			}
		}
		else if (!ratS)
		{
			ratS = true;
			ratR = false;
			ratStopped();
		}
	}

	public virtual void ratStopped()
	{
		agent.speed = 0f;
		ratAnim.Play("Idle");
		timer = 50f;
		boxCol.enabled = true;
	}

	public virtual void ratRunning()
	{
		agent.speed = 4.5f;
		ratAnim.Play("Run");
		boxCol.enabled = false;
	}

	public virtual void getShoot()
	{
		Waittimer = 100f;
		GetComponent<AudioSource>().PlayOneShot(ratNoise);
		wait = false;
		Waittimer = 0f;
		agent.speed = 4.5f;
	}

	public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
	{
		NavMeshHit value = default;
		NavMesh.SamplePosition(origin + UnityEngine.Random.insideUnitSphere * dist, out value, dist, layermask);
		return value.position;
	}
}
