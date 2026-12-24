// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public partial class CrowControl
{
	private void OnEnable()
	{
		if (!crowDead)
		{
			StartCoroutine(CrowFlying());
		}
	}

	public virtual IEnumerator CrowFlying()
	{
		if (!crowDead)
		{
			yield return new WaitForSeconds(3.8f);
			CrowAnimHolder.GetComponent<Animation>().CrossFade("idle");
		}
	}

	private void Update()
	{
		if (!crowDead)
		{
			if (playerNear && !crowGetShot)
			{
				float num = Vector3.Distance(target.position, transform.position);
				distanceTarget = num;
				if (num < 6f)
				{
					transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
				}
			}
			if (playerSteal && !isAttacking)
			{
				isAttacking = true;
				StartCoroutine(crowProtectItem());
			}
		}
	}

	public void CrowShot()
	{
		if (!crowDead && !crowGetShot)
		{
			crowGetShot = true;
			StartCoroutine(AvoidShot());
		}
	}

	public virtual IEnumerator AvoidShot()
	{
		if (!crowDead)
		{
			gameObject.GetComponent<Animation>().Play("FlyShoot");
			CrowAnimHolder.GetComponent<Animation>().CrossFade("fly");
			crowShootLjud.SetActive(true);
			yield return new WaitForSeconds(0.33f);
			CrowAnimHolder.GetComponent<Animation>().CrossFade("idle");
			crowGetShot = false;
			crowShootLjud.SetActive(false);
		}
	}

	public virtual IEnumerator crowProtectItem()
	{
		if (!crowDead)
		{
			CrowAnimHolder.GetComponent<Animation>()["attack"].speed = 3f;
			CrowAnimHolder.GetComponent<Animation>().CrossFade("attack");
			yield return new WaitForSeconds(1.5f);
			CrowAnimHolder.GetComponent<Animation>().CrossFade("idle");
			isAttacking = false;
			playerSteal = false;
		}
	}
}
