// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class adForceToBody
{
	public virtual void Start()
	{
		GameObject gameObject2 = GameObject.Find("ShotgunParent");
		shotgun = gameObject2;
		if (gameObject2)
		{
			gameObject.GetComponent<Rigidbody>().AddForce(-(shotgun.transform.position - transform.position) * 200f);
		}
	}
}
