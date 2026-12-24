// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class spiderControll
{
	public virtual void Start()
	{
		Animator animator = spider2AnimHolder.gameObject.GetComponent<Animator>();
		spider2AnimHolder = animator;
		animator.Play("idle");
	}

	public virtual void Update()
	{
		Vector3 position = default;
		Vector3 position2 = default;
		GameObject soundEffectHolder2 = default;
		Vector3 position3 = default;
		Vector3 position4 = default;
		Vector3 position5 = default;
		Vector3 position6 = default;
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		if (!spiderDead)
		{
			if (!spiderResetNow)
			{
				if (huntPlayer && !playerCaught)
				{
					spiderInNest = false;
					transform.Translate(Vector3.forward * Time.deltaTime * spiderSpeed);
					position = PlayerPos.position;
					position2 = transform.position;
					transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(position.x - position2.x, 0f, position.z - position2.z)), Time.deltaTime * damping);
					foodCollider.SetActive(false);
					playerCollider.SetActive(true);
					running();
					if (!soundSeePlayed)
					{
						soundEffectHolder2 = soundEffectHolder;
						soundSeePlayed = true;
						soundEffectHolder2.GetComponent<spiderSoundEffects>().spiderSeePlayer();
					}
				}
				if (foodTime)
				{
					spiderInNest = false;
					transform.Translate(Vector3.forward * Time.deltaTime * 10f);
					transform.LookAt(FoodPlate);
					foodCollider.SetActive(true);
					playerCollider.SetActive(false);
					running();
				}
				if (spiderResetNow)
				{
					goto LAB_102d59cf;
				}
			}
			else
			{
				goto LAB_102d59cf;
			}
			goto LAB_102d59cf_e1;
		LAB_102d59cf:;
			if (!spiderStartEat && !huntPlayer)
			{
				transform.Translate(Vector3.forward * spiderSpeed * Time.deltaTime);
				position3 = spiderNotHuntPosition.position;
				position4 = transform.position;
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(position3.x - position4.x, 0f, position3.z - position4.z)), Time.deltaTime * damping);
				foodCollider.SetActive(true);
				playerCollider.SetActive(false);
				running();
			}
		LAB_102d59cf_e1:;
			if (spiderRunToNest && !spiderStartEat && !huntPlayer)
			{
				transform.Translate(Vector3.forward * Time.deltaTime * spiderSpeed);
				position5 = spiderNestPosition.position;
				position6 = transform.position;
				transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(position5.x - position6.x, 0f, position5.z - position6.z)), Time.deltaTime * damping);
				foodCollider.SetActive(true);
				playerCollider.SetActive(false);
				running();
			}
			if (!spiderDead)
			{
				if (spiderStartEat)
				{
					num = Time.deltaTime + spiderEatTimer;
					spiderEatTimer = num;
					if (10f <= num)
					{
						spiderStartEat = false;
						spiderTrigger2.SetActive(true);
						meatOnPlate.SetActive(false);
						spiderRunToNest = true;
					}
				}
				if (spiderBackoff)
				{
					num2 = Time.deltaTime + beforeBackToNestTimer;
					beforeBackToNestTimer = num2;
					if (7f <= num2)
					{
						spiderRunToNest = true;
						spiderBackoff = false;
						beforeBackToNestTimer = 0f;
					}
				}
				return;
			}
		}
		num3 = spiderDeadTimer - Time.deltaTime;
		spiderDeadTimer = num3;
		if (num3 <= 0f)
		{
			inactivateSpider.SetActive(false);
			inactivateSpiderTrigger.SetActive(false);
		}
		if (spiderStartEat)
		{
			num4 = Time.deltaTime + spiderEatTimer;
			spiderEatTimer = num4;
			if (10f <= num4)
			{
				spiderStartEat = false;
				spiderTrigger2.SetActive(true);
				meatOnPlate.SetActive(false);
				spiderRunToNest = true;
			}
		}
		if (spiderBackoff)
		{
			num5 = Time.deltaTime + beforeBackToNestTimer;
			beforeBackToNestTimer = num5;
			if (7f <= num5)
			{
				spiderRunToNest = true;
				spiderBackoff = false;
				beforeBackToNestTimer = 0f;
			}
		}
	}

	public virtual void running()
	{
		if (!spiderDead)
		{
			if (spider2AnimHolder == null)
			{
				throw new System.NullReferenceException();
				return;
			}
			spider2AnimHolder.Play("Walk");
		}
	}

	public virtual void attack()
	{
		if (!spiderDead)
		{
			spider2AnimHolder.Play("attack");
			playerDead();
		}
	}

	public virtual void idle()
	{
		if (!spiderDead)
		{
			if (spider2AnimHolder == null)
			{
				throw new System.NullReferenceException();
				return;
			}
			spider2AnimHolder.Play("idle");
		}
	}

	public virtual void playerDead()
	{
		if (!spiderDead && !SpiderBitePlayer)
		{
			foodCollider.SetActive(false);
			GameObject granny = Granny;
			SpiderBitePlayer = true;
			granny.GetComponent<EnemyAIGranny>().playerGetCaught = true;
			huntPlayer = false;
			spider2AnimHolder.Play("attack");
			playerHukaKnapp.GetComponent<playerCrawl>().standUp();
			playerHukaKnappParent.SetActive(false);
			if (!soundAttackPlayed)
			{
				GameObject soundEffectHolder2 = soundEffectHolder;
				soundAttackPlayed = true;
				soundEffectHolder2.GetComponent<spiderSoundEffects>().spiderAttackPlayer();
			}
			StartCoroutine(spiderToStartPos());
		}
	}

	public virtual IEnumerator spiderToStartPos()
	{
		if (!spiderDead)
		{
			yield return new WaitForSeconds(1f);
			spiderParent.transform.position = spiderPlayerPosition.position;
			spiderParent.transform.rotation = spiderPlayerPosition.rotation;
			yield return new WaitForSeconds(7f);
			spiderParent.transform.position = spiderStartPosition.position;
			spiderParent.transform.rotation = spiderStartPosition.rotation;
			spiderInNest = true;
			SpiderBitePlayer = false;
			soundSeePlayed = false;
			soundAttackPlayed = false;
			spiderTrigger2.SetActive(false);
			inactivateSpiderTrigger.SetActive(true);
			spider2AnimHolder.Play("idle");
		}
	}

	public virtual void grannyCaughtPlayer()
	{
		if (!spiderDead)
		{
			playerCaught = true;
			spider2AnimHolder.Play("idle");
			GameObject spiderTrigger22 = spiderTrigger2;
			spiderInNest = true;
			SpiderBitePlayer = false;
			soundSeePlayed = false;
			soundAttackPlayed = false;
			spiderTrigger22.SetActive(false);
			inactivateSpiderTrigger.SetActive(true);
		}
	}

	public virtual void grannyCaughtPlayerReset()
	{
		spiderParent.transform.position = spiderStartPosition.position;
		spiderParent.transform.rotation = spiderStartPosition.rotation;
		playerCaught = false;
		huntPlayer = false;
		spider2AnimHolder.Play("idle");
	}

	public virtual void spiderIsDead()
	{
		spiderDead = true;
		spider2AnimHolder.Play("die");
		GameObject foodCollider2 = foodCollider;
		SpiderBitePlayer = false;
		soundSeePlayed = false;
		soundAttackPlayed = false;
		foodCollider2.SetActive(false);
		playerCollider.SetActive(false);
		spiderTrigger2.SetActive(false);
		leavetrigger.SetActive(false);
		soundEffectHolder.GetComponent<spiderSoundEffects>().spiderDie();
	}

	public spiderControll()
	{
		spiderDeadTimer = 8f;
		spiderInNest = true;
	}
}
