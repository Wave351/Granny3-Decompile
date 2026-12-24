// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class bedTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			button.SetActive(true);
			granny.GetComponent<EnemyAIGranny>().playerStandBed = true;
			granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = true;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			button.SetActive(false);
			granny.GetComponent<EnemyAIGranny>().playerStandBed = false;
			granpa.GetComponent<EnemyAIGrandpa>().playerStandBed = false;
		}
	}
}
