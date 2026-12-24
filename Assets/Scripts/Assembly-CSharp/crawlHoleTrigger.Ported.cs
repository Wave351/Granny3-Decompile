// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class crawlHoleTrigger
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().playerHiding = true;
			granny.GetComponent<EnemyAIGranny>().seePlayer = false;
			crouchButton.SetActive(false);
			return;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().playerHiding = false;
			crouchButton.SetActive(true);
			return;
		}
	}
}
