// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class spiderSoundEffects
{
	public virtual void Start()
	{

	}

	public virtual void spiderSeePlayer()
	{
		AudioSource.PlayClipAtPoint(spiderSee, transform.position);
	}

	public virtual void spiderAttackPlayer()
	{
		AudioSource.PlayClipAtPoint(SpiderAttack, transform.position);
	}

	public virtual void spiderDie()
	{
		AudioSource.PlayClipAtPoint(SpiderDie, transform.position);
	}
}
