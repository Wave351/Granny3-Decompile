// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;
using static PortHelpers;

public partial class EnemyEyeGranpa
{
	public virtual void Start()
	{
		layerMask = ~layerMask;
		cam = GetComponent<Camera>();
	}

	public virtual void Update()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		RaycastHit hit = default;
		GameObject granpa2 = default;
		EnemyAIGrandpa enemyAIGrandpa = default;
		num = Vector3.Angle(target.position - transform.position, transform.forward);
		num2 = Vector3.Angle(targetR.position - transform.position, transform.forward);
		num3 = Vector3.Angle(targetL.position - transform.position, transform.forward);
		num4 = (target.position - myTransform.position).sqrMagnitude;
		num5 = (targetR.position - myTransform.position).sqrMagnitude;
		num6 = (targetL.position - myTransform.position).sqrMagnitude;
		if (granpa.GetComponent<EnemyAIGrandpa>().getStunned)
		{
			return;
		}
		if (!Physics.Linecast(myTransform.position, target.position, out hit, layerMask))
		{
			goto LAB_102c3b0d;
		}
		if (hit.collider.gameObject.name == target.name)
		{
			if (seeRange <= num4)
			{
				goto LAB_102c3b0d;
			}
			if ((-SeeAngle <= num && num <= SeeAngle) || (-SeeAngle <= num2 && num2 <= SeeAngle) || (-SeeAngle <= num3 && num3 <= SeeAngle))
			{
				if (!notTouchPlayer)
				{
					if (cellardoor.tag != "innerdoorlocked")
					{
						granpa2 = granpa;
						seePlayer = true;
						granpa2.GetComponent<EnemyAIGrandpa>().seePlayer = true;
					}
				}
				goto LAB_102c3b0d;
			}
			if (seePlayerR || seePlayerL)
			{
				goto LAB_102c3b0d;
			}
			enemyAIGrandpa = granpa.GetComponent<EnemyAIGrandpa>();
		}
		else
		{
			seePlayer = false;
			if (seePlayerR || seePlayerL)
			{
				goto LAB_102c3b0d;
			}
			enemyAIGrandpa = granpa.GetComponent<EnemyAIGrandpa>();
		}
		enemyAIGrandpa.seePlayer = false;
	LAB_102c3b0d:;
		if (Physics.Linecast(myTransform.position, targetR.position, out hit, layerMask))
		{
			if (hit.collider.gameObject.name == targetR.name)
			{
				if (num5 < seeRange && ((Seq(seePlayerR = true) && -SeeAngle <= num && num <= SeeAngle) || (-SeeAngle <= num2 && num2 <= SeeAngle) || (-SeeAngle <= num3 && num3 <= SeeAngle)) && !notTouchPlayer)
				{
					if (cellardoor.tag != "innerdoorlocked")
					{
						granpa.GetComponent<EnemyAIGrandpa>().seePlayer = true;
					}
				}
			}
			else
			{
				seePlayerR = false;
				if (!seePlayer && !seePlayerL)
				{
					granpa.GetComponent<EnemyAIGrandpa>().seePlayer = false;
				}
			}
		}
		if (Physics.Linecast(myTransform.position, targetL.position, out hit, layerMask))
		{
			if (hit.collider.gameObject.name == targetL.name)
			{
				if (num6 < seeRange && ((Seq(seePlayerL = true) && -SeeAngle <= num && num <= SeeAngle) || (-SeeAngle <= num2 && num2 <= SeeAngle) || (-SeeAngle <= num3 && num3 <= SeeAngle)) && !notTouchPlayer)
				{
					if (cellardoor.tag != "innerdoorlocked")
					{
						granpa.GetComponent<EnemyAIGrandpa>().seePlayer = true;
						return;
					}
				}
			}
			else
			{
				seePlayerL = false;
				if (!seePlayerR && !seePlayer)
				{
					granpa.GetComponent<EnemyAIGrandpa>().seePlayer = false;
				}
			}
		}
	}

	public virtual void PlayerhideShadow()
	{
		seeRange = 65f;
		SeeAngle = 45f;
	}

	public virtual void PlayerUnhideShadow()
	{
		if (PlayerPrefs.GetInt("DifficultyData") != 0)
		{
			if (PlayerPrefs.GetInt("DifficultyData") != 1)
			{
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					if (PlayerPrefs.GetInt("DifficultyData") != 2)
					{
						if (PlayerPrefs.GetInt("DifficultyData") != 3)
						{
							return;
						}
						seeRange = 700f;
						SeeAngle = 90f;
						return;
					}
				}
			}
		}
		seeRange = 550f;
		SeeAngle = 90f;
	}

	public EnemyEyeGranpa()
	{
		layerMask = 1024;
	}
}
