// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.FirstPerson;
using com.ootii.Actors.BoneControllers;
using static PortHelpers;

public partial class EnemyAIGrandpa
{
	public virtual void Start()
	{
		LookAtMotor lookAtMotor = boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		lookAtMotor._TargetTransform = playerPos;
		lookAtMotor.IsEnabled = false;
		float num = number;
		Sleepingtimer = Sleepingtime;
		target = nav4;
		GrannyGonnaSmack = false;
		hitByGun = false;
		getStunned = false;
		waypointStop = true;
		if (num == 1f || num == 2f)
		{
			target = GameObject.Find("granpaNav1").transform;
		}
		if (number == 3f || number == 4f)
		{
			target = GameObject.Find("granpaNav2").transform;
		}
		if (number == 5f || number == 6f)
		{
			target = GameObject.Find("granpaNav3").transform;
		}
		if (number == 7f || number == 8f)
		{
			target = GameObject.Find("granpaNav4").transform;
		}
		if (number == 9f || number == 10f)
		{
			target = GameObject.Find("granpaNav5").transform;
		}
		if (number == 11f || number == 12f)
		{
			target = GameObject.Find("granpaNav6").transform;
		}
		if (number == 13f || number == 14f)
		{
			target = GameObject.Find("granpaNav7").transform;
		}
		if (number == 15f || number == 16f)
		{
			target = GameObject.Find("granpaNav8").transform;
		}
		if (number == 17f || number == 18f)
		{
			target = GameObject.Find("granpaNav9").transform;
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
		playerSeePoint = GameObject.Find("PlayerSee").transform;
		playerPos = GameObject.Find("Main Camera").transform;
		nav1 = GameObject.Find("granpaNav1").transform;
		nav2 = GameObject.Find("granpaNav2").transform;
		nav3 = GameObject.Find("granpaNav3").transform;
		nav4 = GameObject.Find("granpaNav4").transform;
		nav5 = GameObject.Find("granpaNav5").transform;
		nav6 = GameObject.Find("granpaNav6").transform;
		nav7 = GameObject.Find("granpaNav7").transform;
		nav8 = GameObject.Find("granpaNav8").transform;
		nav9 = GameObject.Find("granpaNav9").transform;
		navComponent.speed = walkSpeed;
		walkAnimSpeed = navComponent.speed * 0.5f;
		if (PlayerPrefs.GetInt("DifficultyData") == 0)
		{
			grannysFollowSpeed = 2.5f;
			grannysAnimFollowSpeed = 1.25f;
			howLongFollow = 6f;
			beforeShootTime = 1.5f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 1)
		{
			grannysFollowSpeed = 3.8f;
			grannysAnimFollowSpeed = 1.9f;
			howLongFollow = 8f;
			beforeShootTime = 1.2f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 2)
		{
			grannysFollowSpeed = 5f;
			grannysAnimFollowSpeed = 2.5f;
			howLongFollow = 10f;
			beforeShootTime = 0.7f;
		}
		else if (PlayerPrefs.GetInt("DifficultyData") == 3)
		{
			grannysFollowSpeed = 8.5f;
			grannysAnimFollowSpeed = 4.25f;
			howLongFollow = 12f;
			beforeShootTime = 0.6f;
		}
		if (PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			navComponent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			grannysFollowSpeed = 4f;
			grannysAnimFollowSpeed = 2f;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 1)
		{
			navComponent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
			grannysFollowSpeed = 4f;
			grannysAnimFollowSpeed = 2f;
		}
		if (PlayerPrefs.GetInt("grannygrampsboth") == 2)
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
		GameObject teddyMusicHolder2 = default;
		GameObject grannyHuntMusicHolderNightmare = default;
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
		GameObject grannyHuntMusicHolderNightmare2 = default;
		float num10 = default;
		GameObject grannyHuntMusicHolderNightmare3 = default;
		float num11 = default;
		Vector3 velocity3 = default;
		Vector3 zero2 = default;
		Animation animation2 = default;
		string text2 = default;
		RaycastHit hit = default;
		Vector3 velocity4 = default;
		Vector3 zero3 = default;
		Animation animation3 = default;
		string text3 = default;
		AnimationState item = default;
		float num12 = default;
		Vector3 velocity5 = default;
		Vector3 zero4 = default;
		Animation animation4 = default;
		string text4 = default;
		Vector3 velocity6 = default;
		Vector3 zero5 = default;
		Animation animation5 = default;
		string text5 = default;
		AnimationState item2 = default;
		float num13 = default;
		Vector3 velocity7 = default;
		Vector3 zero6 = default;
		Animation animation6 = default;
		string text6 = default;
		Vector3 velocity8 = default;
		Vector3 zero7 = default;
		Animation animation7 = default;
		string text7 = default;
		bool granpaWillShoot2 = default;
		AnimationState item3 = default;
		float num14 = default;
		Vector3 velocity9 = default;
		Vector3 zero8 = default;
		Animation animation8 = default;
		string text8 = default;
		Vector3 velocity10 = default;
		Vector3 zero9 = default;
		Animation animation9 = default;
		string text9 = default;
		float num15 = default;
		AnimationState item4 = default;
		float num16 = default;
		bool flag2 = default;
		float num17 = default;
		Transform transform2 = default;
		Transform transform3 = default;
		GameObject grannyHuntMusicHolderNightmare4 = default;
		GameObject grannyHuntMusicHolderNightmare5 = default;
		if (PlayerPrefs.GetInt("DifficultyData") != 4)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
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
							redEyes.SetActive(false);
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
							if (!grannyIsFollow)
							{
								GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
							}
						}
					}
				}
				else
				{
					redEyes.SetActive(true);
					grannyEyeColorTimerOn = true;
					teddyMusicHolder2 = teddyMusicHolder;
					grannyEyeColorTimer = 0f;
					teddyMusicHolder2.GetComponent<fadeUpDownTeddyMusic>().startFade = true;
					if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
						{
							GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = true;
							grannyHuntMusicHolderNightmare = GrannyHuntMusicHolderNightmare;
							goto LAB_1023f39f;
						}
					}
					else
					{
						if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
						{
							GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = true;
							grannyHuntMusicHolderNightmare = GrannyHuntMusicHolder;
							goto LAB_1023f39f;
						}
						goto LAB_1023f39f_e3;
					}
					goto LAB_1023f39f_e4;
				LAB_1023f39f:;
					grannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().startFade = true;
				LAB_1023f39f_e3:;
				LAB_1023f39f_e4:;
				}
			}
		}
		if (playerGetCaught)
		{
			transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, target.position - transform.position, Time.deltaTime * speed, 0f));
		}
		if (grannyGetPlayer || monsterGetPlayer || slendrinaGetPlayer)
		{
			navComponent.speed = 0f;
			animationHolder.GetComponent<Animation>().CrossFade("idle");
		}
		if (!hitByGun && !getStunned)
		{
			if (target)
			{
				distanceWaypoint = Vector3.Distance(target.position, transform.position);
			}
			distance = Vector3.Distance(playerPos.position, granpaEye.transform.position);
		}
		if (target == null)
		{
			target = nav1;
		}
		if (!playerGetCaught && !PlayerEscaped && !PlayerDead && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !getStunned)
		{
			if (!granpaSleeping)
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
						if (num2 < 40f)
						{
							goto LAB_1023faf8;
						}
						flag = 41f < num2;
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
							number = (float)UnityEngine.Random.Range(1, 19);
							newNav();
						}
					}
				}
			}
		LAB_1023faf8:;
			if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
			{
				if (!playerGetCaught && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !hitByGun && !getStunned)
				{
					GrannyMoving = true;
					if (!startWalk)
					{
						if (!grannyIsFollow)
						{
							if (!grannySeeDoor && !grannySeeLockedDoor && !granpaWillShoot && stopWalk)
							{
								stopWalk = false;
								animationHolder.GetComponent<Animation>().CrossFade("walk");
								animationHolder.GetComponent<Animation>()["walk"].speed = walkAnimSpeed;
								navComponent.speed = walkSpeed;
							}
						}
						else if (seePlayer)
						{
							if (!granpaSeeSound)
							{
								granpaSeeSound = true;
								grannySounds.GetComponent<GrannySounds>().grannySkrattar();
							}
							if (!granpaWillShoot && stopWalk)
							{
								stopWalk = false;
								animationHolder.GetComponent<Animation>().CrossFade("walk");
								animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
								navComponent.stoppingDistance = 2f;
							}
						}
					}
				}
				safeTimerStandStill = 0f;
			}
			else if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
			{
				if (!hitByGun && !getStunned)
				{
					startWalk = false;
					GrannyMoving = false;
					if (!stopWalk && (Seq(stopWalk = true) && !attackingPlayer && !GrannySearch) && !huntPlayer)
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
								goto LAB_1023fdac;
							}
							if (9.9999994e-11f <= (navComponent2.velocity - Vector3.zero).sqrMagnitude || granpaWillShoot)
							{
								goto LAB_1023fe46;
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
							goto LAB_1023fdac;
						}
						goto LAB_1023fdac_e5;
					LAB_1023fdac:;
						num6 = num3;
						num7 = num4;
						zero = Vector3.zero;
						if (9.9999994e-11f <= (num7 - zero.y) * (num7 - zero.y) + (num6 - zero.x) * (num6 - zero.x) + (num5 - zero.z) * (num5 - zero.z) || granpaWillShoot)
						{
							goto LAB_1023fe46;
						}
						animation = animationHolder.GetComponent<Animation>();
						text = "search";
					LAB_1023fdac_e5:;
						animation.CrossFade(text);
					}
				}
			LAB_1023fe46:;
				if (PlayerPrefs.GetInt("DifficultyData") != 4)
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") != 1 && !granpaSleeping)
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
						goto LAB_1024027a;
					}
					navComponent3 = navComponent;
					num9 = 1.2f;
					goto LAB_10240265;
				}
				else
				{
					goto LAB_1024027a;
				}
			LAB_1024027a:;
				if (target == player)
				{
					if (!playerHukaKnapp.GetComponent<playerCrawl>().PlayerHukarSig || !playerHiding)
					{
						goto LAB_10240332;
					}
					navComponent3 = navComponent;
					num9 = 1f;
					goto LAB_10240265;
				}
			LAB_10240332:;
				if (target == player)
				{
					if (!playerHukaKnapp.GetComponent<playerCrawl>().PlayerHukarSig && playerHiding)
					{
						navComponent3 = navComponent;
						num9 = 1f;
						goto LAB_10240265;
					}
				}
				navComponent.stoppingDistance = 1.5f;
				attackDistance = 3.5f;
				goto LAB_10240265_e6;
			LAB_10240265:;
				navComponent3.stoppingDistance = num9;
				attackDistance = 4f;
			LAB_10240265_e6:;
				navComponent.destination = target.position;
				if (!playerGetCaught && !hitByGun && !getStunned)
				{
					navComponent.destination = target.position;
					if (!seePlayer && !grannyIsFollow && !GrannySearching)
					{
						if (!navComponent.pathPending)
						{
							if (navComponent.remainingDistance <= navComponent.stoppingDistance)
							{
								if (navComponent.hasPath)
								{
									if (navComponent.velocity.sqrMagnitude != 0f)
									{
										goto LAB_1024089c;
									}
								}
								if (target == nav9)
								{
									if (PlayerPrefs.GetInt("DifficultyData") == 4 || PlayerPrefs.GetInt("grannygrampsboth") == 1)
									{
										grannyHearObject = false;
										number = (float)UnityEngine.Random.Range(1, 9);
										if (grannyHearPlayer)
										{
											if (grannyHearObject)
											{
												goto LAB_1024089c;
											}
										}
										goto LAB_10240891;
									}
									granpaSleeping = true;
									SleepingGranpa.SetActive(true);
									grannyDisaper.SetActive(false);
									safeTimer = 0f;
								}
								else
								{
									if (target == nav3)
									{
										number = (float)UnityEngine.Random.Range(7, 19);
										if (!grannyHearPlayer || !grannyHearObject)
										{
											goto LAB_10240891;
										}
									}
									else
									{
										if (target == nav2)
										{
											grannyHearObject = false;
											number = (float)UnityEngine.Random.Range(5, 19);
											if (grannyHearPlayer)
											{
												if (grannyHearObject)
												{
													goto LAB_1024089c;
												}
												goto LAB_10240891;
											}
											goto LAB_10240891;
										}
										else if (waypointStart && !waypointStop)
										{
											navComponent.stoppingDistance = 2f;
											waypointStop = true;
											waypointStart = false;
											timer = 0f;
											if (!granpaWillShoot)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
											}
											if (target.name == "TempNavObjectsGranpa(Clone)")
											{
												startTimerSearch = true;
												GrannySearching = true;
											}
											if (target.name == "TempNav(Clone)")
											{
												startTimerSearch = true;
												GrannySearching = true;
											}
										}
										goto LAB_10240891_e8;
									}
									goto LAB_10240891_e9;
								}
								goto LAB_10240891_e10;
							LAB_10240891:;
								newNav();
							LAB_10240891_e8:;
							LAB_10240891_e9:;
							LAB_10240891_e10:;
							}
						}
					}
				}
			}
		}
	LAB_1024089c:;
		if (granpaSleeping)
		{
			Sleepingtimer -= Time.deltaTime;
			if (hitByGun || getStunned)
			{
				Sleepingtimer = Sleepingtime;
			}
			if (!playerGetCaught && !grannyGetPlayer)
			{
				if (!player.GetComponent<FPSControllerNEW>().playerCaught && !monsterGetPlayer && !slendrinaGetPlayer && !PlayerEscaped && !PlayerDead && !playerHaveTeddy)
				{
					goto LAB_102409ee;
				}
			}
			if (!hitByGun && !getStunned)
			{
				Sleepingtimer = Sleepingtime;
				grannyHearObject = false;
				SleepingGranpa.SetActive(false);
				grannyDisaper.SetActive(true);
				Sleepingtimer = 0f;
			}
		}
	LAB_102409ee:;
		if (Sleepingtimer <= 0f && (!hitByGun || !playerGetCaught))
		{
			granpaSleeping = false;
			Sleepingtimer = Sleepingtime;
			grannyHearObject = false;
			SleepingGranpa.SetActive(false);
			grannyDisaper.SetActive(true);
			number = (float)UnityEngine.Random.Range(1, 9);
			if (!grannyHearPlayer || !grannyHearObject)
			{
				newNav();
			}
		}
		if (waypointStop && !hitByGun && !getStunned && !startTimerSearch && (!grannyHearObject || !grannyHearPlayer))
		{
			timer = Time.deltaTime + timer;
		}
		if (10f <= timer && !hitByGun && !getStunned)
		{
			waypointStop = false;
			waypointStart = true;
			timer = 0f;
			navComponent.stoppingDistance = 2f;
			if (!grannyIsFollow)
			{
				number = (float)UnityEngine.Random.Range(1, 19);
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
					if (PlayerPrefs.GetInt("grannygrampsboth") != 1 && !grannyLookUnderBed && !hitByGun && !getStunned)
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
								goto LAB_10240e32;
							}
						}
						goto LAB_10240e32_e13;
					}
				}
			}
			goto LAB_10240e32_e14;
		}
		else
		{
			if (hitByGun || getStunned)
			{
				goto LAB_10240e44;
			}
			grannyHearPlayer = false;
			grannyHearObject = false;
			timerSee = 0f;
			safeTimer = 0f;
			if (huntPlayer)
			{
				goto LAB_10240e44;
			}
			huntPlayer = true;
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
				{
					GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = true;
					grannyHuntMusicHolderNightmare2 = GrannyHuntMusicHolderNightmare;
					goto LAB_10240ddc;
				}
			}
			else
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
				{
					GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = true;
					grannyHuntMusicHolderNightmare2 = GrannyHuntMusicHolder;
					goto LAB_10240ddc;
				}
				goto LAB_10240ddc_e11;
			}
			goto LAB_10240ddc_e12;
		LAB_10240ddc:;
			grannyHuntMusicHolderNightmare2.GetComponent<fadeUpDownGrannyHunt>().startFade = true;
		LAB_10240ddc_e11:;
		LAB_10240ddc_e12:;
			if (!grannyIsFollow)
			{
				goto LAB_10240e32;
			}
			goto LAB_10240e51;
		}
	LAB_10240e51:;
		if (!hitByGun && !getStunned)
		{
			if (!seePlayer)
			{
				seePlayerTimer = true;
				beforeShootTimer = 0f;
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
		goto LAB_10240e32_e15;
	LAB_10240e32:;
		grannyIsFollow = true;
		followPlayer();
	LAB_10240e32_e13:;
	LAB_10240e32_e14:;
	LAB_10240e44:;
		if (grannyIsFollow)
		{
			goto LAB_10240e51;
		}
	LAB_10240e32_e15:;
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
					if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
					{
						GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
						if (!GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
						{
							grannyHuntMusicHolderNightmare3 = GrannyHuntMusicHolderNightmare;
							goto LAB_10241166;
						}
					}
				}
				else
				{
					if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
					{
						GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
						if (!GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
						{
							grannyHuntMusicHolderNightmare3 = GrannyHuntMusicHolder;
							goto LAB_10241166;
						}
						goto LAB_10241166_e17;
					}
					goto LAB_10241166_e18;
				}
				goto LAB_10241166_e19;
			LAB_10241166:;
				grannyHuntMusicHolderNightmare3.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
			LAB_10241166_e17:;
			LAB_10241166_e18:;
			LAB_10241166_e19:;
				timerSee = 0f;
				safeTimer = 0f;
				startTimerSearch = true;
				GrannySearching = true;
				navComponent.stoppingDistance = 2f;
				boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			}
		}
		if (startTimerSearch && !playerGetCaught && !PlayerEscaped && !PlayerDead && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !granpaSleeping && !hitByGun && !getStunned)
		{
			if (GrannySearching)
			{
				navComponent.speed = 0f;
				if (!GrannySearch)
				{
					if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f && !granpaWillShoot)
					{
						animationHolder.GetComponent<Animation>().CrossFade("search");
					}
				}
			}
			num11 = Time.deltaTime + timerSearch;
			timerSearch = num11;
			if (8f <= num11)
			{
				velocity3 = navComponent.velocity;
				zero2 = Vector3.zero;
				if (!granpaWillShoot)
				{
					if (9.9999994e-11f <= (velocity3 - zero2).sqrMagnitude)
					{
						animation2 = animationHolder.GetComponent<Animation>();
						text2 = "walk";
					}
					else
					{
						animation2 = animationHolder.GetComponent<Animation>();
						text2 = "idle";
					}
					animation2.CrossFade(text2);
				}
				animationHolder.GetComponent<Animation>()["walk"].speed = walkAnimSpeed;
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
					number = (float)UnityEngine.Random.Range(1, 19);
					if (!grannyHearPlayer || !grannyHearObject)
					{
						grannySounds.GetComponent<GrannySounds>().startGrannySound();
						newNav();
					}
				}
			}
		}
		if (PlayerPrefs.GetInt("DifficultyData") != 4)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 1 && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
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
							goto LAB_1024326c;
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
							if (!granpaWillShoot)
							{
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
						}
						if (2f <= seeClosedDoorTimer)
						{
							hit.collider.gameObject.GetComponent<Animation>().Play("HouseDoorOpen");
							if (!grannyIsFollow)
							{
								if (!granpaWillShoot)
								{
									navComponent.speed = walkSpeed;
								}
								velocity4 = navComponent.velocity;
								zero3 = Vector3.zero;
								if (!granpaWillShoot)
								{
									if (9.9999994e-11f <= (velocity4 - zero3).sqrMagnitude)
									{
										animation3 = animationHolder.GetComponent<Animation>();
										text3 = "walk";
									}
									else
									{
										animation3 = animationHolder.GetComponent<Animation>();
										text3 = "idle";
									}
									animation3.CrossFade(text3);
								}
								item = animationHolder.GetComponent<Animation>()["walk"];
								num12 = walkAnimSpeed;
							}
							else
							{
								if (!granpaWillShoot)
								{
									navComponent.speed = grannysFollowSpeed;
								}
								velocity5 = navComponent.velocity;
								zero4 = Vector3.zero;
								if (!granpaWillShoot)
								{
									if (9.9999994e-11f <= (velocity5 - zero4).sqrMagnitude)
									{
										animation4 = animationHolder.GetComponent<Animation>();
										text4 = "walk";
									}
									else
									{
										animation4 = animationHolder.GetComponent<Animation>();
										text4 = "idle";
									}
									animation4.CrossFade(text4);
								}
								item = animationHolder.GetComponent<Animation>()["walk"];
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
											if (!granpaWillShoot)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
											}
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
												if (!granpaWillShoot)
												{
													navComponent.speed = walkSpeed;
												}
												velocity6 = navComponent.velocity;
												zero5 = Vector3.zero;
												if (!granpaWillShoot)
												{
													if (9.9999994e-11f <= (velocity6 - zero5).sqrMagnitude)
													{
														animation5 = animationHolder.GetComponent<Animation>();
														text5 = "walk";
													}
													else
													{
														animation5 = animationHolder.GetComponent<Animation>();
														text5 = "idle";
													}
													animation5.CrossFade(text5);
												}
												item2 = animationHolder.GetComponent<Animation>()["walk"];
												num13 = walkAnimSpeed;
											}
											else
											{
												if (!granpaWillShoot)
												{
													navComponent.speed = grannysFollowSpeed;
												}
												velocity7 = navComponent.velocity;
												zero6 = Vector3.zero;
												if (!granpaWillShoot)
												{
													if (9.9999994e-11f <= (velocity7 - zero6).sqrMagnitude)
													{
														animation6 = animationHolder.GetComponent<Animation>();
														text6 = "walk";
													}
													else
													{
														animation6 = animationHolder.GetComponent<Animation>();
														text6 = "idle";
													}
													animation6.CrossFade(text6);
												}
												item2 = animationHolder.GetComponent<Animation>()["walk"];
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
									goto LAB_1024326c;
								}
							}
						}
						if (hit.collider.gameObject.tag == "gardeclosed")
						{
							grannySeeDoor = true;
							grannyNOTSeeDoor = false;
							if (grannyIsFollow)
							{
								if (seePlayer)
								{
									goto LAB_102428c3;
								}
								if (playerHiding)
								{
									navComponent.speed = 0f;
									seeClosedDoorTimer = Time.deltaTime + seeClosedDoorTimer;
									if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f && !granpaWillShoot)
									{
										animationHolder.GetComponent<Animation>().CrossFade("idle");
									}
									if (2f <= seeClosedDoorTimer)
									{
										hit.collider.gameObject.GetComponent<Animation>().Play("openGardedoor");
										velocity8 = navComponent.velocity;
										zero7 = Vector3.zero;
										if (!granpaWillShoot)
										{
											if (9.9999994e-11f <= (velocity8 - zero7).sqrMagnitude)
											{
												animation7 = animationHolder.GetComponent<Animation>();
												text7 = "walk";
											}
											else
											{
												animation7 = animationHolder.GetComponent<Animation>();
												text7 = "idle";
											}
											animation7.CrossFade(text7);
										}
										if (!grannyIsFollow)
										{
											if (!granpaWillShoot)
											{
												navComponent.speed = walkSpeed;
											}
											granpaWillShoot2 = granpaWillShoot;
											if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
											{
												if (!granpaWillShoot2)
												{
													animationHolder.GetComponent<Animation>().CrossFade("walk");
												}
												item3 = animationHolder.GetComponent<Animation>()["walk"];
												num14 = walkAnimSpeed;
												goto LAB_10242dc8;
											}
											goto LAB_102426f6;
										}
										else
										{
											if (!granpaWillShoot)
											{
												navComponent.speed = grannysFollowSpeed;
											}
											granpaWillShoot2 = granpaWillShoot;
											if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f)
											{
												goto LAB_102426f6;
											}
											if (!granpaWillShoot2)
											{
												animationHolder.GetComponent<Animation>().CrossFade("walk");
											}
											item3 = animationHolder.GetComponent<Animation>()["walk"];
											num14 = grannysAnimFollowSpeed;
											goto LAB_10242dc8;
										}
									}
									goto LAB_10242dc8_e29;
								}
								goto LAB_10242dc8_e30;
							}
							goto LAB_10242dc8_e31;
						}
						else
						{
							if (hit.collider.gameObject.tag == "luckalclosed")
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
											if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f && !granpaWillShoot)
											{
												animationHolder.GetComponent<Animation>().CrossFade("idle");
											}
											if (2f <= seeClosedDoorTimer)
											{
												hit.collider.gameObject.GetComponent<Animation>().Play("luckaLopen");
												velocity9 = navComponent.velocity;
												zero8 = Vector3.zero;
												if (!granpaWillShoot)
												{
													if (9.9999994e-11f <= (velocity9 - zero8).sqrMagnitude)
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
												}
												if (!grannyIsFollow)
												{
													if (!granpaWillShoot)
													{
														navComponent.speed = walkSpeed;
													}
													granpaWillShoot2 = granpaWillShoot;
													if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
													{
														if (!granpaWillShoot2)
														{
															animationHolder.GetComponent<Animation>().CrossFade("Walk");
															item3 = animationHolder.GetComponent<Animation>()["walk"];
															num14 = walkAnimSpeed;
															goto LAB_10242dc8;
														}
														item3 = animationHolder.GetComponent<Animation>()["walk"];
														num14 = walkAnimSpeed;
														goto LAB_10242dc8;
													}
												}
												else
												{
													if (!granpaWillShoot)
													{
														navComponent.speed = grannysFollowSpeed;
													}
													granpaWillShoot2 = granpaWillShoot;
													if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
													{
														if (!granpaWillShoot2)
														{
															animationHolder.GetComponent<Animation>().CrossFade("Walk");
														}
														item3 = animationHolder.GetComponent<Animation>()["walk"];
														num14 = grannysAnimFollowSpeed;
														goto LAB_10242dc8;
													}
												}
												goto LAB_102426f6;
											}
										}
										goto LAB_10242de3;
									}
									goto LAB_102428c3;
								}
								goto LAB_102428c3_e25;
							}
							else if (!grannyNOTSeeDoor)
							{
								grannySeeDoor = false;
								grannyNOTSeeDoor = true;
								grannySeeLockedDoor = false;
								stopSeeLockedDoor = false;
								if (!grannyIsFollow)
								{
									if (!granpaWillShoot)
									{
										navComponent.speed = walkSpeed;
									}
									velocity10 = navComponent.velocity;
									zero9 = Vector3.zero;
									if (!granpaWillShoot)
									{
										if (9.9999994e-11f <= (velocity10 - zero9).sqrMagnitude)
										{
											animation9 = animationHolder.GetComponent<Animation>();
											text9 = "walk";
										}
										else
										{
											animation9 = animationHolder.GetComponent<Animation>();
											text9 = "idle";
										}
										animation9.CrossFade(text9);
									}
									animationHolder.GetComponent<Animation>()["walk"].speed = walkAnimSpeed;
								}
								else
								{
									if (!granpaWillShoot)
									{
										navComponent.speed = grannysFollowSpeed;
									}
									if (!granpaWillShoot)
									{
										animationHolder.GetComponent<Animation>().CrossFade("walk");
									}
									animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
								}
							}
							goto LAB_102428c3_e26;
						}
					LAB_10242dc8:;
						item3.speed = num14;
						goto LAB_102426f6_e20;
					LAB_10242dc8_e29:;
						goto LAB_102426f6_e21;
					LAB_10242dc8_e30:;
						goto LAB_102426f6_e22;
					LAB_10242dc8_e31:;
						goto LAB_102426f6_e23;
					LAB_102428c3:;
						seePlayerTimer = false;
						timerSee = 0f;
						safeTimer = 0f;
					LAB_102428c3_e25:;
					LAB_102428c3_e26:;
						goto LAB_102426f6_e24;
					LAB_102426f6:;
						if (!granpaWillShoot2)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
					LAB_102426f6_e20:;
						seeClosedDoorTimer = 0f;
					LAB_102426f6_e21:;
					LAB_102426f6_e22:;
					LAB_10242de3:;
						seePlayerTimer = true;
					LAB_102426f6_e23:;
					LAB_102426f6_e24:;
					}
				}
			}
		}
	LAB_1024326c:;
		if (Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hit, 5f))
		{
			if (hit.collider.gameObject.tag == "grus" && !walkingWater)
			{
				animationHolder.GetComponent<GranpaFootstep>().walkGrus = true;
				animationHolder.GetComponent<GranpaFootstep>().walkFloor = false;
				animationHolder.GetComponent<GranpaFootstep>().walkWater = false;
			}
			if (hit.collider.gameObject.tag == "floor")
			{
				if (!walkingWater)
				{
					animationHolder.GetComponent<GranpaFootstep>().walkGrus = false;
					animationHolder.GetComponent<GranpaFootstep>().walkFloor = true;
					animationHolder.GetComponent<GranpaFootstep>().walkWater = false;
					goto LAB_102435c3;
				}
			}
			else
			{
				goto LAB_102435c3;
			}
			goto LAB_102435c3_e33;
		LAB_102435c3:;
			if (!walkingWater)
			{
				goto LAB_1024370e;
			}
		LAB_102435c3_e33:;
			animationHolder.GetComponent<GranpaFootstep>().walkGrus = false;
			animationHolder.GetComponent<GranpaFootstep>().walkFloor = false;
			animationHolder.GetComponent<GranpaFootstep>().walkWater = true;
		}
	LAB_1024370e:;
		if (gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon)
		{
			if (shootDistance <= distance || distance <= attackDistance || playerGetCaught)
			{
				if (!animationHolder.GetComponent<Animation>().IsPlaying("shootGun"))
				{
					granpaWillShoot = false;
				}
			}
			else if (grannyIsFollow && !playerHidingNotTouch && timerSee == 0f && seePlayer)
			{
				num15 = Time.deltaTime + beforeShootTimer;
				beforeShootTimer = num15;
				if (beforeShootTime < num15)
				{
					granpaWillShoot = true;
					if (!grannyLookUnderBed && !hitByGun && !getStunned && !playerGetCaught && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
					{
						animationHolder.GetComponent<Animation>().CrossFade("shootGun");
						if (PlayerPrefs.GetInt("DifficultyData") == 0)
						{
							item4 = animationHolder.GetComponent<Animation>()["shootGun"];
							num16 = 0.7f;
							goto LAB_10243a3e;
						}
						else
						{
							if (PlayerPrefs.GetInt("DifficultyData") == 1)
							{
								item4 = animationHolder.GetComponent<Animation>()["shootGun"];
								num16 = 0.8f;
								goto LAB_10243a3e;
							}
							if (PlayerPrefs.GetInt("DifficultyData") == 2)
							{
								item4 = animationHolder.GetComponent<Animation>()["shootGun"];
								num16 = 1f;
								goto LAB_10243a3e;
							}
							if (PlayerPrefs.GetInt("DifficultyData") == 3)
							{
								item4 = animationHolder.GetComponent<Animation>()["shootGun"];
								num16 = 1.2f;
								goto LAB_10243a3e;
							}
						}
						goto LAB_10243a3e_e34;
					LAB_10243a3e:;
						item4.speed = num16;
					LAB_10243a3e_e34:;
						navComponent.speed = 0f;
						beforeShootTimer = 0f;
					}
				}
			}
			if (grannyIsFollow)
			{
				if (distance <= shootDistance || playerHidingNotTouch)
				{
					goto LAB_10243af3;
				}
				else
				{
					if (timerSee != 0f)
					{
						if (!grannyIsFollow)
						{
							goto LAB_10243ba1;
						}
						goto LAB_10243af3;
					}
					goto LAB_10243b63;
				}
			LAB_10243b63:;
				flag2 = animationHolder.GetComponent<Animation>().IsPlaying("shootGun");
				goto LAB_10243af3_e35;
			LAB_10243af3:;
				if (distance <= shootDistance)
				{
					if (shootDistance <= distance || playerHidingNotTouch)
					{
						goto LAB_10243ba1;
					}
					goto LAB_10243b63;
				}
				if (playerHidingNotTouch)
				{
					if (!grannyIsFollow)
					{
						goto LAB_10243ba1;
					}
					if (shootDistance <= distance || playerHidingNotTouch)
					{
						goto LAB_10243ba1;
					}
					goto LAB_10243b63;
				}
				flag2 = animationHolder.GetComponent<Animation>().IsPlaying("shootGun");
			LAB_10243af3_e35:;
				if (!flag2)
				{
					granpaWillShoot = false;
				}
			}
		}
	LAB_10243ba1:;
		if (attackDistance <= distance || !seePlayer || playerHidingNotTouch)
		{
			beforeHitTimer = 0f;
			goto LAB_10243d40;
		}
		else
		{
			if (!playerStandBed)
			{
				num17 = Time.deltaTime + beforeHitTimer;
				beforeHitTimer = num17;
				if (0.2f < num17 && !grannyLookUnderBed && !hitByGun && !getStunned)
				{
					if (playerGetCaught)
					{
						goto LAB_10244972;
					}
					if (!grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
					{
						playerGetCaught = true;
						dontHitPlayer = false;
						attackingPlayer = true;
						StartCoroutine(Playercaught());
						transform.LookAt(playerPos);
					}
				}
				goto LAB_10243d40;
			}
			if (grannyLookUnderBed || hitByGun || getStunned)
			{
				goto LAB_10243d40;
			}
			if (!playerGetCaught)
			{
				if (!grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer)
				{
					playerGetCaught = true;
					dontHitPlayer = false;
					attackingPlayer = true;
					StartCoroutine(Playercaught());
					transform.LookAt(playerPos);
				}
				goto LAB_10243d40;
			}
		}
		goto LAB_10243d40_e37;
	LAB_10243d40:;
		if (!playerGetCaught)
		{
			if (!grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !granpaSleeping && !hitByGun && !getStunned)
			{
				if (4f <= distanceWaypoint)
				{
					goto LAB_10244415;
				}
				else
				{
					if (!playerHidingUnderBed)
					{
						goto LAB_1024441e;
					}
					if (!grannyIsFollow)
					{
						goto LAB_10244415;
					}
					if (!grannyLookUnderBed)
					{
						if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude && !granpaWillShoot)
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
						playerGetCaught = true;
						granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
						granny.GetComponent<EnemyAIGranny>().playerGetCaught = true;
						animationHolder.GetComponent<Animation>().CrossFade("underbed");
						animationHolder.GetComponent<Animation>()["underbed"].speed = 1.25f;
						grannyLookUnderBed = true;
						timerBed = 0f;
						safeTimer = 0f;
						allBedButtons.SetActive(false);
						if (hidingUnderBed1)
						{
							bedCam1.GetComponent<bedEyes>().lookAtGranpa = true;
							if (!soundPlaying)
							{
								soundPlaying = true;
								soundHolder1.GetComponent<soundEffectsBeds>().playerCaught();
							}
						}
						if (hidingUnderBed2)
						{
							bedCam2.GetComponent<bedEyes2>().lookAtGranpa = true;
							if (!soundPlaying)
							{
								soundPlaying = true;
								soundHolder2.GetComponent<soundEffectsBeds>().playerCaught();
							}
						}
						if (hidingUnderBed3)
						{
							bedCam3.GetComponent<bedEyes3>().lookAtGranpa = true;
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
				goto LAB_10244415_e38;
			LAB_10244415:;
				if (!playerHidingUnderBed)
				{
					goto LAB_1024441e;
				}
				goto LAB_1024441e_e39;
			LAB_1024441e:;
				if (grannyIsFollow)
				{
					followPlayer();
				}
			LAB_1024441e_e39:;
			LAB_10244415_e38:;
				if (grannyHearPlayer && !seePlayer && !grannyIsFollow)
				{
					target = GameObject.Find("TempNav(Clone)").transform;
					if (!grannySeeDoor && !grannySeeLockedDoor)
					{
						navComponent.speed = grannysFollowSpeed;
					}
					animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
					grannyHearObject = false;
				}
				if (grannyHearObject && !seePlayer && !grannyIsFollow)
				{
					if (GameObject.Find("TempNavObjectsGranpa(Clone)Old"))
					{
						if (GameObject.Find("TempNavObjectsGranpa(Clone)"))
						{
							transform2 = GameObject.Find("TempNavObjectsGranpa(Clone)").transform;
							goto LAB_102445f6;
						}
						transform2 = nav9;
						goto LAB_102445f6;
					}
					else if (GameObject.Find("TempNavObjectsGranpa(Clone)"))
					{
						transform2 = GameObject.Find("TempNavObjectsGranpa(Clone)").transform;
						goto LAB_102445f6;
					}
					goto LAB_102445f6_e40;
				LAB_102445f6:;
					target = transform2;
				LAB_102445f6_e40:;
					if (GameObject.Find("GrannyGranpaHearObj(Clone)Old"))
					{
						if (GameObject.Find("GrannyGranpaHearObj(Clone)"))
						{
							transform3 = GameObject.Find("GrannyGranpaHearObj(Clone)").transform;
							goto LAB_1024468c;
						}
						transform3 = nav9;
						goto LAB_1024468c;
					}
					else if (GameObject.Find("GrannyGranpaHearObj(Clone)"))
					{
						transform3 = GameObject.Find("GrannyGranpaHearObj(Clone)").transform;
						goto LAB_1024468c;
					}
					goto LAB_1024468c_e41;
				LAB_1024468c:;
					target = transform3;
				LAB_1024468c_e41:;
					if (!grannySeeDoor && !grannySeeLockedDoor)
					{
						navComponent.speed = grannysFollowSpeed;
					}
					animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
					grannyHearPlayer = false;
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
				}
				GrannyDecisions();
			}
			if (playerNearGranny && !playerGetCaught && !PlayerEscaped && !PlayerDead && !grannyGetPlayer && !monsterGetPlayer && !slendrinaGetPlayer && !granpaSleeping && !playerHiding)
			{
				transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, playerPos.position - transform.position, Time.deltaTime * speed, 0f));
			}
		}
	LAB_10243d40_e37:;
	LAB_10244972:;
		if (hitByGun)
		{
			if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
				{
					GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
					if (!GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
					{
						GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
						if (!ragdollSpawn)
						{
							gameController.GetComponent<granpaRestartReal>().granpaRagdollSpawn = true;
							ragdollSpawn = true;
							navComponent.speed = 0f;
							grannyHitByGun();
							huntPlayer = false;
							playerHaveTeddy = false;
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
							granpaWillShoot = false;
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
								if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
								{
									if (!granpaIsStunned && !hitByGun)
									{
										granpaIsStunned = true;
										shotgunHand.tag = "shotgungranpa";
										gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
										gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
										huntPlayer = false;
										boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
										playerHaveTeddy = false;
										teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
										granpaWillShoot = false;
									}
									return;
								}
							}
							GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
							if (GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
							{
								if (!granpaIsStunned && !hitByGun)
								{
									granpaIsStunned = true;
									shotgunHand.tag = "shotgungranpa";
									gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
									gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
									huntPlayer = false;
									boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
									playerHaveTeddy = false;
									teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
									granpaWillShoot = false;
								}
								return;
							}
							grannyHuntMusicHolderNightmare4 = GrannyHuntMusicHolderNightmare;
						}
						else
						{
							if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
							{
								if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
								{
									if (!granpaIsStunned && !hitByGun)
									{
										granpaIsStunned = true;
										shotgunHand.tag = "shotgungranpa";
										gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
										gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
										huntPlayer = false;
										boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
										playerHaveTeddy = false;
										teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
										granpaWillShoot = false;
									}
									return;
								}
							}
							GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
							if (GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
							{
								if (!granpaIsStunned && !hitByGun)
								{
									granpaIsStunned = true;
									shotgunHand.tag = "shotgungranpa";
									gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
									gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
									huntPlayer = false;
									boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
									playerHaveTeddy = false;
									teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
									granpaWillShoot = false;
								}
								return;
							}
							grannyHuntMusicHolderNightmare4 = GrannyHuntMusicHolder;
						}
						grannyHuntMusicHolderNightmare4.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
						if (!granpaIsStunned && !hitByGun)
						{
							granpaIsStunned = true;
							shotgunHand.tag = "shotgungranpa";
							gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
							gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
							huntPlayer = false;
							boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
							playerHaveTeddy = false;
							teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
							granpaWillShoot = false;
						}
						return;
					}
				}
			}
			else if (PlayerPrefs.GetInt("grannygrampsboth") == 0 || PlayerPrefs.GetInt("grannygrampsboth") == 2)
			{
				GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				if (!GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
				{
					GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
				}
			}
			if (!ragdollSpawn)
			{
				gameController.GetComponent<granpaRestartReal>().granpaRagdollSpawn = true;
				ragdollSpawn = true;
				navComponent.speed = 0f;
				grannyHitByGun();
				huntPlayer = false;
				playerHaveTeddy = false;
				teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
				granpaWillShoot = false;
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
				if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
				{
					if (!granpaIsStunned && !hitByGun)
					{
						granpaIsStunned = true;
						shotgunHand.tag = "shotgungranpa";
						gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
						gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
						huntPlayer = false;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						playerHaveTeddy = false;
						teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
						granpaWillShoot = false;
					}
					return;
				}
			}
			GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
			if (GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
			{
				if (!granpaIsStunned && !hitByGun)
				{
					granpaIsStunned = true;
					shotgunHand.tag = "shotgungranpa";
					gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
					gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
					huntPlayer = false;
					boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					playerHaveTeddy = false;
					teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
					granpaWillShoot = false;
				}
				return;
			}
			grannyHuntMusicHolderNightmare5 = GrannyHuntMusicHolderNightmare;
		}
		else
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 0)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 2)
				{
					if (!granpaIsStunned && !hitByGun)
					{
						granpaIsStunned = true;
						shotgunHand.tag = "shotgungranpa";
						gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
						gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
						huntPlayer = false;
						boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
						playerHaveTeddy = false;
						teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
						granpaWillShoot = false;
					}
					return;
				}
			}
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
			if (GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannyHunting)
			{
				if (!granpaIsStunned && !hitByGun)
				{
					granpaIsStunned = true;
					shotgunHand.tag = "shotgungranpa";
					gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
					gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
					huntPlayer = false;
					boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
					playerHaveTeddy = false;
					teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
					granpaWillShoot = false;
				}
				return;
			}
			grannyHuntMusicHolderNightmare5 = GrannyHuntMusicHolder;
		}
		grannyHuntMusicHolderNightmare5.GetComponent<fadeUpDownGrannyHunt>().startFade = false;
		if (!granpaIsStunned && !hitByGun)
		{
			granpaIsStunned = true;
			shotgunHand.tag = "shotgungranpa";
			gameController.GetComponent<granpaRestartReal>().GranpaIsStunned = true;
			gameController.GetComponent<granpaRestartReal>().stunnedTimer = 0f;
			huntPlayer = false;
			boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			playerHaveTeddy = false;
			teddyMusicHolder.GetComponent<fadeUpDownTeddyMusic>().startFade = false;
			granpaWillShoot = false;
		}
	}

	public virtual void playerFallDead()
	{
		playerGetCaught = true;
		navComponent.speed = 0f;
		if (!granpaWillShoot)
		{
			animationHolder.GetComponent<Animation>().CrossFade("idle");
		}
	}

	public virtual void grannyHitByGun()
	{
		GameObject grannyGoneEasyShotText2 = default;
		if (!gameController.GetComponent<playerDead>().endSceneRunning)
		{
			if (!granpaSleeping)
			{
				UnityEngine.Object.Instantiate(grannyForceRagdoll, transform.position, transform.rotation);
			}
			grannyDisaper.SetActive(false);
			gameObject.GetComponent<EnemyAIGrandpa>().enabled = false;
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
					if (grannyGetPlayer)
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
					if (grannyGetPlayer)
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
					if (grannyGetPlayer)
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
					if (grannyGetPlayer)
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

	public virtual void OnTriggerEnter(Collider other)
	{
		if (!granpaSleeping && !getStunned && !hitByGun)
		{
			if (PlayerPrefs.GetInt("DifficultyData") != 4)
			{
				if (PlayerPrefs.GetInt("grannygrampsboth") != 1)
				{
					if (other.gameObject.tag == "shotgun")
					{
						gameController.GetComponent<granpaRestartReal>().granpaHoldWeapon = true;
						shotgunHand.SetActive(true);
						UnityEngine.Object.Destroy(other.gameObject);
					}
				}
			}
		}
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (!hitByGun && !getStunned && !granpaSleeping)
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
		if (!granpaSleeping)
		{
			if (other.gameObject.tag == "Player")
			{
				GrannyGonnaSmack = false;
			}
		}
	}

	public virtual void GrannyDecisions()
	{
		if (hitByGun)
		{
			return;
		}
		if (getStunned)
		{
			return;
		}
		float num = distance;
		if (!grannyIsFollow)
		{
			if (num <= 6f)
			{
				return;
			}
			if (target == player)
			{
				return;
			}
			if (GrannyGonnaSmack)
			{
				return;
			}
		}
		else
		{
			if ((num < shootDistance && granpaWillShoot && !noRotate) || (num < attackDistance && seePlayer))
			{
				facePlayer();
				return;
			}
			if (num <= 6f)
			{
				return;
			}
		}
		playerNearGranny = false;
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

	public virtual IEnumerator Playercaught()
	{
		LookAtMotor lLookAt = default;
		if (grannyGetPlayer)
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
			if ((navComponent.velocity - Vector3.zero).sqrMagnitude < 9.9999994e-11f && !granpaWillShoot)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
			}
			player.GetComponent<playerCaught>().granpaTakePlayer = true;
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
		if (dontHitPlayer || PlayerPrefs.GetInt("grannygrampsboth") == 1 || PlayerPrefs.GetInt("DifficultyData") == 4)
		{
			if (!granpaWillShoot)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
			}
			navComponent.speed = 0f;
			yield break;
		}
		LookAtMotor lookAtMotor = boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>();
		lLookAt = lookAtMotor;
		lookAtMotor.IsEnabled = false;
		granny.GetComponent<EnemyAIGranny>().granpaGetPlayer = true;
		playerHukaKnapp.GetComponent<playerCrawl>().standUp();
		playerHukaKnappParent.SetActive(false);
		animationHolder.GetComponent<Animation>().CrossFade("attack");
		player.GetComponent<playerCaught>().granpaTakePlayer = true;
		player.GetComponent<FPSControllerNEW>().playerCaught = true;
		player.GetComponent<FPSControllerNEW>().PlayerIsFalling = false;
		player.GetComponent<FPSControllerNEW>().tempGravity = true;
		if (PlayerPrefs.GetInt("NightMareOnOff") == 1)
		{
			if (PlayerPrefs.GetInt("grannygrampsboth") != 0 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
			{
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
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().grannySmackPlayer = true;
				GrannyHuntMusicHolderNightmare.GetComponent<fadeUpDownGrannyHunt>().playerCaught = true;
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
		else if (PlayerPrefs.GetInt("grannygrampsboth") != 0 && PlayerPrefs.GetInt("grannygrampsboth") != 2)
		{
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
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grandpaHunting = false;
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().grannySmackPlayer = true;
			GrannyHuntMusicHolder.GetComponent<fadeUpDownGrannyHunt>().playerCaught = true;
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
		if (playerGetCaught)
		{
			return;
		}
		if (PlayerEscaped)
		{
			return;
		}
		if (PlayerDead)
		{
			return;
		}
		if (hitByGun)
		{
			return;
		}
		if (getStunned)
		{
			return;
		}
		if (!grannySeeDoor && !grannySeeLockedDoor && !granpaWillShoot)
		{
			navComponent.speed = grannysFollowSpeed;
		}
		navComponent.stoppingDistance = 2f;
		if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude)
		{
			if (granpaWillShoot)
			{
				animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
				target = playerSeePoint;
				startTimerSearch = false;
				GrannySearching = false;
				timerSearch = 0f;
				return;
			}
			animation = animationHolder.GetComponent<Animation>();
			text = "walk";
		}
		else
		{
			if (9.9999994e-11f <= (navComponent.velocity - Vector3.zero).sqrMagnitude || granpaWillShoot)
			{
				animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
				target = playerSeePoint;
				startTimerSearch = false;
				GrannySearching = false;
				timerSearch = 0f;
				return;
			}
			animation = animationHolder.GetComponent<Animation>();
			text = "idle";
		}
		animation.CrossFade(text);
		animationHolder.GetComponent<Animation>()["walk"].speed = grannysAnimFollowSpeed;
		target = playerSeePoint;
		startTimerSearch = false;
		GrannySearching = false;
		timerSearch = 0f;
	}

	public virtual void newNav()
	{
		if (!playerGetCaught && !PlayerEscaped && !PlayerDead && !hitByGun && !getStunned)
		{
			boneController.GetComponent<BoneController>().GetMotor<LookAtMotor>().IsEnabled = false;
			if (!granpaSleeping)
			{
				animationHolder.GetComponent<Animation>()["walk"].speed = walkAnimSpeed;
				if (!granpaWillShoot)
				{
					navComponent.speed = walkSpeed;
				}
				StartCoroutine(resetLockedDoorSee());
				grannyHearObject = false;
				waypointWaitTime = false;
				safeTimer = 0f;
				granpaSeeSound = false;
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
			}
		}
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

	public EnemyAIGrandpa()
	{
		offScreenDot = 0.8f;
		waypointStart = true;
		timerOnOff = true;
	}
}
