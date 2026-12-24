// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class giljotinTrigger
{
	public virtual void Start()
	{

	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "giljotinklinga")
		{
			yield break;
		}
		spak.tag = "Untagged";
		if (coconutInPlace)
		{
			coconut.SetActive(false);
			deladCoconut.SetActive(true);
			keyShow.SetActive(true);
			coconutInPlace = false;
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
		}
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		if (GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, spawnPlace.transform.position, spawnPlace.transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			StartCoroutine(giljoTimer());
		}
		else
		{
			if (GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			}
			else
			{
				UnityEngine.Object.Instantiate(spawnObject, spawnPlace.transform.position, spawnPlace.transform.rotation);
			}
			StartCoroutine(giljoTimer());
		}
	}

	public virtual IEnumerator giljoTimer()
	{
		yield return new WaitForSeconds(1.6f);
		spak.tag = "giljotinspak";
	}
}
