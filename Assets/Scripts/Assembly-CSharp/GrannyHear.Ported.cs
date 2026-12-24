// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class GrannyHear
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !KnarrOK)
		{
			KnarrOK = true;
			GetComponent<AudioSource>().PlayOneShot(PlayerLjud);
			Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
			Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
			Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
			Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
			Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
			if (GameObject.FindGameObjectWithTag("noiseobject"))
			{
				GameObject[] gameObject2 = GameObject.FindGameObjectsWithTag("noiseobject");
				GameObject[] gameObject3 = gameObject2;
				GameObject[] gameObject4 = gameObject2;
				int n = 0;
				int n2 = 0;
				for (; n2 < gameObject2.Length; n2 += 1)
				{
					UnityEngine.Object.Destroy(gameObject4[n]);
					n += 1;
					gameObject2 = gameObject3;
				}
			}
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			StartCoroutine(resetKnarr());
		}
	}

	public virtual IEnumerator resetKnarr()
	{
		yield return new WaitForSeconds(10f);
		KnarrOK = false;
	}
}
