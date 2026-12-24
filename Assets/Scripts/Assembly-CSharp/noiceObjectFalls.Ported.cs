// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class noiceObjectFalls
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "golv")
		{
			if (other.gameObject.tag != "grus")
			{
				if (other.gameObject.tag != "balkong")
				{
					yield break;
				}
			}
		}
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		if (GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			gameObject.GetComponent<Rigidbody>().isKinematic = true;
			StartCoroutine(destroy());
		}
		else
		{
			if (GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			}
			else
			{
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			}
			gameObject.GetComponent<Rigidbody>().isKinematic = true;
			StartCoroutine(destroy());
		}
	}

	public virtual IEnumerator destroy()
	{
		yield return new WaitForSeconds(5f);
		UnityEngine.Object.Destroy(gameObject);
	}
}
