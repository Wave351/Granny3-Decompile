// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class explodeTrigger
{
	public virtual IEnumerator Start()
	{
		gameController = GameObject.Find("GameController");
		Granny = GameObject.Find("GrannyParent");
		Player = GameObject.Find("Player");
		Grandpa = GameObject.Find("GranpaParent");
		yield return new WaitForSeconds(1f);
		grannyHit = true;
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!grannyHit)
		{
			if (!Granny.GetComponent<EnemyAIGranny>().playerGetCaught)
			{
				if (other.gameObject.tag == "granny")
				{
					Granny.GetComponent<EnemyAIGranny>().hitByGun = true;
					Granny.GetComponent<EnemyAIGranny>().playerHaveTeddy = false;
				}
				if (other.gameObject.tag == "Player")
				{
					Player.GetComponent<playerCaught>().playerIsShot = true;
					gameController.GetComponent<playerInBeartrap>().stuckTimer();
				}
				if (other.gameObject.tag == "granpa")
				{
					Grandpa.GetComponent<EnemyAIGrandpa>().hitByGun = true;
				}
			}
		}
	}
}
