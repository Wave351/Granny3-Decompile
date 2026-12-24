// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class AnimationSpeed
{
	public virtual void Start()
	{
		Animation animationTarget2 = animationTarget;
		animationTarget2[animationTarget2.clip.name].speed = speed;
	}

	public AnimationSpeed()
	{
		speed = 1f;
	}
}
