// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class MoatMonsterControls
{
	private void Start()
	{
		NavMeshAgent navMeshAgent = transform.GetComponent<NavMeshAgent>();
		navComponent = navMeshAgent;
		navMeshAgent.speed = 0f;
		target = nav1;
	}

	public virtual void FixedUpdate()
	{
		if (!GameOverScenePlay)
		{
			if (playerDead)
			{
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
			}
			if (!isDead && huntPlayer && !playerDead)
			{
				if (target)
				{
					distanceTarget = Vector3.Distance(target.position, transform.position);
					if (!havePlayedWakeupSound)
					{
						havePlayedWakeupSound = true;
						wakeUpSound.SetActive(true);
						walkingSound.SetActive(true);
					}
				}
				if (!huntPlayer || playerDead)
				{
					navComponent.speed = 0f;
				}
				else
				{
					NavMeshAgent navComponent2 = navComponent;
					target = playerPos;
					navComponent2.destination = playerPos.position;
					if (distanceTarget < 7f)
					{
						if (!playerDead)
						{
							playerDead = true;
							StartCoroutine(Playercaught());
						}
						transform.LookAt(playerPos);
					}
					else if (!huntingPlayer)
					{
						huntingPlayer = true;
						StartanimationHolder.GetComponent<Animation>().Play("startAnim");
						StartanimationHolder.GetComponent<Animation>()["startAnim"].speed = 1f;
						animationHolder.GetComponent<Animation>()["walk"].speed = 1.5f;
						StartCoroutine(faceMonster());
					}
					gameObject.tag = "monster";
					gameObject.GetComponent<Collider>().enabled = true;
				}
				if (hitByGun)
				{
					if (!animPlayed)
					{
						animPlayed = true;
						animationHolder.GetComponent<Animation>().CrossFade("hit");
						navComponent.speed = 0f;
						getHitSound.SetActive(true);
					}
					float num = Time.deltaTime + hitByGunTimer;
					hitByGunTimer = num;
					if (1.9f < num)
					{
						hitByGun = false;
						animPlayed = false;
						hitByGunTimer = 0f;
						if (!playerDead)
						{
							animationHolder.GetComponent<Animation>().CrossFade("walk");
							animationHolder.GetComponent<Animation>()["walk"].speed = 1.5f;
						}
						navComponent.speed = huntingSpeed;
						return;
					}
				}
			}
			else if (huntingPlayer && !huntPlayer)
			{
				huntingPlayer = false;
				navComponent.speed = 0f;
				animationHolder.GetComponent<Animation>().CrossFade("idle");
				StartanimationHolder.GetComponent<Animation>().Play("startAnim");
				StartanimationHolder.GetComponent<Animation>()["startAnim"].speed = -1f;
				walkingSound.SetActive(false);
				havePlayedWakeupSound = false;
				return;
			}
		}
		else
		{
			navComponent.enabled = false;
		}
	}

	public virtual IEnumerator Playercaught()
	{
		navComponent.speed = 0f;
		granny.GetComponent<EnemyAIGranny>().monsterGetPlayer = true;
		granpa.GetComponent<EnemyAIGrandpa>().monsterGetPlayer = true;
		playerHukaKnapp.GetComponent<playerCrawl>().standUp();
		playerHukaKnappParent.SetActive(false);
		player.GetComponent<playerCaught>().monsterTakePlayer = true;
		animationHolder.GetComponent<Animation>().CrossFade("idle");
		yield return new WaitForSeconds(0.5f);
		animationHolder.GetComponent<Animation>()["attack"].speed = 0.7f;
		animationHolder.GetComponent<Animation>().CrossFade("attack");
		player.GetComponent<FPSControllerNEW>().playerCaught = true;
		player.GetComponent<FPSControllerNEW>().PlayerIsFalling = false;
		player.GetComponent<FPSControllerNEW>().tempGravity = true;
		GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
		GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
		StartCoroutine(monsterHide());
	}

	public virtual IEnumerator faceMonster()
	{
		yield return new WaitForSeconds(1.7f);
		if (!playerDead && huntingPlayer)
		{
			animationHolder.GetComponent<Animation>().CrossFade("walk");
			animationHolder.GetComponent<Animation>()["walk"].speed = 1.5f;
			navComponent.speed = huntingSpeed;
		}
	}

	public virtual IEnumerator monsterHide()
	{
		yield return new WaitForSeconds(1f);
		walkingSound.SetActive(false);
		yield return new WaitForSeconds(4f);
		havePlayedWakeupSound = false;
		StartanimationHolder.GetComponent<Animation>().Play("endAnim");
		navComponent.speed = 0f;
	}
}
