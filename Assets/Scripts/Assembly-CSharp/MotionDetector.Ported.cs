// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class MotionDetector
{
	private void Start()
	{

	}

	private void Update()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !detectingPlayer)
		{
			detectingPlayer = true;
			StartCoroutine(LampBlink());
			UnityEngine.Object.Instantiate(NoiceObject, NoiceSP.transform.position, NoiceSP.transform.rotation);
		}
	}

	public virtual IEnumerator LampBlink()
	{
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		GetComponent<AudioSource>().PlayOneShot(alarmLjud);
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		GetComponent<AudioSource>().PlayOneShot(alarmLjud);
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		GetComponent<AudioSource>().PlayOneShot(alarmLjud);
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		GetComponent<AudioSource>().PlayOneShot(alarmLjud);
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		GetComponent<AudioSource>().PlayOneShot(alarmLjud);
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 0f, 0f, 1f));
		yield return new WaitForSeconds(0.5f);
		Lamp.GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1f));
		detectingPlayer = false;
	}
}
