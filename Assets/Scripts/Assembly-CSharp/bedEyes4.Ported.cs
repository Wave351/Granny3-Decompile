// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class bedEyes4
{
	public virtual void Start()
	{
		transform.localEulerAngles = new Vector3(0f, 90f, 0f);
		GameObject gameObject2 = GameObject.Find("BedCam3_2");
		playerStop = gameObject2;
		MonoBehaviour monoBehaviour = (MonoBehaviour)gameObject2.GetComponent("CameraFollowExample");
		if (monoBehaviour == null)
		{
			playerStopscript = null;
		}
		else
		{
			playerStopscript = monoBehaviour;
		}
	}

	public virtual void Update()
	{
		if (!granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer)
		{
			if (!granny.GetComponent<EnemyAIGranny>().granpaGetPlayer)
			{
				return;
			}
			if (!lookAtGranpa)
			{
				return;
			}
			faceGranpaBed();
		}
		else
		{
			if (!lookAtGranny)
			{
				return;
			}
			faceGrannyBed();
		}
		playerStopscript.enabled = false;
	}

	public virtual void faceGrannyBed()
	{
		Vector3 vector3 = Vector3.RotateTowards(transform.forward, granny.position - transform.position, Time.deltaTime * speed, 0f);
		UnityEngine.Debug.DrawRay(transform.position, vector3, new Color(1f, 0f, 0f, 1f));
		transform.rotation = Quaternion.LookRotation(vector3);
	}

	public virtual void faceGranpaBed()
	{
		Vector3 vector3 = Vector3.RotateTowards(transform.forward, granpa.position - transform.position, Time.deltaTime * speed, 0f);
		UnityEngine.Debug.DrawRay(transform.position, vector3, new Color(1f, 0f, 0f, 1f));
		transform.rotation = Quaternion.LookRotation(vector3);
	}
}
