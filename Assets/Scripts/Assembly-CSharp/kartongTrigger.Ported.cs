// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class kartongTrigger
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		Transform spawnObject2 = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		float num7 = default;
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
				gameObject.GetComponent<Collider>().enabled = false;
				yield return new WaitForSeconds(5f);
				ParentObject.GetComponent<Collider>().enabled = false;
				ParentObject.GetComponent<Rigidbody>().isKinematic = true;
				extraCollider.SetActive(false);
				ParentObject.transform.name = ParentObject.transform.name + "(Clone)";
				if (other.gameObject.tag == "golvVind")
				{
					GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
				}
			}
			else
			{
				if (GameObject.Find("TempNavObjects(Clone)Old"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					spawnObject2 = spawnObject;
					Vector3 position = transform.position;
					num = position.x;
					num2 = position.y;
					num3 = position.z;
					Quaternion rotation = transform.rotation;
					num4 = rotation.x;
					num5 = rotation.y;
					num6 = rotation.z;
					num7 = rotation.w;
				}
				else
				{
					spawnObject2 = spawnObject;
					Vector3 position2 = transform.position;
					num = position2.x;
					num2 = position2.y;
					num3 = position2.z;
					Quaternion rotation2 = transform.rotation;
					num4 = rotation2.x;
					num5 = rotation2.y;
					num6 = rotation2.z;
					num7 = rotation2.w;
				}
				UnityEngine.Object.Instantiate(spawnObject2, new Vector3(num, num2, num3), new Quaternion(num4, num5, num6, num7));
				gameObject.GetComponent<Collider>().enabled = false;
				yield return new WaitForSeconds(5f);
				ParentObject.GetComponent<Collider>().enabled = false;
				ParentObject.GetComponent<Rigidbody>().isKinematic = true;
				extraCollider.SetActive(false);
				ParentObject.transform.name = ParentObject.transform.name + "(Clone)";
				if (other.gameObject.tag == "golvVind")
				{
					GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
				}
				yield break;
			}
		}
		else if (other.gameObject.tag == "golvVind")
		{
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
		}
	}
}
