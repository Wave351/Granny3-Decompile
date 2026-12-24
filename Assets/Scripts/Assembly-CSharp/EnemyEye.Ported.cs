// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using UnityEngine;

public partial class EnemyEye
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
		RaycastHit hit = default;
		GameObject granny2 = default;
		EnemyAIGranny enemyAIGranny = default;
		num = Vector3.Angle(target.position - transform.position, transform.forward);
		num2 = (target.position - myTransform.position).sqrMagnitude;
		num3 = (targetR.position - myTransform.position).sqrMagnitude;
		num4 = (targetL.position - myTransform.position).sqrMagnitude;
		if (granny.GetComponent<EnemyAIGranny>().getStunned)
		{
			return;
		}
		if (!Physics.Linecast(myTransform.position, target.position, out hit, layerMask))
		{
			goto LAB_102c48c7;
		}
		if (hit.collider.gameObject.name == target.name)
		{
			if (seeRange <= num2)
			{
				goto LAB_102c48c7;
			}
			if (-SeeAngle <= num && num <= SeeAngle)
			{
				if (!notTouchPlayer)
				{
					if (cellardoor.tag != "innerdoorlocked")
					{
						granny2 = granny;
						seePlayer = true;
						granny2.GetComponent<EnemyAIGranny>().seePlayer = true;
					}
				}
				goto LAB_102c48c7;
			}
			if (seePlayerR || seePlayerL)
			{
				goto LAB_102c48c7;
			}
			enemyAIGranny = granny.GetComponent<EnemyAIGranny>();
		}
		else
		{
			seePlayer = false;
			if (seePlayerR || seePlayerL)
			{
				goto LAB_102c48c7;
			}
			enemyAIGranny = granny.GetComponent<EnemyAIGranny>();
		}
		enemyAIGranny.seePlayer = false;
	LAB_102c48c7:;
		if (Physics.Linecast(myTransform.position, targetR.position, out hit, layerMask))
		{
			if (hit.collider.gameObject.name == targetR.name)
			{
				if (num3 < seeRange)
				{
					seePlayerR = true;
					if (-SeeAngle <= num && num <= SeeAngle && !notTouchPlayer)
					{
						if (cellardoor.tag != "innerdoorlocked")
						{
							granny.GetComponent<EnemyAIGranny>().seePlayer = true;
						}
					}
				}
			}
			else
			{
				seePlayerR = false;
				if (!seePlayer && !seePlayerL)
				{
					granny.GetComponent<EnemyAIGranny>().seePlayer = false;
				}
			}
		}
		if (Physics.Linecast(myTransform.position, targetL.position, out hit, layerMask))
		{
			if (hit.collider.gameObject.name == targetL.name)
			{
				if (num4 < seeRange)
				{
					seePlayerL = true;
					if (-SeeAngle <= num && num <= SeeAngle && !notTouchPlayer)
					{
						if (cellardoor.tag != "innerdoorlocked")
						{
							granny.GetComponent<EnemyAIGranny>().seePlayer = true;
							return;
						}
					}
				}
			}
			else
			{
				seePlayerL = false;
				if (!seePlayerR && !seePlayer)
				{
					granny.GetComponent<EnemyAIGranny>().seePlayer = false;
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

	public EnemyEye()
	{
		layerMask = 8192;
	}
}
