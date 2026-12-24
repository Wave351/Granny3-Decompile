// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class noiceObjectGrannyGranpa
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		Granpa = GameObject.Find("GranpaParent");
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
		Granny = GameObject.Find("GrannyParent");
		GameObject granny = Granny;
		Granpa = GameObject.Find("GranpaParent");
		granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		Granpa.GetComponent<EnemyAIGrandpa>().grannyHearObject = true;
		Granpa.GetComponent<EnemyAIGrandpa>().startTimerSearch = false;
		Granpa.GetComponent<EnemyAIGrandpa>().GrannySearching = false;
		Granpa.GetComponent<EnemyAIGrandpa>().resetSafeTimer = false;
		Granpa.GetComponent<EnemyAIGrandpa>().timerSearch = 0f;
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
			gameObject.GetComponent<BoxCollider>().enabled = false;
			gameObject.GetComponent<Rigidbody>().isKinematic = true;
			StartCoroutine(destroy());
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			gameObject.GetComponent<BoxCollider>().enabled = false;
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
