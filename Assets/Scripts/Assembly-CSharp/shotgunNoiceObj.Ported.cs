// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class shotgunNoiceObj
{
	public virtual void Start()
	{
		granny = GameObject.Find("GrannyParent");
		granpa = GameObject.Find("GranpaParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "floor")
		{
			if (other.gameObject.tag != "grus")
			{
				yield break;
			}
		}
		if (!noicePlayed)
		{
			GameObject granny2 = granny;
			noicePlayed = true;
			granny2.GetComponent<EnemyAIGranny>().grannyHearObject = true;
			granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
			granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
			granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
			granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
			granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = true;
			granpa.GetComponent<EnemyAIGrandpa>().startTimerSearch = false;
			granpa.GetComponent<EnemyAIGrandpa>().GrannySearching = false;
			granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
			granpa.GetComponent<EnemyAIGrandpa>().timerSearch = 0f;
			if (GameObject.FindGameObjectWithTag("noiseobject"))
			{
				GameObject[] gameObject2 = GameObject.FindGameObjectsWithTag("noiseobject");
				int n = 0;
				int n2 = 0;
				for (; n2 < gameObject2.Length; n2 += 1)
				{
					UnityEngine.Object.Destroy(gameObject2[n]);
					n += 1;
				}
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				yield return new WaitForSeconds(0.5f);
			}
			else
			{
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			}
		}
	}
}
