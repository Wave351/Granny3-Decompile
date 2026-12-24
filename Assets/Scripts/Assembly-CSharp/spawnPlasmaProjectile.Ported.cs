// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System.Collections.Generic;
using UnityEngine;

public partial class spawnPlasmaProjectile
{
	private void Start()
	{
		effectToSpawn = vfx[0];
	}

	private void Update()
	{

	}

	public spawnPlasmaProjectile()
	{
		vfx = new System.Collections.Generic.List<GameObject>();
	}
}
