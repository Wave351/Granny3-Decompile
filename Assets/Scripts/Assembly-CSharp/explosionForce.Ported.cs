// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using UnityEngine;

public partial class explosionForce
{
	private void Start()
	{
		Vector3 position = transform.position;
		Collider[] collider = Physics.OverlapSphere(position, radius);
		int n = 0;
		int n2 = 0;
		for (; n2 < collider.Length; n2 += 1)
		{
			Rigidbody rigidbody = collider[n].GetComponent<Rigidbody>();
			if (rigidbody != null)
			{
				rigidbody.AddExplosionForce(power, position, radius, 3f);
			}
			n += 1;
		}
	}

	public explosionForce()
	{
		radius = 5f;
		power = 10f;
	}
}
