// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class tryckplatta
{
	public virtual void Update()
	{
		if (ironKlumpOnPlace)
		{
			slideDoor.GetComponent<doorSlide>().plattaTryck = true;
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ironKlumpOnPlace)
		{
			slideDoor.GetComponent<doorSlide>().plattaTryck = true;
			standOnPlatta.GetComponent<haveObjects>().playerStandOnPlatta = true;
			AudioSource.PlayClipAtPoint(tryckplattaLjud, transform.position);
			soundHolder.GetComponent<doorSlide>().StartSound();
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player" && !ironKlumpOnPlace)
		{
			slideDoor.GetComponent<doorSlide>().plattaTryck = false;
			standOnPlatta.GetComponent<haveObjects>().playerStandOnPlatta = false;
			soundHolder.GetComponent<doorSlide>().StartSound();
		}
	}
}
