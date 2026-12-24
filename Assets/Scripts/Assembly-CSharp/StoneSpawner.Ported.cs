// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class StoneSpawner
{
	public virtual IEnumerator Start()
	{
		yield return new WaitForSeconds(timerStart);
		spawnStones();
	}

	private void Update()
	{

	}

	private void spawnStones()
	{
		float num = center.x;
		float num2 = center.y;
		float num3 = size.x;
		float num4 = center.z;
		float num5 = UnityEngine.Random.Range(-num3, num3);
		float num6 = size.y;
		float num7 = UnityEngine.Random.Range(-num6, num6);
		float num8 = size.z;
		float num9 = num4 + UnityEngine.Random.Range(-num8, num8);
		UnityEngine.Object.Instantiate(stone, new Vector3(num + num5, num2 + num7, num9), Quaternion.identity);
		StartCoroutine(spawnStonesAgain());
	}

	public virtual IEnumerator spawnStonesAgain()
	{
		yield return new WaitForSeconds(timer);
		spawnStones();
	}
}
