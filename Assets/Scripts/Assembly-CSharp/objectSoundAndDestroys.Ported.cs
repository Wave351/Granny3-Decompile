// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class objectSoundAndDestroys
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "golv")
		{
			Granny.GetComponent<EnemyAIGranny>().grannyHearObject = true;
			Granny.GetComponent<EnemyAIGranny>().startTimerSearch = false;
			Granny.GetComponent<EnemyAIGranny>().GrannySearching = false;
			Granny.GetComponent<EnemyAIGranny>().resetSafeTimer = false;
			Granny.GetComponent<EnemyAIGranny>().timerSearch = 0f;
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			if (GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				yield return new WaitForSeconds(0.5f);
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
				StartCoroutine(HaveMakedSound());
				yield return new WaitForSeconds(10f);
				UnityEngine.Object.Destroy(ParentObject);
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
				StartCoroutine(HaveMakedSound());
				yield return new WaitForSeconds(10f);
				UnityEngine.Object.Destroy(ParentObject);
			}
		}
		else if (other.gameObject.tag == "Player" && haveMakedSound)
		{
			Physics.IgnoreCollision(ParentObject.GetComponent<Collider>(), other.GetComponent<CharacterController>(), true);
		}
	}

	public virtual IEnumerator HaveMakedSound()
	{
		yield return new WaitForSeconds(2f);
		haveMakedSound = true;
	}
}
