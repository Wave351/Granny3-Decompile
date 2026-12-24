// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class HandObjectFalls
{
	public virtual void Start()
	{
		granny = GameObject.Find("GrannyParent");
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
		objectResetPosVallgrav = GameObject.Find("ObjectSpawnpointVallgrav").transform;
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "matta")
		{
			noSound = true;
			yield break;
		}
		if (other.gameObject.tag != "floor")
		{
			if (other.gameObject.tag != "mathiss")
			{
				if (other.gameObject.tag != "tak")
				{
					if (other.gameObject.name != "Water")
					{
						if (other.gameObject.tag == "resetfloor")
						{
							transform.parent.position = objectResetPos.position;
							yield break;
						}
						if (other.gameObject.tag != "vallgrav")
						{
							if (other.gameObject.tag != "soundNoGranny")
							{
								if (other.gameObject.tag != "tak")
								{
									yield break;
								}
							}
							GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
							yield break;
						}
						transform.parent.position = objectResetPosVallgrav.position;
						GetComponent<AudioSource>().PlayOneShot(waterSplash);
						yield break;
					}
					GetComponent<AudioSource>().PlayOneShot(waterSplash);
					noSound = true;
					yield break;
				}
			}
		}
		if (!noSound)
		{
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			if (!noicePlayed)
			{
				GameObject gameObject2 = GameObject.Find("GrannyParent");
				granny = gameObject2;
				gameObject2.GetComponent<EnemyAIGranny>().grannyHearObject = true;
				granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
				granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
				granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
				granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
				if (!GameObject.FindGameObjectWithTag("noiseobject"))
				{
					UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
					yield break;
				}
				GameObject[] gameObject3 = GameObject.FindGameObjectsWithTag("noiseobject");
				int n = 0;
				int n2 = 0;
				for (; n2 < gameObject3.Length; n2 += 1)
				{
					UnityEngine.Object.Destroy(gameObject3[n]);
					n += 1;
				}
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				yield return new WaitForSeconds(0.5f);
			}
		}
	}
}
