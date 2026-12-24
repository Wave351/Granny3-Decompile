// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class destroyBats
{
	public virtual void Start()
	{
		timer = 2f;
	}

	public virtual void Update()
	{
		if (bats.activeSelf)
		{
			timer -= Time.deltaTime;
		}
		if (timer < 0f)
		{
			timer = 2f;
			bats.SetActive(false);
		}
	}
}
