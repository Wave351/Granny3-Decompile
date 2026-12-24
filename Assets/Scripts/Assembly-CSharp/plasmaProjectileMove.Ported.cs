// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class plasmaProjectileMove
{
	public virtual IEnumerator Start()
	{
		ParticleSystem.MainModule value = default;
		value = default;
		if (muzzlePrefab != null)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(muzzlePrefab, transform.position, Quaternion.identity);
			gameObject2.transform.forward = gameObject.transform.forward;
			ParticleSystem particleSystem = gameObject2.GetComponent<ParticleSystem>();
			if (particleSystem == null)
			{
				particleSystem = gameObject2.transform.GetChild(0).GetComponent<ParticleSystem>();
			}
			value = particleSystem.main;
			UnityEngine.Object.Destroy(gameObject2, value.duration);
		}
		Physics.IgnoreCollision(GetComponent<Collider>(), GetComponent<Collider>(), true);
		yield return new WaitForSeconds(3f);
		value = default;
		UnityEngine.Object.Destroy(gameObject);
	}

	private void FixedUpdate()
	{
		if (speed != 0f)
		{
			Transform transform2 = transform;
			transform2.position = transform2.position + transform.forward * (Time.deltaTime * speed);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		Ray ray = default;
		speed = 0f;
		ContactPoint[] contacts = collision.contacts;
		ray.origin = contacts[0].point;
		ray.direction = contacts[0].normal;
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, ray.direction);
		Vector3 origin = ray.origin;
		if (hitPrefab != null)
		{
			UnityEngine.Object.Instantiate(hitPrefab, origin, quaternion);
		}
		UnityEngine.Object.Destroy(gameObject);
	}
}
