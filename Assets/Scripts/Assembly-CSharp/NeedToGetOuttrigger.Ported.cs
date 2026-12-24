// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class NeedToGetOuttrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			needToGetOutText.SetActive(true);
			needToGetOutText.GetComponent<TextInactivate>().travelDown = true;
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
