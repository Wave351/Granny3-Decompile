// Ported from the IL2CPP build of Granny 3 (Steam 1.3) with the tools in tools/.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public partial class BearTrap
{
	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		gameController = GameObject.Find("GameController");
		footstepScriptHolder = GameObject.Find("CameraPivot");
		player = GameObject.Find("Player");
		playerHead = GameObject.Find("CameraShakeAnim");
		GrannyEye = GameObject.Find("GrannyEyes");
		crouchButton = GameObject.Find("PlayerHukarSigButton");
		trapRigidbody = GetComponent<Rigidbody>();
		trapAnimation = GetComponent<Animation>();
		trapAudioSource = GetComponent<AudioSource>();
		FindAndSaveComponents();
		timerStart = true;
	}

	private void FindAndSaveComponents()
	{
		if (player != null)
		{
			fpsController = player.GetComponent<FPSControllerNEW>();
		}
		if (Granny != null)
		{
			grannyController = Granny.GetComponent<EnemyAIGranny>();
		}
		if (footstepScriptHolder != null)
		{
			footstepsController = footstepScriptHolder.GetComponent<Footsteps>();
		}
		if (crouchButton != null)
		{
			crawlController = crouchButton.GetComponent<playerCrawl>();
		}
		if (gameController != null)
		{
			playerBeartrapController = gameController.GetComponent<playerInBeartrap>();
		}
	}

	public virtual void Update()
	{
		if (footstepScriptHolder == null)
		{
			GameObject gameObject2 = GameObject.Find("CameraPivot");
			footstepScriptHolder = gameObject2;
			if (gameObject2 != null)
			{
				footstepsController = footstepScriptHolder.GetComponent<Footsteps>();
			}
		}
		if (player == null)
		{
			GameObject gameObject3 = GameObject.Find("Player");
			player = gameObject3;
			if (gameObject3 != null)
			{
				fpsController = player.GetComponent<FPSControllerNEW>();
			}
		}
		if (playerHead == null)
		{
			playerHead = GameObject.Find("CameraShakeAnim");
		}
		if (GrannyEye == null)
		{
			GrannyEye = GameObject.Find("GrannyEyes");
		}
		if (crouchButton == null)
		{
			GameObject gameObject4 = GameObject.Find("PlayerHukarSigButton");
			crouchButton = gameObject4;
			if (gameObject4 != null)
			{
				crawlController = crouchButton.GetComponent<playerCrawl>();
			}
		}
		if (Granny == null)
		{
			GameObject gameObject5 = GameObject.Find("GrannyParent");
			Granny = gameObject5;
			if (gameObject5 != null)
			{
				grannyController = Granny.GetComponent<EnemyAIGranny>();
			}
		}
		if (gameController == null)
		{
			GameObject gameObject6 = GameObject.Find("GameController");
			gameController = gameObject6;
			if (gameObject6 != null)
			{
				playerBeartrapController = gameController.GetComponent<playerInBeartrap>();
			}
		}
		if (timerStart && !playerStuck)
		{
			float num = timer - Time.deltaTime;
			timer = num;
			if (num < 0f)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
		if (beartrapShot)
		{
			beartrapShot = false;
			beartrapDestroyed();
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			FPSControllerNEW fPSControllerNEW = other.GetComponentInParent<FPSControllerNEW>();
			if (fPSControllerNEW == null)
			{
				fPSControllerNEW = fpsController;
			}
			if (fPSControllerNEW == null)
			{
				UnityEngine.Debug.LogError("BearTrap kunde inte hitta FPSControllerNEW på spelaren.", gameObject);
				return;
			}
			if (!fPSControllerNEW.playerCaught)
			{
				if (grannyController != null && grannyController.playerHiding)
				{
					if (!beartrapOn)
					{
						if (trapRigidbody != null)
						{
							trapRigidbody.isKinematic = true;
						}
						if (trapAnimation != null)
						{
							trapAnimation.Play("Beartrap");
						}
						if (trapAudioSource != null)
						{
							if (ObjectLjud != null)
							{
								trapAudioSource.PlayOneShot(ObjectLjud);
							}
						}
						beartrapShot = true;
					}
				}
				else if (timerStart && !beartrapOn)
				{
					beartrapOn = true;
					playerStuck = true;
					fPSControllerNEW.forwardSpeed = 0f;
					fPSControllerNEW.backwardSpeed = 0f;
					fPSControllerNEW.sidestepSpeed = 0f;
					fPSControllerNEW.resetPlayerMovement();
					if (trapRigidbody != null)
					{
						trapRigidbody.isKinematic = true;
					}
					if (trapAnimation != null)
					{
						trapAnimation.Play("Beartrap");
					}
					if (trapAudioSource != null)
					{
						if (ObjectLjud != null)
						{
							trapAudioSource.PlayOneShot(ObjectLjud);
						}
					}
					if (grannyController != null)
					{
						grannyController.timerSearch = 0f;
					}
					if (footstepsController != null)
					{
						footstepsController.stopwalk();
					}
					else
					{
						UnityEngine.Debug.LogWarning("BearTrap hittade inte Footsteps-komponenten.", gameObject);
					}
					if (crawlController != null)
					{
						crawlController.playerIsStuck = true;
					}
					else
					{
						UnityEngine.Debug.LogWarning("BearTrap hittade inte playerCrawl-komponenten.", gameObject);
					}
					if (grannyController != null)
					{
						grannyController.grannyHearObject = true;
						grannyController.startTimerSearch = false;
					}
					SpawnTempNavObject();
					if (playerBeartrapController != null)
					{
						playerBeartrapController.playerStuck();
					}
					else
					{
						UnityEngine.Debug.LogWarning("BearTrap hittade inte playerInBeartrap på GameController.", gameObject);
					}
					gameObject.tag = "BearTrapActivated";
				}
			}
		}
		else
		{
			if (!other.CompareTag("gatefuse"))
			{
				if (!other.CompareTag("teddy"))
				{
					if (!other.CompareTag("matches"))
					{
						if (!other.CompareTag("firewood"))
						{
							if (!other.CompareTag("bridgecrank"))
							{
								if (!other.CompareTag("planka"))
								{
									if (!other.CompareTag("safekey"))
									{
										if (!other.CompareTag("slingshot"))
										{
											if (!other.CompareTag("vas"))
											{
												if (!other.CompareTag("vas2"))
												{
													if (!other.CompareTag("shotgun"))
													{
														if (other.gameObject.name != "StoneShoot(Clone)")
														{
															if (!other.CompareTag("weaponkey"))
															{
																if (!other.CompareTag("generatorcable"))
																{
																	if (!other.CompareTag("coconut"))
																	{
																		if (!other.CompareTag("padlockkey"))
																		{
																			if (!other.CompareTag("shedkey"))
																			{
																				if (!other.CompareTag("accelerator"))
																				{
																					if (!other.CompareTag("crowbar"))
																					{
																						if (!other.CompareTag("dooractivator"))
																						{
																							if (!other.CompareTag("electricswitch"))
																							{
																								if (!other.CompareTag("coin"))
																								{
																									if (!other.CompareTag("trainkey"))
																									{
																										if (!other.CompareTag("balloonbox1"))
																										{
																											if (!other.CompareTag("balloonbox2"))
																											{
																												if (!other.CompareTag("balloonbox3"))
																												{
																													if (!other.CompareTag("propane"))
																													{
																														if (!other.CompareTag("gasvalve"))
																														{
																															if (!other.CompareTag("floor"))
																															{
																																if (!other.CompareTag("balkong"))
																																{
																																	return;
																																}
																															}
																															if (!beartrapSounded)
																															{
																																beartrapSounded = true;
																																if (trapAudioSource != null)
																																{
																																	if (BeartrapOnFloor != null)
																																	{
																																		trapAudioSource.PlayOneShot(BeartrapOnFloor);
																																	}
																																}
																															}
																															StartCoroutine(enableKinematic());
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
					}
				}
			}
			if (!beartrapOn)
			{
				beartrapOn = true;
				timer = 20f;
				if (trapAnimation != null)
				{
					trapAnimation.Play("Beartrap");
				}
				if (trapAudioSource != null)
				{
					if (ObjectLjud != null)
					{
						trapAudioSource.PlayOneShot(ObjectLjud);
					}
				}
				if (grannyController != null)
				{
					grannyController.timerSearch = 0f;
					grannyController.grannyHearObject = true;
					grannyController.startTimerSearch = false;
				}
				SpawnTempNavObject();
			}
		}
		if (!other.CompareTag("floor"))
		{
			if (!other.CompareTag("balkong"))
			{
				return;
			}
		}
		if (!beartrapSounded)
		{
			beartrapSounded = true;
			if (trapAudioSource != null)
			{
				if (BeartrapOnFloor != null)
				{
					trapAudioSource.PlayOneShot(BeartrapOnFloor);
				}
			}
		}
		StartCoroutine(enableKinematic());
	}

	private void SpawnTempNavObject()
	{
		Transform spawnObject2 = default;
		Transform transform2 = default;
		if (spawnObject != null)
		{
			GameObject gameObject2 = GameObject.Find("TempNavObjects(Clone)");
			if (gameObject2 != null)
			{
				gameObject2.transform.name = "TempNavObjects(Clone)Old";
				spawnObject2 = spawnObject;
				transform2 = transform;
			}
			else
			{
				GameObject gameObject3 = GameObject.Find("TempNavObjects(Clone)Old");
				if (gameObject3 != null)
				{
					UnityEngine.Object.Destroy(gameObject3);
				}
				spawnObject2 = spawnObject;
				transform2 = transform;
			}
			UnityEngine.Object.Instantiate(spawnObject2, transform2.position, transform.rotation);
			return;
		}
		UnityEngine.Debug.LogWarning("BearTrap saknar spawnObject.", gameObject);
	}

	public virtual void beartrapDestroyed()
	{
		if (!beartrapOn)
		{
			beartrapOn = true;
			timer = 10f;
			if (trapRigidbody != null)
			{
				trapRigidbody.isKinematic = true;
			}
			if (trapAnimation != null)
			{
				trapAnimation.Play("Beartrap");
			}
			if (trapAudioSource != null)
			{
				if (ObjectLjud != null)
				{
					trapAudioSource.PlayOneShot(ObjectLjud);
				}
			}
			if (grannyController != null)
			{
				grannyController.timerSearch = 0f;
				grannyController.grannyHearObject = true;
				grannyController.startTimerSearch = false;
			}
			SpawnTempNavObject();
		}
	}

	public virtual IEnumerator enableKinematic()
	{
		yield return new WaitForSeconds(3f);
		if (trapRigidbody != null)
		{
			trapRigidbody.isKinematic = true;
		}
	}

	public BearTrap()
	{
		timer = 120f;
	}
}
