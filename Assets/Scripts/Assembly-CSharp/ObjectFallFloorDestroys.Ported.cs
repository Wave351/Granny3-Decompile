// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class ObjectFallFloorDestroys
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		GameObject granny = default;
		if (other.gameObject.tag != "golv")
		{
			yield break;
		}
		if (touchGround)
		{
			yield break;
		}
		granny = Granny;
		touchGround = true;
		granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
		if (GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			gameObject.GetComponent<Collider>().enabled = false;
			yield return new WaitForSeconds(3f);
			goto state2;
		}
		goto state2_e1;
	state2:;
		ParentObject.GetComponent<Collider>().enabled = false;
		ParentObject.GetComponent<Rigidbody>().isKinematic = true;
		ParentObject.transform.name = ParentObject.transform.name + "(Clone)";
		yield return new WaitForSeconds(10f);
		UnityEngine.Object.Destroy(ParentObject);
		yield break;
	state2_e1:;
		if (GameObject.Find("TempNavObjects(Clone)Old"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
		}
		else
		{
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
		}
		gameObject.GetComponent<Collider>().enabled = false;
		yield return new WaitForSeconds(3f);
		goto state2;
	}
}
