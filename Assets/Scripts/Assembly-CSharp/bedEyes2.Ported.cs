// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class bedEyes2
{
	private void OnEnable()
	{
		transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		playerStop = GameObject.Find("BedCam2");
	}

	public virtual void Update()
	{
		if (!granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
		{
			if (granny.GetComponent<EnemyAIGranny>().granpaGetPlayer && lookAtGranpa)
			{
				faceGranpaBed();
			}
		}
		else if (lookAtGranny)
		{
			faceGrannyBed();
			return;
		}
	}

	public virtual void faceGrannyBed()
	{
		transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, granny.position - transform.position, Time.deltaTime * speed, 0f));
	}

	public virtual void faceGranpaBed()
	{
		transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, granpa.position - transform.position, Time.deltaTime * speed, 0f));
	}
}
