// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class freezeTrap
{
	private void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		gameController = GameObject.Find("GameController");
		Renderer renderer = GetComponent<Renderer>();
		rend = renderer;
		renderer.material.mainTexture = red;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "golv")
		{
			trapActivated = true;
			rend.material.mainTexture = green;
		}
		else if (other.gameObject.tag == "grus")
		{
			trapActivated = true;
			rend.material.mainTexture = green;
			if (Granny.GetComponent<EnemyAIGranny>().playerGetCaught)
			{
				return;
			}
			if (!trapActivated)
			{
				return;
			}
			if (other.gameObject.tag == "granny")
			{
				gameObject.tag = "Untagged";
				trapActivated = false;
				steam.GetComponent<ParticleSystem>().enableEmission = true;
				rend.material.mainTexture = red;
				GetComponent<AudioSource>().PlayOneShot(freezeSound);
				StartCoroutine(timer());
				return;
			}
			if (other.gameObject.tag == "Player")
			{
				gameObject.tag = "Untagged";
				trapActivated = false;
				gameObject.GetComponent<Rigidbody>().isKinematic = true;
				steam.GetComponent<ParticleSystem>().enableEmission = true;
				rend.material.mainTexture = red;
				GetComponent<AudioSource>().PlayOneShot(freezeSound);
				StartCoroutine(timer());
				gameController.GetComponent<PlayerFreeze>().playerFreezeStuck();
				if (GameObject.Find("TempNavObjects(Clone)"))
				{
					GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
					UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
					return;
				}
				if (GameObject.Find("TempNavObjects(Clone)Old"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					return;
				}
			}
			else
			{
				if (other.gameObject.tag != "Spider")
				{
					return;
				}
				gameObject.tag = "Untagged";
				trapActivated = false;
				gameObject.GetComponent<Rigidbody>().isKinematic = true;
				steam.GetComponent<ParticleSystem>().enableEmission = true;
				rend.material.mainTexture = red;
				GetComponent<AudioSource>().PlayOneShot(freezeSound);
				StartCoroutine(timer());
				if (GameObject.Find("TempNavObjects(Clone)"))
				{
					GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
					UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
					return;
				}
				if (GameObject.Find("TempNavObjects(Clone)Old"))
				{
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					return;
				}
			}
			UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
			return;
		}
		if (Granny.GetComponent<EnemyAIGranny>().playerGetCaught)
		{
			return;
		}
		if (!trapActivated)
		{
			return;
		}
		if (other.gameObject.tag == "granny")
		{
			gameObject.tag = "Untagged";
			trapActivated = false;
			steam.GetComponent<ParticleSystem>().enableEmission = true;
			rend.material.mainTexture = red;
			GetComponent<AudioSource>().PlayOneShot(freezeSound);
			StartCoroutine(timer());
			return;
		}
		if (other.gameObject.tag == "Player")
		{
			gameObject.tag = "Untagged";
			trapActivated = false;
			gameObject.GetComponent<Rigidbody>().isKinematic = true;
			steam.GetComponent<ParticleSystem>().enableEmission = true;
			rend.material.mainTexture = red;
			GetComponent<AudioSource>().PlayOneShot(freezeSound);
			StartCoroutine(timer());
			gameController.GetComponent<PlayerFreeze>().playerFreezeStuck();
			if (GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				return;
			}
			if (GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
				return;
			}
		}
		else
		{
			if (other.gameObject.tag != "Spider")
			{
				return;
			}
			gameObject.tag = "Untagged";
			trapActivated = false;
			gameObject.GetComponent<Rigidbody>().isKinematic = true;
			steam.GetComponent<ParticleSystem>().enableEmission = true;
			rend.material.mainTexture = red;
			GetComponent<AudioSource>().PlayOneShot(freezeSound);
			StartCoroutine(timer());
			if (GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
				return;
			}
			if (GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
				return;
			}
		}
		UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation);
	}

	public virtual IEnumerator timer()
	{
		yield return new WaitForSeconds(3.5f);
		steam.GetComponent<ParticleSystem>().enableEmission = false;
		gameObject.tag = "freezetrap";
	}
}
