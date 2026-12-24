// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class GrannyFootstep
{
	public virtual void Start()
	{

	}

	public virtual void step()
	{
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			return;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			return;
		}
		if (!walkGrus)
		{
			if (!walkWater)
			{
				int n = UnityEngine.Random.Range(0, footstepGranny.Length);
				GetComponent<AudioSource>().PlayOneShot(footstepGranny[n]);
				return;
			}
			if (!walkGrus)
			{
				if (!walkWater)
				{
					return;
				}
				int n2 = UnityEngine.Random.Range(0, footstepGrusGranny.Length);
				GetComponent<AudioSource>().PlayOneShot(footstepWaterGranny[n2]);
				return;
			}
		}
		int n3 = UnityEngine.Random.Range(0, footstepGrusGranny.Length);
		GetComponent<AudioSource>().PlayOneShot(footstepGrusGranny[n3]);
	}
}
