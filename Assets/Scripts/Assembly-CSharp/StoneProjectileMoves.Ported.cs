// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class StoneProjectileMoves
{
	private void Start()
	{
		Rigidbody rigidbody = GetComponent<Rigidbody>();
		rb = rigidbody;
		Vector3 position = rigidbody.position;
		Rigidbody rb2 = rb;
		previousPosition = position;
		rb2.linearVelocity = transform.forward * speed;
		UnityEngine.Object.Destroy(gameObject, 3f);
	}

	private void FixedUpdate()
	{
		RaycastHit hit = default;
		if (!hasHit)
		{
			Vector3 position = rb.position;
			float num = position.x - previousPosition.x;
			float num2 = position.y - previousPosition.y;
			float num3 = position.z - previousPosition.z;
			float magnitude = new Vector3(num, num2, num3).magnitude;
			if (0f < magnitude)
			{
				if (Physics.SphereCast(previousPosition, castRadius, new Vector3(num, num2, num3).normalized, out hit, magnitude, hitMask, QueryTriggerInteraction.Ignore))
				{
					HitObject(hit.point, hit.normal, hit.collider);
				}
			}
			previousPosition = position;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		Ray ray = default;
		if (!hasHit)
		{
			if (collision.contactCount != 0)
			{
				ContactPoint[] contacts = collision.contacts;
				ray.origin = contacts[0].point;
				ray.direction = contacts[0].normal;
				HitObject(ray.origin, ray.direction, collision.collider);
			}
		}
	}

	private void HitObject(Vector3 hitPoint, Vector3 hitNormal, Collider hitCollider)
	{
		if (!hasHit)
		{
			hasHit = true;
			if (hitPrefab != null)
			{
				UnityEngine.Object.Instantiate(hitPrefab, hitPoint, Quaternion.FromToRotation(Vector3.up, hitNormal));
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public StoneProjectileMoves()
	{
		speed = 50f;
		castRadius = 0.08f;
	}
}
