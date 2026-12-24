// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class klockaTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		Transform spawnObject2 = default;
		Transform transform2 = default;
		if (other.gameObject.tag == "Player")
		{
			Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
			Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
			Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
			ljudHolder.GetComponent<klockaRinger>().startKlock = true;
			if (GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				spawnObject2 = spawnObject;
				transform2 = transform;
			}
			else
			{
				if (GameObject.Find("TempNavObjects(Clone)Old"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					return;
				}
				spawnObject2 = spawnObject;
				transform2 = transform;
			}
			UnityEngine.Object.Instantiate(spawnObject2, transform2.position, transform.rotation);
		}
	}
}
