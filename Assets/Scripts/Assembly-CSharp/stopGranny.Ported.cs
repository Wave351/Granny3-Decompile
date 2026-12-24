// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class stopGranny
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (GameObject.Find("PlankaVind") != null)
			{
				planka1.GetComponent<Rigidbody>().isKinematic = false;
				planka1.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			if (GameObject.Find("PlankaVind2") != null)
			{
				planka2.GetComponent<Rigidbody>().isKinematic = false;
				planka2.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			if (GameObject.Find("PlankaVind3") != null)
			{
				planka3.GetComponent<Rigidbody>().isKinematic = false;
				planka3.GetComponent<Collider>().gameObject.tag = "plankawalk";
				GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
