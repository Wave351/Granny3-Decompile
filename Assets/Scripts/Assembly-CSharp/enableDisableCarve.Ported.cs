// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using UnityEngine.AI;

public partial class enableDisableCarve
{
	public virtual void Start()
	{
		Innerdoor = GetComponent<NavMeshObstacle>();
	}

	public virtual void Update()
	{
		NavMeshObstacle innerdoor = Innerdoor;
		if (!doorOpenCarve)
		{
			innerdoor.carving = !enabled;
			return;
		}
		innerdoor.carving = enabled;
	}
}
