// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.FirstPerson;
using com.ootii.Actors.BoneControllers;

public partial class EnemyAIGranny
{
	public virtual void Start()
	{
		LookAtMotor lookAtMotor = boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		lookAtMotor._TargetTransform = playerPos;
		lookAtMotor.IsEnabled = false;
		float num = number;
		target = nav7;
		hitByGun = false;
		getStunned = false;
		GrannyGonnaSmack = false;
		waypointStop = true;
		if (num == 1f || num == 2f)
		{
			target = GameObject.Find("grannyNav1").transform;
		}
		if (number == 3f || number == 4f)
		{
			target = GameObject.Find("grannyNav2").transform;
		}
		if (number == 5f || number == 6f)
		{
			target = GameObject.Find("grannyNav3").transform;
		}
		if (number == 7f || number == 8f)
		{
			target = GameObject.Find("grannyNav4").transform;
		}
		if (number == 9f || number == 10f)
		{
			target = GameObject.Find("grannyNav5").transform;
		}
		if (number == 11f || number == 12f)
		{
			target = GameObject.Find("grannyNav6").transform;
		}
		if (number == 13f || number == 14f)
		{
			target = GameObject.Find("grannyNav7").transform;
		}
		if (number == 15f || number == 16f)
		{
			target = GameObject.Find("grannyNav8").transform;
		}
		if (number == 17f || number == 18f)
		{
			target = GameObject.Find("grannyNav9").transform;
		}
		if (number == 19f || number == 20f)
		{
			target = GameObject.Find("grannyNav10").transform;
		}
		if (number == 21f || number == 22f)
		{
			target = GameObject.Find("grannyNav11").transform;
		}
		if (number == 23f || number == 24f)
		{
			target = GameObject.Find("grannyNav12").transform;
		}
		if (number == 25f || number == 26f)
		{
			target = GameObject.Find("grannyNav13").transform;
		}
		if (number == 27f || number == 28f)
		{
			target = GameObject.Find("grannyNav14").transform;
		}
		if (number == 29f || number == 30f)
		{
			target = GameObject.Find("grannyNav15").transform;
		}
		if (number == 31f || number == 32f)
		{
			target = GameObject.Find("grannyNav16").transform;
		}
		NavMeshAgent navMeshAgent = transform.GetComponent<NavMeshAgent>();
		if (navMeshAgent == null)
		{
			navComponent = null;
		}
		else
		{
			navComponent = navMeshAgent;
		}
		player = GameObject.Find("Player").transform;
		playerPos = GameObject.Find("Main Camera").transform;
		nav1 = GameObject.Find("grannyNav1").transform;
		nav2 = GameObject.Find("grannyNav2").transform;
		nav3 = GameObject.Find("grannyNav3").transform;
		nav4 = GameObject.Find("grannyNav4").transform;
		nav5 = GameObject.Find("grannyNav5").transform;
		nav6 = GameObject.Find("grannyNav6").transform;
		nav7 = GameObject.Find("grannyNav7").transform;
		nav8 = GameObject.Find("grannyNav8").transform;
		nav9 = GameObject.Find("grannyNav9").transform;
		nav10 = GameObject.Find("grannyNav10").transform;
		nav11 = GameObject.Find("grannyNav11").transform;
		nav12 = GameObject.Find("grannyNav12").transform;
		nav13 = GameObject.Find("grannyNav13").transform;
		nav14 = GameObject.Find("grannyNav14").transform;
		nav15 = GameObject.Find("grannyNav15").transform;
		nav16 = GameObject.Find("grannyNav16").transform;
		navComponent.speed = walkSpeed;
		walkAnimSpeed = navComponent.speed * 0.5f;
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			grannysFollowSpeed = 2.5f;
			grannysAnimFollowSpeed = 1.25f;
			howLongFollow = 6f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 1)
		{
			grannysFollowSpeed = 3.8f;
			grannysAnimFollowSpeed = 1.9f;
			howLongFollow = 8f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 2)
		{
			grannysFollowSpeed = 5f;
			grannysAnimFollowSpeed = 2.5f;
			howLongFollow = 10f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 3)
		{
			grannysFollowSpeed = 8.5f;
			grannysAnimFollowSpeed = 4.25f;
			howLongFollow = 12f;
		}
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			navComponent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			grannysFollowSpeed = 4f;
			grannysAnimFollowSpeed = 2f;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
		{
			navComponent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			grannysFollowSpeed = 4f;
			grannysAnimFollowSpeed = 2f;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			navComponent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
		}
	}

	private void OnEnable()
	{
		target = nav1;
		newNav();
	}

	public virtual void FixedUpdate()
	{
		float num = default;
		GameObject grannyHuntMusicHolderNightmare = default;
		GameObject teddyMusicHolder2 = default;
		GameObject grannyHuntMusicHolderNightmare2 = default;
		float num2 = default;
		bool flag = default;
		NavMeshAgent navComponent2 = default;
		Vector3 velocity = default;
		float num3 = default;
		float num4 = default;
		float num5 = default;
		Animation animation = default;
		string text = default;
		Vector3 velocity2 = default;
		float num6 = default;
		float num7 = default;
		Vector3 zero = default;
		float num8 = default;
		NavMeshAgent navComponent3 = default;
		float num9 = default;
		GameObject grannyHuntMusicHolderNightmare3 = default;
		float num10 = default;
		GameObject grannyHuntMusicHolderNightmare4 = default;
		float num11 = default;
		Animation animation2 = default;
		string text2 = default;
		RaycastHit hit = default;
		Animation animation3 = default;
		string text3 = default;
		AnimationState item = default;
		float num12 = default;
		Animation animation4 = default;
		string text4 = default;
		Animation animation5 = default;
		string text5 = default;
		AnimationState item2 = default;
		float num13 = default;
		Animation animation6 = default;
		string text6 = default;
		Animation animation7 = default;
		string text7 = default;
		GameObject animationHolder2 = default;
		AnimationState item3 = default;
		float num14 = default;
		GameObject animationHolder3 = default;
		Animation animation8 = default;
		string text8 = default;
		GameObject animationHolder4 = default;
		GameObject animationHolder5 = default;
		Animation animation9 = default;
		string text9 = default;
		float num15 = default;
		Transform transform2 = default;
		Transform transform3 = default;
		Transform transform4 = default;
		GameObject grannyHuntMusicHolderNightmare5 = default;
		GameObject grannyHuntMusicHolderNightmare6 = default;
		if (playerGetCaught)
		{
			transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
		}
		if (granpaGetPlayer || monsterGetPlayer || slendrinaGetPlayer)
		{
			navComponent.speed = 0f;
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			attackingPlayer = false;
			huntPlayer = false;
			grannyIsFollow = false;
			beforeHitTimer = 0f;
		}
		if (PlayerPrefs.GetInt("DifficultyData") != 4)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				if (!playerHaveTeddy || hitByGun || getStunned)
				{
					if (grannyEyeColorTimerOn)
					{
						num = Time.deltaTime + grannyEyeColorTimer;
						grannyEyeColorTimer = num;
						if (7f < num)
						{
							grannyEyeColorTimerOn = false;
							grannyEyeColorTimer = 0f;
							grannyEyeColor.GetComponent<Renderer>().material.color = new Color(0.8018868f, 0.8018868f, 0.8018868f, 1f);
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
							if (!grannyIsFollow)
							{
								if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
								{
									if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
									{
										GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
										grannyHuntMusicHolderNightmare = GrannyHuntMusicHolderNightmare;
										goto LAB_102b8a47;
									}
								}
								else
								{
									if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
									{
										GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
										grannyHuntMusicHolderNightmare = GrannyHuntMusicHolder;
										goto LAB_102b8a47;
									}
									goto LAB_102b8a47_e8;
								}
								goto LAB_102b8a47_e9;
							LAB_102b8a47:;
								grannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
							LAB_102b8a47_e8:;
							LAB_102b8a47_e9:;
							}
						}
					}
				}
				else
				{
					grannyEyeColor.GetComponent<Renderer>().material.color = new Color(0.745283f, 0f, 0f, 1f);
					grannyEyeColorTimerOn = true;
					teddyMusicHolder2 = teddyMusicHolder;
					grannyEyeColorTimer = 0f;
					teddyMusicHolder2.GetComponent<fadeUpDownTeddyMusic>().startFade = true;
					if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
						{
							GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = true;
							grannyHuntMusicHolderNightmare2 = GrannyHuntMusicHolderNightmare;
							goto LAB_102b86ee;
						}
					}
					else
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
						{
							GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = true;
							grannyHuntMusicHolderNightmare2 = GrannyHuntMusicHolder;
							goto LAB_102b86ee;
						}
						goto LAB_102b86ee_e6;
					}
					goto LAB_102b86ee_e7;
				LAB_102b86ee:;
					grannyHuntMusicHolderNightmare2.GetComponent<fadeUpDownGrannyHunt>().startFade = true;
				LAB_102b86ee_e6:;
				LAB_102b86ee_e7:;
				}
			}
		}
		if (!hitByGun && !getStunned)
		{
			if (target)
			{
				distanceWaypoint = Vector3.Distance(target.position, transform.position);
			}
			distance = Vector3.Distance(playerPos.position, grannyEye.transform.position);
		}
		if (target == null)
		{
			target = nav1;
		}
		if (!playerGetCaught && !PlayerEscaped && !PlayerDead && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !getStunned)
		{
			if (!hitByGun)
			{
				if (target == null)
				{
					target = nav1;
				}
			}
			if (!grannyIsFollow && !grannyLookUnderBed && !playerGetCaught && !hitByGun && !getStunned)
			{
				num2 = Time.deltaTime + safeTimer;
				safeTimer = num2;
				if (!GrannyMoving)
				{
					flag = num2 < 40f;
				}
				else
				{
					flag = num2 < 80f;
				}
				if (!flag)
				{
					safeTimer = 0f;
					if (!grannyIsFollow)
					{
						grannyHearPlayer = false;
						grannyHearObject = false;
						target = nav1;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						number = (float)UnityEngine.Random.Range(1, 33);
						newNav();
					}
				}
			}
			if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
			{
				if (!grannyLookUnderBed && !playerGetCaught && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !hitByGun && !getStunned)
				{
					GrannyMoving = true;
					if (!startWalk)
					{
						if (!grannyIsFollow)
						{
							if (!grannySeeDoor && !grannySeeLockedDoor && !droppingBeartrap && stopWalk)
							{
								stopWalk = false;
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
								animationHolder.GetComponent<Animation>()["Walk"].speed = walkAnimSpeed;
								navComponent.speed = walkSpeed;
							}
						}
						else if (seePlayer && stopWalk)
						{
							stopWalk = false;
							animationHolder.GetComponent<Animation>().CrossFade("Walk");
							animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
							navComponent.stoppingDistance = 2f;
						}
					}
				}
				safeTimerStandStill = 0f;
			}
			else if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
			{
				if (!hitByGun && !getStunned && !grannyLookUnderBed)
				{
					startWalk = false;
					GrannyMoving = false;
					if (!stopWalk)
					{
						stopWalk = true;
						if (!attackingPlayer && !GrannySearch && !huntPlayer)
						{
							navComponent2 = navComponent;
							if (!grannyHearPlayer)
							{
								if (grannyHearObject)
								{
									velocity = navComponent2.velocity;
									num3 = velocity.x;
									num4 = velocity.y;
									num5 = velocity.z;
									goto LAB_102b9083;
								}
								if (9.9999994e-11f <= (navComponent2.velocity - Vector3.zero).sqrMagnitude)
								{
									goto LAB_102b9117;
								}
								animation = animationHolder.GetComponent<Animation>();
								text = "idle";
							}
							else
							{
								velocity2 = navComponent2.velocity;
								num3 = velocity2.x;
								num4 = velocity2.y;
								num5 = velocity2.z;
								goto LAB_102b9083;
							}
							goto LAB_102b9083_e10;
						LAB_102b9083:;
							num6 = num3;
							num7 = num4;
							zero = Vector3.zero;
							if (9.9999994e-11f <= (num7 - zero.y) * (num7 - zero.y) + (num6 - zero.x) * (num6 - zero.x) + (num5 - zero.z) * (num5 - zero.z))
							{
								goto LAB_102b9117;
							}
							animation = animationHolder.GetComponent<Animation>();
							text = "Look";
						LAB_102b9083_e10:;
							animation.CrossFade(text);
						}
					}
				}
			LAB_102b9117:;
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
					{
						num8 = Time.deltaTime + safeTimerStandStill;
						safeTimerStandStill = num8;
						if (40f < num8)
						{
							safeTimerStandStill = 0f;
							number = (float)UnityEngine.Random.Range(1, 33);
							newNav();
						}
					}
				}
			}
			if (target)
			{
				if (target == player)
				{
					if (!playerHukaKnapp.GetComponent<playerCrawl>().PlayerHukarSig || playerHiding)
					{
						goto LAB_102b94d1;
					}
					navComponent3 = navComponent;
					num9 = 1.2f;
					goto LAB_102b94bc;
				}
				else
				{
					goto LAB_102b94d1;
				}
			LAB_102b94d1:;
				if (target == player)
				{
					if (!playerHukaKnapp.GetComponent<playerCrawl>().PlayerHukarSig || !playerHiding)
					{
						goto LAB_102b9589;
					}
					navComponent3 = navComponent;
					num9 = 1f;
					goto LAB_102b94bc;
				}
			LAB_102b9589:;
				if (target == player)
				{
					if (!playerHukaKnapp.GetComponent<playerCrawl>().PlayerHukarSig && playerHiding)
					{
						navComponent3 = navComponent;
						num9 = 1f;
						goto LAB_102b94bc;
					}
				}
				navComponent.stoppingDistance = 1.5f;
				attackDistance = 3.5f;
				goto LAB_102b94bc_e11;
			LAB_102b94bc:;
				navComponent3.stoppingDistance = num9;
				attackDistance = 4f;
			LAB_102b94bc_e11:;
				navComponent.destination = target.position;
				if (grannyLookUnderBed || hitByGun || getStunned)
				{
					goto LAB_102b9a2a;
				}
				navComponent.destination = target.position;
				if (seePlayer || grannyIsFollow || GrannySearching || navComponent.pathPending)
				{
					goto LAB_102b9a2a;
				}
				if (navComponent.stoppingDistance < navComponent.remainingDistance)
				{
					goto LAB_102b9a2a;
				}
				if (navComponent.hasPath)
				{
					if (navComponent.velocity.sqrMagnitude != 0f)
					{
						goto LAB_102b9a2a;
					}
				}
				if (target == nav1)
				{
					if (PlayerPrefs.GetInt("DifficultyData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
					{
						grannyHearObject = false;
						number = (float)UnityEngine.Random.Range(3, 33);
						if (grannyHearPlayer)
						{
							if (grannyHearObject)
							{
								goto LAB_102b9a2a;
							}
							newNav();
							goto LAB_102b9a2a;
						}
					}
					else
					{
						grannyHearObject = false;
						number = (float)UnityEngine.Random.Range(3, 33);
						if (grannyHearPlayer)
						{
							if (grannyHearObject)
							{
								goto LAB_102b9a2a;
							}
						}
					}
					newNav();
					goto LAB_102b9a2a;
				}
				if (target == nav7)
				{
					grannyHearObject = false;
					number = (float)UnityEngine.Random.Range(15, 33);
					if (grannyHearPlayer)
					{
						if (grannyHearObject)
						{
							goto LAB_102b9a2a;
						}
						newNav();
						goto LAB_102b9a2a;
					}
					newNav();
					goto LAB_102b9a2a;
				}
				if (!waypointStart)
				{
					goto LAB_102b9a2a;
				}
				if (!waypointStop)
				{
					navComponent.stoppingDistance = 2f;
					waypointStop = true;
					waypointStart = false;
					timer = 0f;
					if (target.name == "TempNavObjects(Clone)")
					{
						startTimerSearch = true;
						GrannySearching = true;
						StartCoroutine(cleaning());
					}
					if (target.name == "TempNav(Clone)")
					{
						startTimerSearch = true;
						GrannySearching = true;
					}
					goto LAB_102b9a2a;
				}
				goto LAB_102b9a33;
			}
			else
			{
				goto LAB_102b9a2a;
			}
		LAB_102b9a33:;
			if (!hitByGun && !getStunned && !startTimerSearch && (!grannyHearObject || !grannyHearPlayer))
			{
				timer = Time.deltaTime + timer;
			}
			goto LAB_102b9a2a_e13;
		LAB_102b9a2a:;
			if (waypointStop)
			{
				goto LAB_102b9a33;
			}
		LAB_102b9a2a_e13:;
			if (10f <= timer && !grannyLookUnderBed && !hitByGun && !getStunned)
			{
				waypointStop = false;
				waypointStart = true;
				timer = 0f;
				navComponent.stoppingDistance = 2f;
				if (!grannyIsFollow)
				{
					number = (float)UnityEngine.Random.Range(1, 33);
					if (!grannyHearObject || 15f < safeTimerStandStill)
					{
						newNav();
					}
				}
			}
			if (!seePlayer)
			{
				if (playerHaveTeddy)
				{
					if (PlayerPrefs.GetInt("DifficultyData") != 4)
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") != 2 && !grannyLookUnderBed && !hitByGun && !getStunned)
						{
							grannyHearPlayer = false;
							grannyHearObject = false;
							timerSee = 0f;
							safeTimer = 0f;
							if (!huntPlayer)
							{
								huntPlayer = true;
								if (!grannyIsFollow)
								{
									goto LAB_102b9de2;
								}
							}
							goto LAB_102b9de2_e17;
						}
					}
				}
				goto LAB_102b9de2_e18;
			}
			else
			{
				if (grannyLookUnderBed || hitByGun || getStunned)
				{
					goto LAB_102b9df4;
				}
				grannyHearPlayer = false;
				grannyHearObject = false;
				tempRotate = false;
				timerSee = 0f;
				safeTimer = 0f;
				if (huntPlayer)
				{
					goto LAB_102b9df4;
				}
				huntPlayer = true;
				if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
					{
						GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = true;
						grannyHuntMusicHolderNightmare3 = GrannyHuntMusicHolderNightmare;
						goto LAB_102b9d8c;
					}
				}
				else
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
					{
						GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = true;
						grannyHuntMusicHolderNightmare3 = GrannyHuntMusicHolder;
						goto LAB_102b9d8c;
					}
					goto LAB_102b9d8c_e15;
				}
				goto LAB_102b9d8c_e16;
			LAB_102b9d8c:;
				grannyHuntMusicHolderNightmare3.GetComponent<fadeUpDownGrannyHunt>().startFade = true;
			LAB_102b9d8c_e15:;
			LAB_102b9d8c_e16:;
				if (!grannyIsFollow)
				{
					goto LAB_102b9de2;
				}
				goto LAB_102b9e01;
			}
		LAB_102b9e01:;
			if (!hitByGun && !getStunned)
			{
				if (!seePlayer)
				{
					seePlayerTimer = true;
				}
				else
				{
					seePlayerTimer = false;
					timerSee = 0f;
					safeTimer = 0f;
					if (!playerGetCaught)
					{
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = true;
					}
				}
			}
			goto LAB_102b9de2_e19;
		LAB_102b9de2:;
			grannyIsFollow = true;
			followPlayer();
		LAB_102b9de2_e17:;
		LAB_102b9de2_e18:;
		LAB_102b9df4:;
			if (grannyIsFollow)
			{
				goto LAB_102b9e01;
			}
		LAB_102b9de2_e19:;
			if (seePlayerTimer && !hitByGun && !getStunned)
			{
				num10 = Time.deltaTime + timerSee;
				timerSee = num10;
				if (howLongFollow <= num10)
				{
					seePlayerTimer = false;
					huntPlayer = false;
					grannyIsFollow = false;
					if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
						{
							GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
							if (!GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
							{
								grannyHuntMusicHolderNightmare4 = GrannyHuntMusicHolderNightmare;
								goto LAB_102ba10c;
							}
						}
					}
					else
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
						{
							GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
							if (!GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
							{
								grannyHuntMusicHolderNightmare4 = GrannyHuntMusicHolder;
								goto LAB_102ba10c;
							}
							goto LAB_102ba10c_e21;
						}
						goto LAB_102ba10c_e22;
					}
					goto LAB_102ba10c_e23;
				LAB_102ba10c:;
					grannyHuntMusicHolderNightmare4.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
				LAB_102ba10c_e21:;
				LAB_102ba10c_e22:;
				LAB_102ba10c_e23:;
					timerSee = 0f;
					safeTimer = 0f;
					startTimerSearch = true;
					GrannySearching = true;
					navComponent.stoppingDistance = 2f;
					boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
				}
			}
			if (startTimerSearch && !playerGetCaught && !PlayerEscaped && !PlayerDead && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !grannyLookUnderBed && !hitByGun && !getStunned)
			{
				if (GrannySearching)
				{
					navComponent.speed = 0f;
					if (!GrannySearch)
					{
						if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
						{
							animationHolder.GetComponent<Animation>().CrossFade("Look");
						}
					}
				}
				num11 = Time.deltaTime + timerSearch;
				timerSearch = num11;
				if (8f <= num11)
				{
					if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
					{
						animation2 = animationHolder.GetComponent<Animation>();
						text2 = "Walk";
					}
					else
					{
						animation2 = animationHolder.GetComponent<Animation>();
						text2 = "idle";
					}
					animation2.CrossFade(text2);
					animationHolder.GetComponent<Animation>()["Walk"].speed = walkAnimSpeed;
					grannyHearPlayer = false;
					grannyHearObject = false;
					if (!grannyIsFollow)
					{
						startTimerSearch = false;
						GrannySearching = false;
						GrannySearch = false;
						timerSearch = 0f;
						if (!grannySeeDoor && !grannySeeLockedDoor)
						{
							navComponent.speed = walkSpeed;
						}
						number = (float)UnityEngine.Random.Range(1, 33);
						if (!grannyHearPlayer || !grannyHearObject)
						{
							grannySounds.GetComponent<GrannySounds>().startGrannySound();
							newNav();
							if (PlayerPrefs.GetInt("DifficultyData") != 4)
							{
								if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
								{
									StartCoroutine(dropBearTrap());
								}
							}
						}
					}
				}
			}
			if (PlayerPrefs.GetInt("DifficultyData") != 4)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 2 && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
				{
					if (!Physics.Raycast(doorRay.transform.position, doorRay.transform.TransformDirection(Vector3.forward), out hit, 3f))
					{
						if (!Physics.Raycast(doorRay.transform.position, transform.right + transform.forward, out hit, 3f))
						{
							if (!Physics.Raycast(doorRay.transform.position, transform.forward - transform.right, out hit, 3f))
							{
								grannySeeDoor = false;
								grannyNOTSeeDoor = true;
								grannySeeLockedDoor = false;
								stopSeeLockedDoor = false;
								goto LAB_102bc0d6;
							}
						}
					}
					if (!hitByGun && !getStunned)
					{
						if (hit.collider.gameObject.tag == "innerdoorclosed")
						{
							grannySeeDoor = true;
							grannyNOTSeeDoor = false;
							if (!seePlayer)
							{
								navComponent.speed = 0f;
							}
							seeClosedDoorTimer = Time.deltaTime + seeClosedDoorTimer;
							if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
							{
								navComponent.speed = 0f;
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
							if (2f <= seeClosedDoorTimer)
							{
								hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
								if (!grannyIsFollow)
								{
									navComponent.speed = walkSpeed;
									if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
									{
										animation3 = animationHolder.GetComponent<Animation>();
										text3 = "Walk";
									}
									else
									{
										animation3 = animationHolder.GetComponent<Animation>();
										text3 = "idle";
									}
									animation3.CrossFade(text3);
									item = animationHolder.GetComponent<Animation>()["Walk"];
									num12 = walkAnimSpeed;
								}
								else
								{
									navComponent.speed = grannysFollowSpeed;
									if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
									{
										animation4 = animationHolder.GetComponent<Animation>();
										text4 = "Walk";
									}
									else
									{
										animation4 = animationHolder.GetComponent<Animation>();
										text4 = "idle";
									}
									animation4.CrossFade(text4);
									item = animationHolder.GetComponent<Animation>()["Walk"];
									num12 = grannysAnimFollowSpeed;
								}
								item.speed = num12;
								seeClosedDoorTimer = 0f;
							}
						}
						else
						{
							if (hit.collider.gameObject.tag == "innerdoorlocked")
							{
								if (hit.collider.gameObject.name != "CellarDoor")
								{
									if (hit.collider.gameObject.name != "ShedDoorHolder")
									{
										if (!stopSeeLockedDoor)
										{
											grannyNOTSeeDoor = false;
											grannySeeLockedDoor = true;
											seeClosedDoorTimer = Time.deltaTime + seeClosedDoorTimer;
											if (!seePlayer)
											{
												navComponent.speed = 0f;
											}
											if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
												navComponent.speed = 0f;
											}
											if (seeClosedDoorTimer <= 2f)
											{
												hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorLocked");
											}
											if (4f <= seeClosedDoorTimer)
											{
												hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
												if (!grannyIsFollow)
												{
													navComponent.speed = walkSpeed;
													if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
													{
														animation5 = animationHolder.GetComponent<Animation>();
														text5 = "Walk";
													}
													else
													{
														animation5 = animationHolder.GetComponent<Animation>();
														text5 = "idle";
													}
													animation5.CrossFade(text5);
													item2 = animationHolder.GetComponent<Animation>()["Walk"];
													num13 = walkAnimSpeed;
												}
												else
												{
													navComponent.speed = grannysFollowSpeed;
													if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
													{
														animation6 = animationHolder.GetComponent<Animation>();
														text6 = "Walk";
													}
													else
													{
														animation6 = animationHolder.GetComponent<Animation>();
														text6 = "idle";
													}
													animation6.CrossFade(text6);
													item2 = animationHolder.GetComponent<Animation>()["Walk"];
													num13 = grannysAnimFollowSpeed;
												}
												item2.speed = num13;
												if (grannySeeLockedDoor && 10f <= seeClosedDoorTimer)
												{
													grannySeeLockedDoor = false;
													stopSeeLockedDoor = true;
													seeClosedDoorTimer = 0f;
													grannyHearPlayer = false;
													grannyHearObject = false;
													number = (float)UnityEngine.Random.Range(1, 33);
													newNav();
												}
											}
										}
										goto LAB_102bc0d6;
									}
								}
							}
							if (hit.collider.gameObject.tag == "gardeclosed")
							{
								grannySeeDoor = true;
								grannyNOTSeeDoor = false;
								if (grannyIsFollow)
								{
									if (!seePlayer)
									{
										if (playerHiding)
										{
											navComponent.speed = 0f;
											seeClosedDoorTimer = Time.deltaTime + seeClosedDoorTimer;
											if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
											}
											if (2f <= seeClosedDoorTimer)
											{
												hit.collider.gameObject.GetComponent<Animation>().Play("openGardedoor");
												if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
												{
													animation7 = animationHolder.GetComponent<Animation>();
													text7 = "Walk";
												}
												else
												{
													animation7 = animationHolder.GetComponent<Animation>();
													text7 = "idle";
												}
												animation7.CrossFade(text7);
												if (!grannyIsFollow)
												{
													navComponent.speed = walkSpeed;
													animationHolder2 = animationHolder;
													if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
													{
														animationHolder2.GetComponent<Animation>().CrossFade("idle");
														seeClosedDoorTimer = 0f;
														goto LAB_102bbc6a;
													}
													animationHolder2.GetComponent<Animation>().CrossFade("Walk");
													item3 = animationHolder.GetComponent<Animation>()["Walk"];
													num14 = walkAnimSpeed;
												}
												else
												{
													navComponent.speed = grannysFollowSpeed;
													animationHolder3 = animationHolder;
													if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
													{
														animationHolder3.GetComponent<Animation>().CrossFade("idle");
														seeClosedDoorTimer = 0f;
														goto LAB_102bbc6a;
													}
													animationHolder3.GetComponent<Animation>().CrossFade("Walk");
													item3 = animationHolder.GetComponent<Animation>()["Walk"];
													num14 = grannysAnimFollowSpeed;
												}
												item3.speed = num14;
												seeClosedDoorTimer = 0f;
											}
										}
										goto LAB_102bbc6a;
									}
									goto LAB_102bb855;
								}
								goto LAB_102bb855_e24;
							}
							else
							{
								if (hit.collider.gameObject.tag == "luckalclosed")
								{
									grannySeeDoor = true;
									grannyNOTSeeDoor = false;
									if (grannyIsFollow)
									{
										if (seePlayer)
										{
											goto LAB_102bb855;
										}
										if (playerHiding)
										{
											navComponent.speed = 0f;
											seeClosedDoorTimer = Time.deltaTime + seeClosedDoorTimer;
											if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
											}
											if (2f <= seeClosedDoorTimer)
											{
												hit.collider.gameObject.GetComponent<Animation>().Play("luckaLopen");
												if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
												{
													animation8 = animationHolder.GetComponent<Animation>();
													text8 = "Walk";
												}
												else
												{
													animation8 = animationHolder.GetComponent<Animation>();
													text8 = "idle";
												}
												animation8.CrossFade(text8);
												if (grannyIsFollow)
												{
													navComponent.speed = grannysFollowSpeed;
													animationHolder4 = animationHolder;
													if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
													{
														animationHolder4.GetComponent<Animation>().CrossFade("idle");
														seeClosedDoorTimer = 0f;
														goto LAB_102bbc6a;
													}
													animationHolder4.GetComponent<Animation>().CrossFade("Walk");
													animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
													seeClosedDoorTimer = 0f;
													goto LAB_102bbc6a;
												}
												navComponent.speed = walkSpeed;
												animationHolder5 = animationHolder;
												if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
												{
													animationHolder5.GetComponent<Animation>().CrossFade("Walk");
													animationHolder.GetComponent<Animation>()["Walk"].speed = walkAnimSpeed;
													seeClosedDoorTimer = 0f;
													goto LAB_102bbc6a;
												}
												animationHolder5.GetComponent<Animation>().CrossFade("idle");
												seeClosedDoorTimer = 0f;
												goto LAB_102bbc6a;
											}
										}
										goto LAB_102bbc6a;
									}
									goto LAB_102bbc6a_e26;
								}
								else if (!grannyNOTSeeDoor)
								{
									grannySeeDoor = false;
									grannyNOTSeeDoor = true;
									grannySeeLockedDoor = false;
									stopSeeLockedDoor = false;
									if (!grannyIsFollow)
									{
										navComponent.speed = walkSpeed;
										if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
										{
											animation9 = animationHolder.GetComponent<Animation>();
											text9 = "Walk";
										}
										else
										{
											animation9 = animationHolder.GetComponent<Animation>();
											text9 = "idle";
										}
										animation9.CrossFade(text9);
										animationHolder.GetComponent<Animation>()["Walk"].speed = walkAnimSpeed;
									}
									else
									{
										navComponent.speed = grannysFollowSpeed;
										animationHolder.GetComponent<Animation>().CrossFade("Walk");
										animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
									}
								}
								goto LAB_102bbc6a_e27;
							}
						LAB_102bbc6a:;
							seePlayerTimer = true;
						LAB_102bbc6a_e26:;
						LAB_102bbc6a_e27:;
							goto LAB_102bb855_e25;
						LAB_102bb855:;
							seePlayerTimer = false;
							timerSee = 0f;
							safeTimer = 0f;
						LAB_102bb855_e24:;
						LAB_102bb855_e25:;
						}
					}
				}
			}
		LAB_102bc0d6:;
			if (Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hit, 5f))
			{
				if (hit.collider.gameObject.tag == "grus" && !walkingWater)
				{
					animationHolder.GetComponent<GrannyFootstep>().walkGrus = true;
					animationHolder.GetComponent<GrannyFootstep>().walkFloor = false;
					animationHolder.GetComponent<GrannyFootstep>().walkWater = false;
				}
				if (hit.collider.gameObject.tag == "floor")
				{
					if (!walkingWater)
					{
						animationHolder.GetComponent<GrannyFootstep>().walkGrus = false;
						animationHolder.GetComponent<GrannyFootstep>().walkFloor = true;
						animationHolder.GetComponent<GrannyFootstep>().walkWater = false;
						goto LAB_102bc43f;
					}
				}
				else
				{
					goto LAB_102bc43f;
				}
				goto LAB_102bc43f_e29;
			LAB_102bc43f:;
				if (!walkingWater)
				{
					goto LAB_102bc554;
				}
			LAB_102bc43f_e29:;
				animationHolder.GetComponent<GrannyFootstep>().walkGrus = false;
				animationHolder.GetComponent<GrannyFootstep>().walkFloor = false;
				animationHolder.GetComponent<GrannyFootstep>().walkWater = true;
			}
		LAB_102bc554:;
			if (attackDistance <= distance || !seePlayer || playerHidingNotTouch)
			{
				beforeHitTimer = 0f;
				goto LAB_102bc6f3;
			}
			else
			{
				if (!playerStandBed)
				{
					num15 = Time.deltaTime + beforeHitTimer;
					beforeHitTimer = num15;
					if (0.2f < num15 && !grannyLookUnderBed && !hitByGun && !getStunned)
					{
						if (playerGetCaught)
						{
							goto LAB_102bd23e;
						}
						if (!granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
						{
							playerGetCaught = true;
							dontHitPlayer = false;
							attackingPlayer = true;
							StartCoroutine(Playercaught());
							transform.LookAt(playerPos);
						}
					}
					goto LAB_102bc6f3;
				}
				if (grannyLookUnderBed || hitByGun || getStunned)
				{
					goto LAB_102bc6f3;
				}
				if (!playerGetCaught)
				{
					if (!granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
					{
						playerGetCaught = true;
						dontHitPlayer = false;
						attackingPlayer = true;
						StartCoroutine(Playercaught());
						transform.LookAt(playerPos);
					}
					goto LAB_102bc6f3;
				}
			}
			goto LAB_102bc6f3_e30;
		LAB_102bc6f3:;
			if (!playerGetCaught && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !hitByGun && !getStunned)
			{
				if (4f <= distanceWaypoint)
				{
					goto LAB_102bcd67;
				}
				else
				{
					if (!playerHidingUnderBed)
					{
						goto LAB_102bcd70;
					}
					if (!grannyIsFollow)
					{
						goto LAB_102bcd67;
					}
					if (!grannyLookUnderBed)
					{
						if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
					}
					navComponent.speed = 0f;
					facePlayerBed();
					if (!grannyLookUnderBed)
					{
						timerBed = Time.deltaTime + timerBed;
					}
					if (3f <= timerBed && playerHidingUnderBed)
					{
						playerGetCaught = true;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = true;
						granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
						animationHolder.GetComponent<Animation>().CrossFade("lookBed");
						grannyLookUnderBed = true;
						timerBed = 0f;
						safeTimer = 0f;
						allBedButtons.SetActive(false);
						if (hidingUnderBed1)
						{
							bedCam1.GetComponent<bedEyes>().lookAtGranny = true;
							if (!soundPlaying)
							{
								soundPlaying = true;
								soundHolder1.GetComponent<soundEffectsBeds>().playerCaught();
							}
						}
						if (hidingUnderBed2)
						{
							bedCam2.GetComponent<bedEyes2>().lookAtGranny = true;
							if (!soundPlaying)
							{
								soundPlaying = true;
								soundHolder2.GetComponent<soundEffectsBeds>().playerCaught();
							}
						}
						if (hidingUnderBed3)
						{
							bedCam3.GetComponent<bedEyes3>().lookAtGranny = true;
							if (!soundPlaying)
							{
								soundPlaying = true;
								soundHolder3.GetComponent<soundEffectsBeds>().playerCaught();
							}
						}
						StartCoroutine(gameController.GetComponent<playerCaughtUnderBed>().EndDayUnderBed());
						soundPlaying = false;
					}
				}
				goto LAB_102bcd67_e31;
			LAB_102bcd67:;
				if (!playerHidingUnderBed)
				{
					goto LAB_102bcd70;
				}
				goto LAB_102bcd70_e32;
			LAB_102bcd70:;
				if (grannyIsFollow)
				{
					followPlayer();
				}
			LAB_102bcd70_e32:;
			LAB_102bcd67_e31:;
				if (grannyHearPlayer && !seePlayer && !grannyIsFollow)
				{
					target = GameObject.Find("TempNav(Clone)").transform;
					if (!grannySeeDoor && !grannySeeLockedDoor)
					{
						navComponent.speed = grannysFollowSpeed;
					}
					animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
					grannyHearObject = false;
					droppingBeartrap = false;
				}
				if (!grannyHearObject || seePlayer || grannyIsFollow)
				{
					if (playerGetCaught)
					{
						if (GameObject.Find("TempNavObjects(Clone)Old"))
						{
							if (GameObject.Find("TempNavObjects(Clone)"))
							{
								transform2 = GameObject.Find("TempNavObjects(Clone)").transform;
							}
							else
							{
								transform2 = nav1;
							}
							target = transform2;
						}
					}
				}
				else
				{
					if (GameObject.Find("TempNavObjects(Clone)Old"))
					{
						if (GameObject.Find("TempNavObjects(Clone)"))
						{
							transform3 = GameObject.Find("TempNavObjects(Clone)").transform;
							goto LAB_102bcf52;
						}
						transform3 = nav9;
						goto LAB_102bcf52;
					}
					else if (GameObject.Find("TempNavObjects(Clone)"))
					{
						transform3 = GameObject.Find("TempNavObjects(Clone)").transform;
						goto LAB_102bcf52;
					}
					goto LAB_102bcf52_e33;
				LAB_102bcf52:;
					target = transform3;
				LAB_102bcf52_e33:;
					if (GameObject.Find("GrannyGranpaHearObj(Clone)Old"))
					{
						if (GameObject.Find("GrannyGranpaHearObj(Clone)"))
						{
							transform4 = GameObject.Find("GrannyGranpaHearObj(Clone)").transform;
							goto LAB_102bcfe8;
						}
						transform4 = nav9;
						goto LAB_102bcfe8;
					}
					else if (GameObject.Find("GrannyGranpaHearObj(Clone)"))
					{
						transform4 = GameObject.Find("GrannyGranpaHearObj(Clone)").transform;
						goto LAB_102bcfe8;
					}
					goto LAB_102bcfe8_e34;
				LAB_102bcfe8:;
					target = transform4;
				LAB_102bcfe8_e34:;
					if (!grannySeeDoor && !grannySeeLockedDoor)
					{
						navComponent.speed = grannysFollowSpeed;
					}
					animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
					grannyHearPlayer = false;
					droppingBeartrap = false;
					stopSeeLockedDoor = false;
					if (!resetSafeTimer)
					{
						resetSafeTimer = true;
						safeTimer = 0f;
					}
				}
				if (playerHidingUnderBed && seePlayer && grannyIsFollow)
				{
					if (hidingUnderBed1)
					{
						target = bedtargetTemp1;
					}
					if (hidingUnderBed2)
					{
						target = bedtargetTemp2;
					}
					if (hidingUnderBed3)
					{
						target = bedtargetTemp3;
					}
					seePlayer = false;
					navComponent.stoppingDistance = 2f;
					droppingBeartrap = false;
				}
				GrannyDecisions();
			}
		LAB_102bc6f3_e30:;
		LAB_102bd23e:;
			if (playerNearGranny && !playerGetCaught && !PlayerEscaped && !PlayerDead && !granpaGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !playerHiding)
			{
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, playerPos.position - transform.position, Time.deltaTime * speed, 0f));
			}
		}
		if (hitByGun)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
				{
					GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
					if (!GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
					{
						GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
						if (!ragdollSpawn)
						{
							gameController.GetComponent<grannyRestartReal>().grannyRagdollSpawn = true;
							ragdollSpawn = true;
							navComponent.speed = 0f;
							grannyHitByGun();
							huntPlayer = false;
							playerHaveTeddy = false;
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
						}
						if (!getStunned)
						{
							return;
						}
						if (hitByGun)
						{
							return;
						}
						navComponent.speed = 0f;
						animationHolder.GetComponent<Animation>().CrossFade("Stunned");
						if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
						{
							if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
							{
								if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
								{
									if (!grannyIsStunned && !hitByGun)
									{
										grannyIsStunned = true;
										gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
										gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
										huntPlayer = false;
										boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
										playerHaveTeddy = false;
										grannyIsFollow = false;
										teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
									}
									return;
								}
							}
							GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
							if (GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
							{
								if (!grannyIsStunned && !hitByGun)
								{
									grannyIsStunned = true;
									gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
									gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
									huntPlayer = false;
									boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
									playerHaveTeddy = false;
									grannyIsFollow = false;
									teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
								}
								return;
							}
							grannyHuntMusicHolderNightmare5 = GrannyHuntMusicHolderNightmare;
						}
						else
						{
							if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
							{
								if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
								{
									if (!grannyIsStunned && !hitByGun)
									{
										grannyIsStunned = true;
										gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
										gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
										huntPlayer = false;
										boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
										playerHaveTeddy = false;
										grannyIsFollow = false;
										teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
									}
									return;
								}
							}
							GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
							if (GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
							{
								if (!grannyIsStunned && !hitByGun)
								{
									grannyIsStunned = true;
									gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
									gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
									huntPlayer = false;
									boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
									playerHaveTeddy = false;
									grannyIsFollow = false;
									teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
								}
								return;
							}
							grannyHuntMusicHolderNightmare5 = GrannyHuntMusicHolder;
						}
						grannyHuntMusicHolderNightmare5.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
						if (!grannyIsStunned && !hitByGun)
						{
							grannyIsStunned = true;
							gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
							gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
							huntPlayer = false;
							boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
							playerHaveTeddy = false;
							grannyIsFollow = false;
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
						}
						return;
					}
				}
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
			{
				GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				if (!GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
				{
					GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
				}
			}
			if (!ragdollSpawn)
			{
				gameController.GetComponent<grannyRestartReal>().grannyRagdollSpawn = true;
				ragdollSpawn = true;
				navComponent.speed = 0f;
				grannyHitByGun();
				huntPlayer = false;
				playerHaveTeddy = false;
				teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
			}
		}
		if (!getStunned)
		{
			return;
		}
		if (hitByGun)
		{
			return;
		}
		navComponent.speed = 0f;
		animationHolder.GetComponent<Animation>().CrossFade("Stunned");
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
				{
					if (!grannyIsStunned && !hitByGun)
					{
						grannyIsStunned = true;
						gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
						gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
						huntPlayer = false;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						playerHaveTeddy = false;
						grannyIsFollow = false;
						teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
					}
					return;
				}
			}
			GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
			if (GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
			{
				if (!grannyIsStunned && !hitByGun)
				{
					grannyIsStunned = true;
					gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
					gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
					huntPlayer = false;
					boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					playerHaveTeddy = false;
					grannyIsFollow = false;
					teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
				}
				return;
			}
			grannyHuntMusicHolderNightmare6 = GrannyHuntMusicHolderNightmare;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
				{
					if (!grannyIsStunned && !hitByGun)
					{
						grannyIsStunned = true;
						gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
						gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
						huntPlayer = false;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						playerHaveTeddy = false;
						grannyIsFollow = false;
						teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
					}
					return;
				}
			}
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
			if (GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting)
			{
				if (!grannyIsStunned && !hitByGun)
				{
					grannyIsStunned = true;
					gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
					gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
					huntPlayer = false;
					boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					playerHaveTeddy = false;
					grannyIsFollow = false;
					teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
				}
				return;
			}
			grannyHuntMusicHolderNightmare6 = GrannyHuntMusicHolder;
		}
		grannyHuntMusicHolderNightmare6.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
		if (!grannyIsStunned && !hitByGun)
		{
			grannyIsStunned = true;
			gameController.GetComponent<grannyRestartReal>().GrannyIsStunned = true;
			gameController.GetComponent<grannyRestartReal>().stunnedTimer = 0f;
			huntPlayer = false;
			boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			playerHaveTeddy = false;
			grannyIsFollow = false;
			teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
		}
	}

	public virtual void playerFallDead()
	{
		playerGetCaught = true;
		navComponent.speed = 0f;
		animationHolder.GetComponent<Animation>().CrossFade("idle");
	}

	public virtual void grannyHitByGun()
	{
		GameObject grannyGoneEasyShotText2 = default;
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			UnityEngine.Object.Instantiate(grannyForceRagdoll, transform.position, transform.rotation);
			grannyDisaper.SetActive(false);
			gameObject.GetComponent<EnemyAIGranny>().enabled = false;
			if (!PlayerEscaped && !PlayerDead)
			{
				if (PlayerPrefs.GetInt("DifficultyData") == 0)
				{
					if (playerGetCaught)
					{
						return;
					}
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpaGetPlayer)
					{
						return;
					}
					if (monsterGetPlayer)
					{
						return;
					}
					if (slendrinaGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneEasyShotText;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 1)
				{
					if (playerGetCaught)
					{
						return;
					}
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpaGetPlayer)
					{
						return;
					}
					if (monsterGetPlayer)
					{
						return;
					}
					if (slendrinaGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneNormalShotText;
				}
				else if (PlayerPrefs.GetInt("DifficultyData") == 2)
				{
					if (playerGetCaught)
					{
						return;
					}
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpaGetPlayer)
					{
						return;
					}
					if (monsterGetPlayer)
					{
						return;
					}
					if (slendrinaGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneHardShotText;
				}
				else
				{
					if (PlayerPrefs.GetInt("DifficultyData") != 3)
					{
						return;
					}
					if (playerGetCaught)
					{
						return;
					}
					if (player.GetComponent<FPSControllerNEW>().playerCaught)
					{
						return;
					}
					if (granpaGetPlayer)
					{
						return;
					}
					if (monsterGetPlayer)
					{
						return;
					}
					if (slendrinaGetPlayer)
					{
						return;
					}
					grannyGoneEasyShotText2 = grannyGoneExtremeShotText;
				}
				grannyGoneEasyShotText2.SetActive(true);
			}
		}
	}

	public virtual IEnumerator dropBearTrap()
	{
		GameObject bearTrap2 = default;
		yield return new WaitForSeconds(10f);
		if ((!grannyIsFollow || !grannySeeDoor || !seePlayerTimer) && !hitByGun && !getStunned)
		{
			navComponent.speed = 0f;
			droppingBeartrap = true;
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			yield return new WaitForSeconds(1f);
			if (!grannyHearObject && !getStunned)
			{
				if (PlayerPrefs.GetInt("NightMareOnOff") == 0)
				{
					bearTrap2 = bearTrap;
				}
				else
				{
					bearTrap2 = bearTrapNightmare;
				}
				UnityEngine.Object.Instantiate(bearTrap2, bearTrapSP.position, bearTrapSP.rotation);
			}
			yield return new WaitForSeconds(4f);
			droppingBeartrap = false;
			navComponent.speed = walkSpeed;
			if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
			{
				animationHolder.GetComponent<Animation>().CrossFade("Walk");
				yield break;
			}
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			yield break;
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (!hitByGun && !getStunned)
		{
			if (other.gameObject.tag == "Player")
			{
				if (!playerHiding)
				{
					playerNearGranny = true;
					GrannyGonnaSmack = true;
					return;
				}
				playerNearGranny = false;
				GrannyGonnaSmack = false;
			}
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			GrannyGonnaSmack = false;
		}
	}

	public virtual void GrannyDecisions()
	{
		if (!hitByGun && !getStunned)
		{
			float num = distance;
			if (!grannyIsFollow)
			{
				if (6f < num)
				{
					if (target != player)
					{
						if (GrannyGonnaSmack)
						{
							return;
						}
						playerNearGranny = false;
						return;
					}
				}
			}
			else if (num < 4f)
			{
				facePlayer();
			}
			else if (6f < num)
			{
				playerNearGranny = false;
				return;
			}
		}
	}

	public virtual void facePlayer()
	{
		if (!hitByGun && !getStunned && seePlayer)
		{
			transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
		}
	}

	public virtual void facePlayerBed()
	{
		if (!hitByGun && !getStunned)
		{
			float num = Time.deltaTime * speed;
			if (hidingUnderBed1)
			{
				Vector3 position = bedtargetTemp1.position;
				Vector3 position2 = transform.position;
				transform.LookAt(bedtargetTemp1);
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, position - position2, num, 0f));
				boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			}
			if (hidingUnderBed2)
			{
				Vector3 position3 = bedtargetTemp2.position;
				Vector3 position4 = transform.position;
				transform.LookAt(bedtargetTemp2);
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, position3 - position4, num, 0f));
				boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			}
			if (hidingUnderBed3)
			{
				Vector3 position5 = bedtargetTemp3.position;
				Vector3 position6 = transform.position;
				transform.LookAt(bedtargetTemp3);
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, position5 - position6, num, 0f));
				boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			}
		}
	}

	public virtual IEnumerator Playercaught()
	{
		LookAtMotor lLookAt = default;
		if (granpaGetPlayer)
		{
			yield break;
		}
		if (monsterGetPlayer)
		{
			yield break;
		}
		if (slendrinaGetPlayer)
		{
			yield break;
		}
		if (hitByGun)
		{
			yield break;
		}
		if (getStunned)
		{
			yield break;
		}
		if (!playerCaughtLastTime)
		{
			playerHukaKnapp.GetComponent<playerCrawl>().standUp();
			playerHukaKnappParent.SetActive(false);
			if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
			}
			player.GetComponent<playerCaught>().startFOV = true;
			player.GetComponent<playerCaught>().grannyTakePlayer = true;
			GrannyGonnaSmack = false;
			navComponent.speed = 0f;
			yield break;
		}
		if (playerHidingUnderBed)
		{
			navComponent.speed = 0f;
			yield break;
		}
		playerNearGranny = false;
		GrannyGonnaSmack = false;
		navComponent.speed = 0f;
		beforeHitTimer = 0f;
		if (dontHitPlayer || PlayerPrefs.GetInt("grannygrampsboth") == 2 || PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			navComponent.speed = 0f;
			yield break;
		}
		LookAtMotor lookAtMotor = boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		lLookAt = lookAtMotor;
		lookAtMotor.IsEnabled = false;
		granpa.GetComponent<EnemyAIGrandpa>().grannyGetPlayer = true;
		granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught = true;
		playerHukaKnapp.GetComponent<playerCrawl>().standUp();
		playerHukaKnappParent.SetActive(false);
		animationHolder.GetComponent<Animation>().CrossFade("Hit");
		player.GetComponent<playerCaught>().grannyTakePlayer = true;
		player.GetComponent<FPSControllerNEW>().playerCaught = true;
		player.GetComponent<FPSControllerNEW>().PlayerIsFalling = false;
		player.GetComponent<FPSControllerNEW>().tempGravity = true;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 0 && PlayerPrefs.GetInt("grannygrampsboth") != 1)
			{
				hitPlayerSoundHolder.GetComponent<soundEffects>().playerCaught();
				yield return new WaitForSeconds(0.6f);
				hitPlayerSoundHolder.GetComponent<soundEffects>().playerGetHit();
				yield return new WaitForSeconds(0.3f);
				lLookAt.IsEnabled = true;
				number = (float)UnityEngine.Random.Range(1, 19);
				newNav();
				grannyIsFollow = false;
				lLookAt = null;
				navComponent.speed = 0f;
			}
			else
			{
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannySmackPlayer = true;
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().playerCaught = true;
				hitPlayerSoundHolder.GetComponent<soundEffects>().playerCaught();
				yield return new WaitForSeconds(0.6f);
				hitPlayerSoundHolder.GetComponent<soundEffects>().playerGetHit();
				yield return new WaitForSeconds(0.3f);
				lLookAt.IsEnabled = true;
				number = (float)UnityEngine.Random.Range(1, 19);
				newNav();
				grannyIsFollow = false;
				lLookAt = null;
				navComponent.speed = 0f;
			}
		}
		else if (PlayerPrefs.GetInt("grannygrampsboth") != 0 && PlayerPrefs.GetInt("grannygrampsboth") != 1)
		{
			hitPlayerSoundHolder.GetComponent<soundEffects>().playerCaught();
			yield return new WaitForSeconds(0.6f);
			hitPlayerSoundHolder.GetComponent<soundEffects>().playerGetHit();
			yield return new WaitForSeconds(0.3f);
			lLookAt.IsEnabled = true;
			number = (float)UnityEngine.Random.Range(1, 19);
			newNav();
			grannyIsFollow = false;
			lLookAt = null;
			navComponent.speed = 0f;
		}
		else
		{
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting = false;
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannySmackPlayer = true;
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().playerCaught = true;
			hitPlayerSoundHolder.GetComponent<soundEffects>().playerCaught();
			yield return new WaitForSeconds(0.6f);
			hitPlayerSoundHolder.GetComponent<soundEffects>().playerGetHit();
			yield return new WaitForSeconds(0.3f);
			lLookAt.IsEnabled = true;
			number = (float)UnityEngine.Random.Range(1, 19);
			newNav();
			grannyIsFollow = false;
			lLookAt = null;
			navComponent.speed = 0f;
		}
	}

	public virtual void followPlayer()
	{
		Animation animation = default;
		string text = default;
		if (!playerGetCaught && !PlayerEscaped && !PlayerDead && !hitByGun && !getStunned)
		{
			droppingBeartrap = false;
			if (!grannySeeDoor && !grannySeeLockedDoor)
			{
				navComponent.speed = grannysFollowSpeed;
			}
			navComponent.stoppingDistance = 2f;
			if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
			{
				animation = animationHolder.GetComponent<Animation>();
				text = "Walk";
			}
			else
			{
				animation = animationHolder.GetComponent<Animation>();
				text = "idle";
			}
			animation.CrossFade(text);
			animationHolder.GetComponent<Animation>()["Walk"].speed = grannysAnimFollowSpeed;
			target = player;
			startTimerSearch = false;
			GrannySearching = false;
			timerSearch = 0f;
		}
	}

	public virtual void newNav()
	{
		if (!playerGetCaught && !PlayerEscaped && !PlayerDead && !hitByGun && !getStunned)
		{
			boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			tempRotate = false;
			grannyHearObject = false;
			StartCoroutine(resetLockedDoorSee());
			animationHolder.GetComponent<Animation>()["Walk"].speed = walkAnimSpeed;
			if (!droppingBeartrap)
			{
				navComponent.speed = walkSpeed;
			}
			waypointWaitTime = false;
			safeTimer = 0f;
			if (number == 1f || number == 2f)
			{
				target = nav1;
			}
			if (number == 3f || number == 4f)
			{
				target = nav2;
			}
			if (number == 5f || number == 6f)
			{
				target = nav3;
			}
			if (number == 7f || number == 8f)
			{
				target = nav4;
			}
			if (number == 9f || number == 10f)
			{
				target = nav5;
			}
			if (number == 11f || number == 12f)
			{
				target = nav6;
			}
			if (number == 13f || number == 14f)
			{
				target = nav7;
			}
			if (number == 15f || number == 16f)
			{
				target = nav8;
			}
			if (number == 17f || number == 18f)
			{
				target = nav9;
			}
			if (number == 19f || number == 20f)
			{
				target = nav10;
			}
			if (number == 21f || number == 22f)
			{
				target = nav11;
			}
			if (number == 23f || number == 24f)
			{
				target = nav12;
			}
			if (number == 25f || number == 26f)
			{
				target = nav13;
			}
			if (number == 27f || number == 28f)
			{
				target = nav14;
			}
			if (number == 29f || number == 30f)
			{
				target = nav15;
			}
			if (number == 31f || number == 32f)
			{
				target = nav16;
			}
		}
		if (!grannyHearPlayer)
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)"));
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)Old"));
		}
		if (!grannyHearObject)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
				if (GameObject.FindGameObjectsWithTag("noiseobject") != null)
				{
					GameObject[] gameObject2 = GameObject.FindGameObjectsWithTag("noiseobject");
					NPoints = gameObject2;
					int n = 16;
					int n2 = 0;
					for (; n2 < gameObject2.Length; n2 += 1)
					{
						UnityEngine.Object.Destroy(NPoints[n2]);
						gameObject2 = NPoints;
						n += 4;
					}
				}
				StartCoroutine(cleaning());
			}
		}
	}

	public virtual IEnumerator cleaning()
	{
		yield return new WaitForSeconds(15f);
		StartCoroutine(gameController.GetComponent<furnitureControlls>().cleanUp());
	}

	public virtual IEnumerator resetLockedDoorSee()
	{
		yield return new WaitForSeconds(0.5f);
		stopSeeLockedDoor = false;
	}

	public void disableHeadFollow()
	{
		boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
		PlayerEscaped = true;
		PlayerDead = true;
	}

	public void disableOnlyHeadFollow()
	{
		boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
	}

	public EnemyAIGranny()
	{
		offScreenDot = 0.8f;
		waypointStart = true;
		timerOnOff = true;
	}
}
