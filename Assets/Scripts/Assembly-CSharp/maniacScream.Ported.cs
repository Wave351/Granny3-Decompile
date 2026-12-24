// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class maniacScream
{
	public virtual void Start()
	{

	}

	public virtual void Update()
	{

	}

	public virtual void maniacSeePlayer()
	{
		GetComponent<AudioSource>().clip = seePlayerSound;
		GetComponent<AudioSource>().Play();
	}

	public virtual void swordHit()
	{
		AudioSource.PlayClipAtPoint(hitSword, transform.position);
	}

	public virtual void ManiacScream()
	{
		AudioSource.PlayClipAtPoint(scream, transform.position);
	}
}
