// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class objectsFallFloorTavla
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag != "golv")
		{
			yield break;
		}
		int n = UnityEngine.Random.Range(0, ObjectLjud.Length);
		Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
		Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
		Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
		Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
		Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
		GetComponent<AudioSource>().PlayOneShot(ObjectLjud[n]);
		if (GameObject.Find("TempNavObjects(Clone)"))
		{
			GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
			Vector3 position = transform.position;
			UnityEngine.Object.Instantiate(spawnObject, new Vector3(position.x, (int)position.y, position.z), transform.rotation);
			yield return new WaitForSeconds(0.5f);
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			yield return new WaitForSeconds(6f);
			ParentObject.GetComponent<Collider>().enabled = false;
			ParentObject.GetComponent<Rigidbody>().isKinematic = true;
			nameIt();
		}
		else if (!GameObject.Find("TempNavObjects(Clone)Old"))
		{
			Vector3 position2 = transform.position;
			UnityEngine.Object.Instantiate(spawnObject, new Vector3(position2.x, (int)position2.y, position2.z), transform.rotation);
			yield return new WaitForSeconds(6f);
			ParentObject.GetComponent<Collider>().enabled = false;
			ParentObject.GetComponent<Rigidbody>().isKinematic = true;
			nameIt();
		}
		else
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			yield return new WaitForSeconds(6f);
			ParentObject.GetComponent<Collider>().enabled = false;
			ParentObject.GetComponent<Rigidbody>().isKinematic = true;
			nameIt();
		}
	}

	public virtual void nameIt()
	{
		if (!notMore)
		{
			notMore = true;
			ParentObject.transform.name = ParentObject.transform.name + "(Clone)";
		}
	}
}
