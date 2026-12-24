// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class NoiceObjectGranpa
{
	public virtual void Start()
	{
		Granpa = GameObject.Find("GranpaParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "golv")
		{
			Granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = true;
			Granpa.GetComponent<EnemyAIGrandpa>().startTimerSearch = false;
			Granpa.GetComponent<EnemyAIGrandpa>().GrannySearching = false;
			Granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
			Granpa.GetComponent<EnemyAIGrandpa>().timerSearch = 0f;
			if (!GameObject.Find("TempNavObjectsGranpa(Clone)"))
			{
				if (GameObject.Find("TempNavObjectsGranpa(Clone)Old"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
				}
				else
				{
					UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				}
				StartCoroutine(destroy());
				yield break;
			}
			GameObject.Find("TempNavObjectsGranpa(Clone)").transform.name = "TempNavObjectsGranpa(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjectsGranpa(Clone)Old"));
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
