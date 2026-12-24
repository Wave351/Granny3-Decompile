// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityStandardAssets.Characters.FirstPerson;

public partial class TicketRobotScript
{
	private void Start()
	{
		NavMeshAgent navMeshAgent = transform.GetComponent<NavMeshAgent>();
		if (navMeshAgent == null)
		{
			navComponent = null;
		}
		else
		{
			navComponent = navMeshAgent;
		}
	}

	private void Update()
	{
		float num = default;
		float num2 = default;
		float num3 = default;
		NavMeshAgent navComponent2 = default;
		float num4 = default;
		float num5 = default;
		float num6 = default;
		NavMeshAgent navComponent3 = default;
		int n = default;
		IEnumerator iEnumerator = default;
		RaycastHit hit = default;
		NavMeshAgent navComponent4 = default;
		float num7 = default;
		NavMeshAgent navComponent5 = default;
		NavMeshAgent navComponent6 = default;
		float num8 = default;
		NavMeshAgent navComponent7 = default;
		if (!playerOK)
		{
			goto LAB_102359bb;
		}
		else
		{
			if (!AfterDoorsActivated)
			{
				num = Vector3.Distance(actiDoorsPos.position, transform.position);
				distanceWaypoint = num;
				if (num < 0.5f)
				{
					navComponent.speed = 0f;
					goingBack = false;
					okGroundTimer = 0f;
					SeePlayer = false;
					transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, Quaternion.LookRotation(actiDoorsCam.position - transform.position).eulerAngles.y, transform.rotation.eulerAngles.z);
					num2 = waitTimer;
					doorsActivated = true;
					num3 = Time.deltaTime + num2;
					waitTimer = num3;
					if (3f < num3)
					{
						navComponent2 = navComponent;
						AfterDoorsActivated = true;
						if (!RobotDead)
						{
							navComponent2.destination = guardPos.position;
							navComponent2 = navComponent;
							num4 = 3.5f;
						}
						else
						{
							num4 = 0f;
						}
						navComponent2.speed = num4;
						trainDoors1.GetComponent<Animation>().Play("TrainPairOpen");
						trainDoors2.GetComponent<Animation>().Play("TrainPairOpen2");
						checkTicketSound.SetActive(true);
						trainDoors1.GetComponent<OpenCloseTrainDoors>().granny_granpaCanOpen = true;
						trainDoors2.GetComponent<OpenCloseTrainDoors2>().granny_granpaCanOpen = true;
						tempCarveInTrain.SetActive(false);
						doorActivatorTrain.name = "ActivateDoorsOK";
					}
				}
				goto LAB_102359bb;
			}
			goto LAB_102359c8;
		}
	LAB_102359c8:;
		num5 = Vector3.Distance(guardPos.position, transform.position);
		distanceWaypoint = num5;
		if (num5 < 0.5f)
		{
			navComponent.speed = 0f;
			goingBack = false;
			okGroundTimer = 0f;
			SeePlayer = false;
			inTheNest = true;
			robotSound.SetActive(false);
		}
		goto LAB_102359bb_e2;
	LAB_102359bb:;
		if (AfterDoorsActivated)
		{
			goto LAB_102359c8;
		}
	LAB_102359bb_e2:;
		if (RobotDead)
		{
			return;
		}
		if (playerOK)
		{
			return;
		}
		if (!goingBack)
		{
			if (!SeePlayer || !okGround)
			{
				navComponent.destination = guardPos.position;
				navComponent.stoppingDistance = 0f;
				num6 = Vector3.Distance(guardPos.position, transform.position);
				alarm = false;
				distanceWaypoint = num6;
				if (num6 < 0.5f)
				{
					navComponent.speed = 0f;
					inTheNest = true;
					robotSound.SetActive(false);
				}
			}
			else
			{
				navComponent3 = navComponent;
				distanceWaypoint = Vector3.Distance(player.position, transform.position);
				navComponent3.destination = player.position;
				navComponent.stoppingDistance = 3f;
				navComponent.speed = 3.5f;
				okGroundTimer = 0f;
				inTheNest = false;
				robotSound.SetActive(true);
				if (distanceWaypoint < 3.5f)
				{
					if (!noTicket)
					{
						goto LAB_10235ca3;
					}
					else
					{
						if (player.GetComponent<FPSControllerNEW>().playerCaught)
						{
							goto LAB_10235ca3;
						}
						alarm = true;
						n = 4;
						goto LAB_10235d49;
					}
				LAB_10235d49:;
					if (n == 5)
					{
						iEnumerator = playerHaveTicket();
					}
					else if (n == 4)
					{
						iEnumerator = setAlarm();
					}
					StartCoroutine(iEnumerator);
					goto LAB_10235ca3_e4;
				LAB_10235ca3:;
					if (distanceWaypoint < 3.5f && !noTicket)
					{
						if (!player.GetComponent<FPSControllerNEW>().playerCaught && !playerOK)
						{
							playerOK = true;
							n = 5;
							goto LAB_10235d49;
						}
					}
				LAB_10235ca3_e4:;
				}
				if (distanceWaypoint < 3.1f)
				{
					transform.rotation = Quaternion.Euler(new Vector3(transform.rotation.eulerAngles.x, Quaternion.LookRotation(player.position - transform.position).eulerAngles.y, transform.rotation.eulerAngles.z));
				}
			}
		}
		if (Physics.Raycast(checkGround.transform.position, new Vector3(0f, -1f, 0f), out hit, 5f) && !goingBack)
		{
			if (hit.collider.gameObject.name != "Subway_Station")
			{
				if (hit.collider.gameObject.name != "BearTrap(Clone)")
				{
					if (hit.collider.gameObject.tag != "gatefuse")
					{
						if (hit.collider.gameObject.tag != "teddy")
						{
							if (hit.collider.gameObject.tag != "matches")
							{
								if (hit.collider.gameObject.tag != "firewood")
								{
									if (hit.collider.gameObject.tag != "bridgecrank")
									{
										if (hit.collider.gameObject.tag != "planka")
										{
											if (hit.collider.gameObject.tag != "safekey")
											{
												if (hit.collider.gameObject.tag != "slingshot")
												{
													if (hit.collider.gameObject.tag != "vas")
													{
														if (hit.collider.gameObject.tag != "vas2")
														{
															if (hit.collider.gameObject.tag != "shotgun")
															{
																if (hit.collider.gameObject.name != "StoneShoot(Clone)")
																{
																	if (hit.collider.gameObject.tag != "weaponkey")
																	{
																		if (hit.collider.gameObject.tag != "generatorcable")
																		{
																			if (hit.collider.gameObject.tag != "coconut")
																			{
																				if (hit.collider.gameObject.tag != "padlockkey")
																				{
																					if (hit.collider.gameObject.tag != "shedkey")
																					{
																						if (hit.collider.gameObject.tag != "accelerator")
																						{
																							if (hit.collider.gameObject.tag != "crowbar")
																							{
																								if (hit.collider.gameObject.tag != "dooractivator")
																								{
																									if (hit.collider.gameObject.tag != "electricswitch")
																									{
																										if (hit.collider.gameObject.tag != "coin")
																										{
																											if (hit.collider.gameObject.tag != "trainkey")
																											{
																												okGround = false;
																												if (!okGround)
																												{
																													if (goingBack)
																													{
																														navComponent4 = navComponent;
																														distanceWaypoint = Vector3.Distance(guardPos.position, transform.position);
																														navComponent4.destination = guardPos.position;
																														navComponent.stoppingDistance = 0f;
																														if (distanceWaypoint < 0.5f)
																														{
																															navComponent.speed = 0f;
																															goingBack = false;
																															okGroundTimer = 0f;
																															SeePlayer = false;
																														}
																														return;
																													}
																													num7 = Time.deltaTime + okGroundTimer;
																													okGroundTimer = num7;
																													if (num7 < 5f)
																													{
																														navComponent.speed = 0f;
																													}
																													if (5f < okGroundTimer)
																													{
																														navComponent.speed = 3.5f;
																														goingBack = true;
																														alarm = false;
																													}
																												}
																												if (!goingBack)
																												{
																													return;
																												}
																												navComponent5 = navComponent;
																												distanceWaypoint = Vector3.Distance(guardPos.position, transform.position);
																												navComponent5.destination = guardPos.position;
																												navComponent.stoppingDistance = 0f;
																												if (distanceWaypoint < 0.5f)
																												{
																													navComponent.speed = 0f;
																													goingBack = false;
																													okGroundTimer = 0f;
																													SeePlayer = false;
																												}
																												return;
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
			okGround = true;
		}
		if (!okGround)
		{
			if (goingBack)
			{
				navComponent6 = navComponent;
				distanceWaypoint = Vector3.Distance(guardPos.position, transform.position);
				navComponent6.destination = guardPos.position;
				navComponent.stoppingDistance = 0f;
				if (distanceWaypoint < 0.5f)
				{
					navComponent.speed = 0f;
					goingBack = false;
					okGroundTimer = 0f;
					SeePlayer = false;
				}
				return;
			}
			num8 = Time.deltaTime + okGroundTimer;
			okGroundTimer = num8;
			if (num8 < 5f)
			{
				navComponent.speed = 0f;
			}
			if (5f < okGroundTimer)
			{
				navComponent.speed = 3.5f;
				goingBack = true;
				alarm = false;
			}
		}
		if (!goingBack)
		{
			return;
		}
		navComponent7 = navComponent;
		distanceWaypoint = Vector3.Distance(guardPos.position, transform.position);
		navComponent7.destination = guardPos.position;
		navComponent.stoppingDistance = 0f;
		if (distanceWaypoint < 0.5f)
		{
			navComponent.speed = 0f;
			goingBack = false;
			okGroundTimer = 0f;
			SeePlayer = false;
		}
	}

	public virtual IEnumerator setAlarm()
	{
		if (alarm && !callThem)
		{
			callThem = true;
			yield return new WaitForSeconds(2f);
			if (!goingBack && !inTheNest)
			{
				if (!granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught)
				{
					if (!granny.GetComponent<EnemyAIGranny>().playerGetCaught && !RobotDead)
					{
						UnityEngine.Object.Instantiate(noiceObj, dropPoint.transform.position, dropPoint.transform.rotation);
						alarmSound.SetActive(true);
					}
				}
			}
			yield return new WaitForSeconds(4f);
			if (!goingBack && !inTheNest)
			{
				if (!granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught)
				{
					if (!granny.GetComponent<EnemyAIGranny>().playerGetCaught && !RobotDead)
					{
						UnityEngine.Object.Instantiate(noiceObj, dropPoint.transform.position, dropPoint.transform.rotation);
						alarmSound.SetActive(true);
					}
				}
			}
			yield return new WaitForSeconds(4f);
			if (!goingBack && !inTheNest)
			{
				if (!granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught)
				{
					if (!granny.GetComponent<EnemyAIGranny>().playerGetCaught && !RobotDead)
					{
						UnityEngine.Object.Instantiate(noiceObj, dropPoint.transform.position, dropPoint.transform.rotation);
						alarmSound.SetActive(true);
					}
				}
			}
			yield return new WaitForSeconds(4f);
			if (!goingBack && !inTheNest)
			{
				if (!granpa.GetComponent<EnemyAIGrandpa>().playerGetCaught)
				{
					if (!granny.GetComponent<EnemyAIGranny>().playerGetCaught && !RobotDead)
					{
						UnityEngine.Object.Instantiate(noiceObj, dropPoint.transform.position, dropPoint.transform.rotation);
						alarmSound.SetActive(true);
					}
				}
			}
			callThem = false;
			StartCoroutine(setAlarm());
			yield break;
		}
	}

	public virtual IEnumerator playerHaveTicket()
	{
		Eye1.SetActive(false);
		Eye2.SetActive(false);
		RobotHead.GetComponent<TicketRobotEyes>().enabled = false;
		yield return new WaitForSeconds(1f);
		checkTicketSound.SetActive(true);
		ticketPic.SetActive(false);
		navComponent.destination = actiDoorsPos.position;
		navComponent.stoppingDistance = 0f;
	}

	public void RobotGetShot()
	{
		GameObject smoke12 = default;
		float num = timeShot + 1f;
		timeShot = num;
		if (num == 1f)
		{
			smoke12 = smoke1;
		}
		else if (num == 2f)
		{
			smoke1.SetActive(false);
			smoke12 = smoke2;
		}
		else
		{
			if (num != 3f)
			{
				return;
			}
			RobotDead = true;
			smoke1.SetActive(false);
			smoke2.SetActive(false);
			smoke3.SetActive(true);
			RobotHead.GetComponent<Animation>().Stop("RobotHeadSpin");
			RobotHead.GetComponent<Animation>().Play("RobotHeadBlow");
			RobotHeadLamp.transform.localRotation = Quaternion.Euler(-18.475f, -23.995f, 0f);
			navComponent.speed = 0f;
			robotSound.SetActive(false);
			Eye1.SetActive(false);
			Eye2.SetActive(false);
			doorActivator.transform.parent = null;
			doorActivator.GetComponent<Rigidbody>().isKinematic = false;
			doorActivator.tag = "dooractivator";
			doorActivator.GetComponent<Outline>().enabled = true;
			smoke12 = doorActivatorNoice;
		}
		smoke12.SetActive(true);
	}
}
