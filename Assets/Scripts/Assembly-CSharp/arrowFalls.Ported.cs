// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class arrowFalls
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "golv")
		{
			if (other.gameObject.tag == "Player")
			{
				yield break;
			}
			if (other.gameObject.tag != "resetfloor")
			{
				yield break;
			}
			ParentObject.transform.position = objectResetPos.position;
			yield break;
		}
		if (audioPlayed)
		{
			yield break;
		}
		GameObject granny = Granny;
		audioPlayed = true;
		granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		if (GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
		else
		{
			if (!GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
				yield break;
			}
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
		}
	}
}
