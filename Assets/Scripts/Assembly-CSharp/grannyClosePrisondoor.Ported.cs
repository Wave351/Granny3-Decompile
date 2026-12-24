// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class grannyClosePrisondoor
{
	public virtual void Start()
	{

	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (!playerEscaped)
			{
				if (!granny.GetComponent<EnemyAIGranny>().seePlayer && !firstTime)
				{
					GameObject granny2 = granny;
					firstTime = true;
					granny2.GetComponent<EnemyAIGranny>().grannyHearObject = false;
					granny.GetComponent<EnemyAIGranny>().startTimerSearch = true;
					granny.GetComponent<EnemyAIGranny>().timerSearch = 4f;
					noiceObjects.SetActive(false);
					camSound.GetComponent<camLampBlink>().soundOff = true;
					return;
				}
			}
		}
		else if (other.gameObject.tag == "Player")
		{
			granny.GetComponent<EnemyAIGranny>().playerHiding = false;
			playerEscaped = true;
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "granny")
		{
			if (granny.GetComponent<EnemyAIGranny>().seePlayer && doorClosed)
			{
				doorClosed = false;
			}
		}
	}
}
